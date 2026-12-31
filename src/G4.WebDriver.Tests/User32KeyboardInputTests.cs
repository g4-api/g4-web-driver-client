using G4.WebDriver.Exceptions;
using G4.WebDriver.Models;
using G4.WebDriver.Remote;
using G4.WebDriver.Remote.Uia;
using G4.WebDriver.Simulator;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace G4.WebDriver.Tests;

[TestClass]
[TestCategory("UiaDriver")]
[TestCategory("UnitTest")]
public class User32KeyboardInputTests
{
    [TestMethod(DisplayName = "Verify that the older methods send the options and one request per repeat.")]
    public void SendInputsRepeatTest()
    {
        // Arrange: the methods that used to leave the options out.
        var server = new RecordingServer();
        using var driver = NewDriver(server);

        // Act: send keys twice, text twice and text with a pause per character.
        driver.SendInputs(repeat: 2, "Tab", "Enter");
        driver.SendKeys(repeat: 2, text: "x");
        driver.SendKeys(text: "yz", delay: TimeSpan.Zero);

        // Assert: two key requests, two text requests and one request per character.
        const string options = """{"options":{"delay":100,"keyboardLayout":"en-US","stickyKeys":false},""";
        const string noDelay = """{"options":{"delay":0,"keyboardLayout":"en-US","stickyKeys":false},""";
        string[] expected =
        [
            options + "\"scanCodes\":[\"Tab\",\"Enter\"]}",
            options + "\"scanCodes\":[\"Tab\",\"Enter\"]}",
            options + "\"text\":\"x\"}",
            options + "\"text\":\"x\"}",
            noDelay + "\"text\":\"y\"}",
            noDelay + "\"text\":\"z\"}"
        ];
        string[] actual = [.. server.Requests.Select(i => i.Body)];
        Assert.AreSequenceEqual(expected, actual);
    }

    [TestMethod(DisplayName = "Verify that a delay outside the accepted range is rejected before a key is sent.")]
    #region *** Data Set ***
    [DataRow(-1)]
    [DataRow(User32KeyboardInputOptions.MaxDelay + 1)]
    #endregion
    public void SendKeyboardInputDelayTest(int delay)
    {
        // Arrange: one character with a delay just outside the accepted range.
        var server = new RecordingServer();
        using var driver = NewDriver(server);
        var request = new User32KeyboardInputRequest
        {
            Options = new User32KeyboardInputOptions { Delay = delay },
            Text = "a"
        };

        // Act and assert: the driver neither sends the key nor waits for the wrong delay.
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => driver.SendKeyboardInput(request));
        Assert.IsEmpty(server.Requests);
    }

    [TestMethod(DisplayName = "Verify that an error of the server reaches the caller with its message.")]
    public void SendKeyboardInputErrorTest()
    {
        // Arrange: a server that does not know the key.
        var server = new RecordingServer
        {
            ResponseBody = """
                {
                    "value": {
                        "error": "invalid argument",
                        "message": "The key 'zz' is not supported."
                    }
                }
                """,
            StatusCode = HttpStatusCode.BadRequest
        };
        using var driver = NewDriver(server);
        var request = new User32KeyboardInputRequest { ScanCodes = ["zz"] };

        // Act: send the unknown key.
        var error = Assert.ThrowsExactly<InvalidArgumentException>(() => driver.SendKeyboardInput(request));

        // Assert: the message says what to fix.
        Assert.Contains(substring: "'zz'", value: error.Message);
    }

    [TestMethod(DisplayName = "Verify that a request without input, or with two kinds of input, is rejected.")]
    public void SendKeyboardInputInvalidTest()
    {
        // Arrange: requests that match no single endpoint.
        var server = new RecordingServer();
        using var driver = NewDriver(server);
        var both = new User32KeyboardInputRequest
        {
            ScanCodes = ["a"],
            Text = "a"
        };
        var none = new User32KeyboardInputRequest();

        // Act and assert: the driver names the problem and sends nothing.
        Assert.ThrowsExactly<ArgumentNullException>(() => driver.SendKeyboardInput(request: null));
        Assert.ThrowsExactly<ArgumentException>(() => driver.SendKeyboardInput(request: both));
        Assert.ThrowsExactly<ArgumentException>(() => driver.SendKeyboardInput(request: none));
        Assert.IsEmpty(server.Requests);
    }

    [TestMethod(DisplayName = "Verify that a pause too long for one request is waited for by the driver.")]
    public void SendKeyboardInputLongDelayTest()
    {
        // Arrange: one key whose pause is just above the limit of one request.
        var server = new RecordingServer();
        using var driver = NewDriver(server);
        var request = new User32KeyboardInputRequest
        {
            Options = new User32KeyboardInputOptions { Delay = 20_001 },
            ScanCodes = ["a"]
        };

        // Act: measure the call, because the wait is the behavior under test.
        var stopwatch = Stopwatch.StartNew();
        driver.SendKeyboardInput(request);
        stopwatch.Stop();

        // Assert: the server gets no pause, and the driver waits instead.
        const string expected =
            """{"options":{"delay":0,"keyboardLayout":"en-US","stickyKeys":false},"scanCodes":["a"]}""";
        Assert.AreEqual(expected, actual: server.Requests.Single().Body);
        Assert.IsGreaterThanOrEqualTo(lowerBound: 20_000, value: stopwatch.ElapsedMilliseconds);
    }

    [TestMethod(DisplayName = "Verify that long sequential input is split in order and a chord never is.")]
    public void SendKeyboardInputPartsTest()
    {
        // Arrange: 450 characters take 54 seconds, at 100 milliseconds of pause and 20 milliseconds of key time each.
        var text = string.Concat(Enumerable.Range(0, 450).Select(i => (char)('a' + (i % 26))));
        var chord = new User32KeyboardInputRequest
        {
            Options = new User32KeyboardInputOptions
            {
                Delay = 15_000,
                StickyKeys = true
            },
            ScanCodes =
            [
                "Ctrl",
                "C"
            ]
        };

        // Act: send the text.
        var textServer = new RecordingServer();
        using var textDriver = NewDriver(textServer);
        textDriver.SendKeyboardInput(new User32KeyboardInputRequest { Text = text });

        // Act: send the chord to a server of its own.
        var chordServer = new RecordingServer();
        using var chordDriver = NewDriver(chordServer);
        chordDriver.SendKeyboardInput(chord);

        // Assert: the parts add up to the text.
        var parts = textServer
            .Requests
            .Select(i => ReadText(i.Body))
            .ToArray();
        Assert.HasCount(expected: 3, collection: parts);
        Assert.AreEqual(expected: text, actual: string.Concat(parts));

        // Assert: a chord loses its meaning when its keys arrive in separate requests.
        Assert.HasCount(expected: 1, collection: chordServer.Requests);
    }

    [TestMethod(DisplayName = "Verify that long text with a short delay is split, because every key takes time.")]
    #region *** Data Set ***
    [DataRow(0, 2500)]
    [DataRow(5, 2000)]
    #endregion
    public void SendKeyboardInputShortDelayTest(int delay, int length)
    {
        // Arrange: text whose pauses alone stay far below the limit of one request.
        var server = new RecordingServer();
        using var driver = NewDriver(server);
        var text = string.Concat(Enumerable.Range(0, length).Select(i => (char)('a' + (i % 26))));
        var request = new User32KeyboardInputRequest
        {
            Options = new User32KeyboardInputOptions { Delay = delay },
            Text = text
        };

        // Act: send the text through the driver.
        driver.SendKeyboardInput(request);

        // Assert: three parts add up to the text, so no single command runs into its timeout.
        string[] parts = [.. server.Requests.Select(i => ReadText(i.Body))];
        Assert.HasCount(expected: 3, collection: parts);
        Assert.AreEqual(expected: text, actual: string.Concat(parts));
    }

    [TestMethod(DisplayName = "Verify that the simulator accepts keyboard input and performs no action.")]
    public void SendKeyboardInputSimulatorTest()
    {
        // Arrange: a new simulator.
        using var driver = new SimulatorDriver();
        var source = driver.PageSource;

        // Act: send input that a real server rejects.
        driver.SendKeyboardInput(new User32KeyboardInputRequest { ScanCodes = ["zz"] });

        // Assert: nothing failed and nothing changed.
        Assert.AreEqual(expected: source, actual: driver.PageSource);
    }

    [TestMethod(DisplayName = "Verify that a chord is sent as one request with its layout, delay and sticky mode.")]
    public void SendKeyboardInputStickyTest()
    {
        // Arrange: a chord with every option set.
        var server = new RecordingServer();
        var request = new User32KeyboardInputRequest
        {
            Options = new User32KeyboardInputOptions
            {
                Delay = 0,
                KeyboardLayout = "he-IL",
                StickyKeys = true
            },
            ScanCodes =
            [
                "Ctrl",
                "C"
            ]
        };

        // Act: send the chord through the driver.
        using var driver = NewDriver(server);
        driver.SendKeyboardInput(request);

        // Assert: the server gets its own field names, and no text field.
        const string expected =
            """{"options":{"delay":0,"keyboardLayout":"he-IL","stickyKeys":true},"scanCodes":["Ctrl","C"]}""";
        var (path, body) = server.Requests.Single();
        Assert.AreEqual(expected: "/session/session-id/user32/inputs", actual: path);
        Assert.AreEqual(expected, actual: body);
    }

    [TestMethod(DisplayName = "Verify that text goes to the text endpoint with the default options.")]
    public void SendKeyboardInputTextTest()
    {
        // Arrange: text without options.
        var server = new RecordingServer();
        var request = new User32KeyboardInputRequest
        {
            Options = null,
            Text = "Ab"
        };

        // Act: send the text through the driver.
        using var driver = NewDriver(server);
        driver.SendKeyboardInput(request);

        // Assert: every option has a value, because an older server fails without them.
        const string expected =
            """{"options":{"delay":100,"keyboardLayout":"en-US","stickyKeys":false},"text":"Ab"}""";
        var (path, body) = server.Requests.Single();
        Assert.AreEqual(expected: "/session/session-id/user32/value", actual: path);
        Assert.AreEqual(expected, actual: body);
    }

    // Creates a driver whose session already exists, so only keyboard requests reach the recording server.
    private static UiaDriver NewDriver(RecordingServer server)
    {
        // Connect the invoker to the server in memory, so no request leaves the process.
        var invoker = new WebDriverCommandInvoker(
            serverAddress: new Uri("http://localhost:4444"),
            httpClient: new HttpClient(server),
            timeout: TimeSpan.FromSeconds(5),
            keepAlive: false
        );

        return new UiaDriver(invoker, session: new SessionModel { StartNewSession = false })
        {
            Session = new SessionIdModel(opaqueKey: "session-id")
        };
    }

    // Reads the text of a recorded request and releases the parsed document.
    private static string ReadText(string body)
    {
        using var document = JsonDocument.Parse(body);

        return document
            .RootElement
            .GetProperty("text")
            .GetString();
    }

    // Answers requests in memory and keeps the path and body of each one that sends keyboard input.
    private sealed class RecordingServer : HttpMessageHandler
    {
        // Gets the keyboard requests in the order they arrived.
        public List<(string Path, string Body)> Requests { get; } = [];

        // Gets or sets the body of the answers to keyboard requests.
        public string ResponseBody { get; set; } = """{"value":null}""";

        // Gets or sets the status of the answers to keyboard requests.
        public HttpStatusCode StatusCode { get; set; } = HttpStatusCode.OK;

        /// <inheritdoc />
        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken
        )
        {
            // Keep the keyboard requests only. The driver's own requests, such as the one that ends the session, pass.
            var path = request.RequestUri.AbsolutePath;
            var isKeyboard = path.Contains("/user32/", StringComparison.Ordinal);

            // Read the body before the client disposes the request.
            if (isKeyboard)
            {
                var body = await request.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
                Requests.Add((path, body));
            }

            // Answer every other request with success, so an error under test comes from the keyboard request alone.
            var responseBody = isKeyboard
                ? ResponseBody
                : """{"value":null}""";
            var statusCode = isKeyboard
                ? StatusCode
                : HttpStatusCode.OK;

            return new HttpResponseMessage(statusCode)
            {
                Content = new StringContent(
                    responseBody,
                    Encoding.UTF8,
                    mediaType: "application/json"
                ),
                RequestMessage = request
            };
        }
    }
}
