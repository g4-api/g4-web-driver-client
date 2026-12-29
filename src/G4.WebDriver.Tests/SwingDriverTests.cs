using G4.WebDriver.Models;
using G4.WebDriver.Remote;
using G4.WebDriver.Remote.Swing;
using G4.WebDriver.Remote.Swing.Models;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace G4.WebDriver.Tests;

[TestClass]
[TestCategory("SwingDriver")]
[TestCategory("UnitTest")]
public class SwingDriverTests
{
    // Names the W3C element-reference key that the Swing server uses for a control.
    private const string ElementReferenceKey = "element-6066-11e4-a52e-4f735466cecf";

    // Answers with an element reference, the way the server answers a command that finds a control.
    private const string ElementResponse = "{\"value\":{\"" + ElementReferenceKey + "\":\"found-id\"}}";

    // Holds the JSON media type of every protocol response that is not an XML document.
    private const string JsonMediaType = "application/json";

    // Holds the XML media type the server uses for control tree documents.
    private const string XmlMediaType = "application/xml";

    // Maps each command name of the data set to the call a client makes, so one test checks every route and body.
    private static readonly Dictionary<string, Func<SwingElement, object>> s_elementCommands = new()
    {
        ["CloseFrame"] = i => Invoke(i.CloseFrame),
        ["CloseNode"] = i => Invoke(i.CloseNode),
        ["ExpandNode"] = i => Invoke(i.ExpandNode),
        ["FindCellByColumnIndex"] = i => i.FindCell(row: 0, column: 0),
        ["FindCellByHeader"] = i => i.FindCell(row: 55, column: "Quantity"),
        ["FindCellByTexts"] = i => i.FindCell(
            new Dictionary<string, string> { ["Order"] = "1003" },
            column: "Paid"
        ),
        ["FindItemByIndex"] = i => i.FindItem(index: 0),
        ["FindItemByText"] = i => i.FindItem(text: "Germany"),
        ["FindNode"] = i => i.FindNode("Folder 2", "File 3"),
        ["FindNodeTimeout"] = i => i.FindNode(["Folder 2"], TimeSpan.FromSeconds(9)),
        ["GetPropertyValue"] = i => i.GetPropertyValue("rowCount"),
        ["InvokeContextMenu"] = i => Invoke(() => i.InvokeContextMenu("More", "Rename")),
        ["InvokeMenu"] = i => Invoke(() => i.InvokeMenu("Export", "PDF")),
        ["InvokeMethod"] = i => i.InvokeMethod("select", 1, 4),
        ["RestoreFrame"] = i => Invoke(i.RestoreFrame),
        ["SetFiles"] = i => Invoke(() => i.SetFiles("C:\\data\\a.csv")),
        ["SetFrameActive"] = i => Invoke(i.SetFrameActive),
        ["SetFrameMaximized"] = i => Invoke(i.SetFrameMaximized),
        ["SetProperty"] = i => Invoke(() => i.SetProperty("value", 70))
    };

    [TestMethod(DisplayName = "Verify that a lookup made through the base contracts returns Swing elements.")]
    public void FindElementThroughContractTest()
    {
        // Arrange: answer every lookup with an element reference.
        var messageHandler = NewMessageHandler(ElementResponse, JsonMediaType);
        using var httpClient = new HttpClient(handler: messageHandler, disposeHandler: true);
        using var driver = NewSwingDriver(httpClient);

        // Act: locate an element and its child through the contracts, the way the G4 engine does.
        IWebDriver contract = driver;
        var element = contract.FindElement(By.Xpath("//JTable"));
        var child = element.FindElement(By.Xpath(".//Cell"));

        // Assert: both keep the reference and expose the Swing members.
        Assert.IsInstanceOfType<SwingElement>(element);
        Assert.IsInstanceOfType<SwingElement>(child);
        Assert.AreEqual("found-id", child.Id);
    }

    [TestMethod(DisplayName = "Verify that a place of the screen is sent and the found control is returned.")]
    public void FindElementAtTest()
    {
        // Arrange: answer with an element reference.
        var messageHandler = NewMessageHandler(ElementResponse, JsonMediaType);
        using var httpClient = new HttpClient(handler: messageHandler, disposeHandler: true);
        using var driver = NewSwingDriver(httpClient);

        // Act: look at a place of the screen.
        var element = driver.FindElementAt(x: 200, y: 0);

        // Assert: the place is complete, also when a coordinate is zero.
        var request = messageHandler.GetRequests()[0];
        Assert.AreEqual("found-id", element.Id);
        Assert.AreEqual("/session/session-id/swing/element/at", request.Uri.AbsolutePath);
        Assert.AreEqual("""{"x":200,"y":0}""", GetCompactJson(request.Body));
    }

    [TestMethod(DisplayName = "Verify that the control tree is returned as the server wrote it.")]
    public void GetDocumentTest()
    {
        // Arrange: answer with an XML document, which the server writes outside the JSON value.
        const string document = "<Desktop><JFrame title=\"Orders\" /></Desktop>";
        var messageHandler = NewMessageHandler(document, XmlMediaType);
        using var httpClient = new HttpClient(handler: messageHandler, disposeHandler: true);
        using var driver = NewSwingDriver(httpClient);

        // Act: read the document of the session.
        var actual = driver.GetDocument();

        // Assert: the text is unchanged and came from the document route.
        var request = messageHandler.GetRequests()[0];
        Assert.AreEqual(document, actual);
        Assert.AreEqual(HttpMethod.Get, request.Method);
        Assert.AreEqual("/session/session-id/dom", request.Uri.AbsolutePath);
    }

    [TestMethod(DisplayName = "Verify that the document of an element reads the element the locator found.")]
    public void GetDocumentElementTest()
    {
        // Arrange: answer with an element reference; the document call returns the same text as its body.
        var messageHandler = NewMessageHandler(ElementResponse, JsonMediaType);
        using var httpClient = new HttpClient(handler: messageHandler, disposeHandler: true);
        using var driver = NewSwingDriver(httpClient);

        // Act: read the document below a located element.
        driver.GetDocument(By.Xpath("//JTable"));

        // Assert: the second request names the element that the first one found.
        var requests = messageHandler.GetRequests();
        Assert.HasCount(2, requests);
        Assert.AreEqual(HttpMethod.Get, requests[1].Method);
        Assert.AreEqual("/session/session-id/element/found-id/dom", requests[1].Uri.AbsolutePath);
    }

    [TestMethod(DisplayName = "Verify that every element command sends its route and body.")]
    #region *** Data Set ***
    [DataRow("CloseFrame", "close", "{}")]
    [DataRow("CloseNode", "collapse", "{}")]
    [DataRow("ExpandNode", "expand", "{}")]
    [DataRow("FindCellByColumnIndex", "cell", """{"column":0,"row":0}""")]
    [DataRow("FindCellByHeader", "cell", """{"column":"Quantity","row":55}""")]
    [DataRow("FindCellByTexts", "cell", """{"column":"Paid","where":{"Order":"1003"}}""")]
    [DataRow("FindItemByIndex", "item", """{"index":0}""")]
    [DataRow("FindItemByText", "item", """{"text":"Germany"}""")]
    [DataRow("FindNode", "node", """{"path":["Folder 2","File 3"]}""")]
    [DataRow("FindNodeTimeout", "node", """{"path":["Folder 2"],"timeout":9000}""")]
    [DataRow("GetPropertyValue", "property", """{"name":"rowCount"}""")]
    [DataRow("InvokeContextMenu", "contextmenu", """{"path":["More","Rename"]}""")]
    [DataRow("InvokeMenu", "menu", """{"path":["Export","PDF"]}""")]
    [DataRow("InvokeMethod", "call", """{"arguments":[1,4],"member":"select"}""")]
    [DataRow("RestoreFrame", "restore", "{}")]
    [DataRow("SetFiles", "files", """{"paths":["C:\\data\\a.csv"]}""")]
    [DataRow("SetFrameActive", "activate", "{}")]
    [DataRow("SetFrameMaximized", "maximize", "{}")]
    [DataRow("SetProperty", "property", """{"name":"value","value":70}""")]
    #endregion
    public void InvokeElementCommandTest(string command, string route, string body)
    {
        // Arrange: answer with an element reference, which every command accepts.
        var messageHandler = NewMessageHandler(ElementResponse, JsonMediaType);
        using var httpClient = new HttpClient(handler: messageHandler, disposeHandler: true);
        using var driver = NewSwingDriver(httpClient);
        var element = new SwingElement(driver, id: "control-id");

        // Act: make the call a client makes.
        s_elementCommands[command](element);

        // Assert: one request goes to the route of this element.
        var requests = messageHandler.GetRequests();
        Assert.HasCount(1, requests);
        Assert.AreEqual(HttpMethod.Post, requests[0].Method);
        Assert.AreEqual(
            $"/session/session-id/swing/element/control-id/{route}",
            requests[0].Uri.AbsolutePath
        );

        // Assert: the body holds what the caller set and nothing else.
        Assert.AreEqual(body, GetCompactJson(requests[0].Body));
    }

    [TestMethod(DisplayName = "Verify that the menu of the window gets the path and the time.")]
    public void InvokeMenuTest()
    {
        // Arrange: answer without a value.
        var messageHandler = NewMessageHandler("""{"value":null}""", JsonMediaType);
        using var httpClient = new HttpClient(handler: messageHandler, disposeHandler: true);
        using var driver = NewSwingDriver(httpClient);

        // Act: choose once with the time of the server and once with an own one.
        driver.InvokeMenu("File", "Open");
        driver.InvokeMenu(["File", "Open"], TimeSpan.FromSeconds(1));

        // Assert: only the second request carries a time.
        var requests = messageHandler.GetRequests();
        Assert.AreEqual("/session/session-id/swing/menu", requests[0].Uri.AbsolutePath);
        Assert.AreEqual("""{"path":["File","Open"]}""", GetCompactJson(requests[0].Body));
        Assert.AreEqual(
            """{"path":["File","Open"],"timeout":1000}""",
            GetCompactJson(requests[1].Body)
        );
    }

    [TestMethod(DisplayName = "Verify that a result of a method becomes the matching .NET value.")]
    #region *** Data Set ***
    [DataRow("7", 7L)]
    [DataRow("7.5", 7.5)]
    [DataRow("true", true)]
    [DataRow("\"Row\"", "Row")]
    [DataRow("null", null)]
    #endregion
    public void InvokeMethodResultTest(string json, object expected)
    {
        // Arrange: answer with the value.
        var messageHandler = NewMessageHandler("{\"value\":" + json + "}", JsonMediaType);
        using var httpClient = new HttpClient(handler: messageHandler, disposeHandler: true);
        using var driver = NewSwingDriver(httpClient);

        // Act: call a method.
        var actual = new SwingElement(driver, id: "control-id").InvokeMethod("selectAll");

        // Assert: the caller gets a plain value instead of JSON.
        Assert.AreEqual(expected, actual);
    }

    [TestMethod(DisplayName = "Verify that the options are sent as swing:options, and a cleared one is left out.")]
    public void NewCapabilitiesTest()
    {
        // Arrange: attach by process, and clear an option that was set before.
        var options = new SwingOptions
        {
            App = "orders.jar",
            Attach = new SwingAttachModel { ProcessId = 42 },
            RealInput = false
        };
        options.App = null;

        // Act: convert the options to the capabilities of the new session request.
        var capabilities = options.ConvertToCapabilities();

        // Assert: grids can route on the browser name, and false is sent while the cleared option is not.
        var swingOptions = capabilities.AlwaysMatch["swing:options"] as IDictionary<string, object>;
        Assert.AreEqual("Swing", capabilities.AlwaysMatch["browserName"]);
        Assert.IsNotNull(swingOptions);
        Assert.HasCount(2, swingOptions);
        Assert.IsFalse((bool)swingOptions["realInput"]);
        Assert.AreEqual(42, ((SwingAttachModel)swingOptions["attach"]).ProcessId);
        Assert.IsNull(options.App);
    }

    // Writes JSON without spaces and nulls and with sorted names, so bodies compare by content.
    private static string GetCompactJson(string json)
    {
        var values = JsonSerializer.Deserialize<SortedDictionary<string, object>>(json);

        // The server reads a null value as not set, so a body with and without it means the same.
        var setValues = values.Where(i => i.Value is not null).ToDictionary();

        return JsonSerializer.Serialize(setValues);
    }

    // Runs a command that returns nothing, so every command fits one table.
    private static object Invoke(Action action)
    {
        action();

        return null;
    }

    // Creates a handler that answers every request with the same content.
    private static RecordingHttpMessageHandler NewMessageHandler(string content, string mediaType)
    {
        return new RecordingHttpMessageHandler(HttpStatusCode.OK, content, mediaType);
    }

    // Creates a SwingDriver bound to the supplied in-memory HTTP client with session creation disabled, so every
    // command goes to the recording handler under the fixed "session-id" session. The caller owns the client;
    // disposing the driver only sends a delete-session request to the same handler.
    private static SwingDriver NewSwingDriver(HttpClient httpClient)
    {
        // Bind transport to the in-memory handler while keeping an absolute URI for route assertions.
        var invoker = new WebDriverCommandInvoker(
            serverAddress: new Uri(uriString: "http://localhost:5557"),
            httpClient,
            timeout: TimeSpan.FromSeconds(5),
            keepAlive: false
        )
        {
            Session = new SessionIdModel(opaqueKey: "session-id")
        };

        // Skip session creation because the test controls the opaque session identifier.
        var session = new SessionModel
        {
            StartNewSession = false
        };

        // Attach the invoker session so the driver and its elements fill the session placeholder from it.
        return new SwingDriver(invoker, session)
        {
            Session = invoker.Session
        };
    }

    // Records each request's method, URI, and body in a thread-safe queue and answers every request with one
    // fixed response. The handler performs no network I/O and returns snapshots so tests cannot change its history.
    private sealed class RecordingHttpMessageHandler(
        HttpStatusCode statusCode,
        string content,
        string mediaType
    )
        : HttpMessageHandler
    {
        // Owns the request history shared by every command a test sends.
        private readonly ConcurrentQueue<RecordedRequest> _requests = new();

        // Returns a detached snapshot so assertions observe completed requests without sharing mutable state.
        internal RecordedRequest[] GetRequests()
        {
            return [.. _requests];
        }

        /// <inheritdoc />
        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken
        )
        {
            // Capture the resolved endpoint and the serialized body before answering.
            var body = request.Content is null
                ? null
                : await request.Content.ReadAsStringAsync(cancellationToken);
            _requests.Enqueue(new RecordedRequest(request.Method, request.RequestUri, body));

            // Answer with the configured status, body, and media type.
            return new HttpResponseMessage(statusCode)
            {
                Content = new StringContent(content, Encoding.UTF8, mediaType),
                RequestMessage = request
            };
        }
    }

    // Holds one recorded request: its HTTP method, resolved URI, and serialized body (null when it has none).
    private sealed record RecordedRequest(HttpMethod Method, Uri Uri, string Body);
}
