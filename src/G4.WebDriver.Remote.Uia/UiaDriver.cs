using G4.WebDriver.Extensions;
using G4.WebDriver.Models;

using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Collections.ObjectModel;
using System.Linq;

namespace G4.WebDriver.Remote.Uia
{
    /// <summary>
    /// Represents a WebDriver implementation for UI Automation (UIA), extending the <see cref="RemoteWebDriver"/>.
    /// </summary>
    public class UiaDriver : RemoteWebDriver, IUser32Driver
    {
        #region *** Constants    ***
        // The time a key takes on the server without its pause, in milliseconds. The server holds every key for ten
        // milliseconds, and the Windows timer rounds that up.
        private const int KeyTimeMilliseconds = 20;

        // The target time of one keyboard request on the server, in milliseconds. Longer input is sent in parts, except a
        // held chord, because a command fails after one minute by default while the server keeps typing.
        private const int MaxRequestTimeMilliseconds = 20_000;
        #endregion

        #region *** Constructors ***
        /// <summary>
        /// Initializes a new instance of the UiaDriver class.
        /// </summary>
        public UiaDriver()
            : this(new UiaOptions())
        {
            // Additional initialization logic can be added here if needed.
        }

        /// <summary>
        /// Initializes a new instance of the UiaDriver class using the specified options.
        /// </summary>
        /// <param name="options">The UiaOptions to be used with the Uia driver.</param>
        public UiaDriver(UiaOptions options)
            : this(options.ConvertToCapabilities().NewSessionModel())
        {
            // Additional initialization logic can be added here if needed.
        }

        /// <summary>
        /// Initializes a new instance of the UiaDriver class using the specified options.
        /// </summary>
        /// <param name="session">The SessionModel to be used with the Uia driver.</param>
        public UiaDriver(SessionModel session)
            : this(new UiaWebDriverService(), session, TimeSpan.FromMinutes(1))
        {
            // Additional initialization logic can be added here if needed.
        }

        /// <summary>
        /// Initializes a new instance of the UiaDriver class using the specified driver service.
        /// </summary>
        /// <param name="driverService">The UiaWebDriverService used to initialize the driver.</param>
        public UiaDriver(UiaWebDriverService driverService)
            : this(driverService, new UiaOptions(), TimeSpan.FromMinutes(1))
        {
            // Additional initialization logic can be added here if needed.
        }

        /// <summary>
        /// Initializes a new instance of the UiaDriver class using the specified path
        /// to the directory containing Uia.DriverServer.exe.
        /// </summary>
        /// <param name="binariesPath">The full path to the directory containing Uia.DriverServer.exe.</param>
        public UiaDriver(string binariesPath)
            : this(binariesPath, new UiaOptions())
        {
            // Additional initialization logic can be added here if needed.
        }

        /// <summary>
        /// Initializes a new instance of the UiaDriver class using the specified path
        /// to the directory containing Uia.DriverServer.exe.
        /// </summary>
        /// <param name="binariesPath">The full path to the directory containing Uia.DriverServer.exe.</param>
        /// <param name="options">The UiaOptions to be used with the Uia driver.</param>
        public UiaDriver(string binariesPath, UiaOptions options)
            : this(binariesPath, options.ConvertToCapabilities().NewSessionModel())
        {
            // Additional initialization logic can be added here if needed.
        }

        /// <summary>
        /// Initializes a new instance of the UiaDriver class using the specified path
        /// to the directory containing Uia.DriverServer.exe.
        /// </summary>
        /// <param name="binariesPath">The full path to the directory containing Uia.DriverServer.exe.</param>
        /// <param name="session">The SessionModel to be used with the Uia driver.</param>
        public UiaDriver(string binariesPath, SessionModel session)
            : this(new UiaWebDriverService(binariesPath), session, TimeSpan.FromMinutes(1))
        {
            // Additional initialization logic can be added here if needed.
        }

        /// <summary>
        /// Initializes a new instance of the UiaDriver class using the specified path
        /// to the directory containing Uia.DriverServer.exe.
        /// </summary>
        /// <param name="driverService">The UiaWebDriverService used to initialize the driver.</param>
        /// <param name="options">The UiaOptions to be used with the Uia driver.</param>
        /// <param name="timeout">The timeout within which the server must respond.</param>
        public UiaDriver(UiaWebDriverService driverService, UiaOptions options, TimeSpan timeout)
            : this(driverService, options.ConvertToCapabilities().NewSessionModel(), timeout)
        {
            // Additional initialization logic can be added here if needed.
        }

        /// <summary>
        /// Initializes a new instance of the UiaDriver class using the specified path
        /// to the directory containing Uia.DriverServer.exe.
        /// </summary>
        /// <param name="driverService">The UiaWebDriverService used to initialize the driver.</param>
        /// <param name="session">The SessionModel to be used with the Uia driver.</param>
        /// <param name="timeout">The timeout within which the server must respond.</param>
        public UiaDriver(UiaWebDriverService driverService, SessionModel session, TimeSpan timeout)
            : base(new WebDriverCommandInvoker(driverService, timeout), session)
        {
            // Additional initialization logic can be added here if needed.
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UiaDriver"/> class with the specified remote server address.
        /// Uses default <see cref="UiaOptions"/> and timeout of 1 minute.
        /// </summary>
        /// <param name="remoteServerAddress">The address of the remote WebDriver server.</param>
        public UiaDriver(Uri remoteServerAddress)
            : this(remoteServerAddress, new UiaOptions())
        {
            // Additional initialization logic can be added here if needed.
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UiaDriver"/> class with the specified remote server address and options.
        /// Uses default timeout of 1 minute.
        /// </summary>
        /// <param name="remoteServerAddress">The address of the remote WebDriver server.</param>
        /// <param name="options">The options for the Uia driver.</param>
        public UiaDriver(Uri remoteServerAddress, UiaOptions options)
            : this(remoteServerAddress, options, TimeSpan.FromMinutes(1))
        {
            // Additional initialization logic can be added here if needed.
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UiaDriver"/> class with the specified remote server address, options, and timeout.
        /// </summary>
        /// <param name="remoteServerAddress">The address of the remote WebDriver server.</param>
        /// <param name="options">The options for the Uia driver.</param>
        /// <param name="timeout">The command execution timeout.</param>
        public UiaDriver(Uri remoteServerAddress, UiaOptions options, TimeSpan timeout)
            : this(remoteServerAddress, options.ConvertToCapabilities().NewSessionModel(), timeout)
        {
            // Additional initialization logic can be added here if needed.
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UiaDriver"/> class using the specified remote server address, session, and timeout.
        /// </summary>
        /// <param name="remoteServerAddress">The address of the remote WebDriver server.</param>
        /// <param name="session">The session model associated with the WebDriver driver.</param>
        /// <param name="timeout">The timeout duration for WebDriver commands.</param>
        public UiaDriver(Uri remoteServerAddress, SessionModel session, TimeSpan timeout)
            : this(new WebDriverCommandInvoker(remoteServerAddress, timeout), session)
        {
            // Additional initialization logic can be added here if needed.
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UiaDriver"/> class using the specified WebDriver command invoker and session.
        /// </summary>
        /// <param name="invoker">The WebDriver command invoker for the driver.</param>
        /// <param name="session">The session model associated with the WebDriver driver.</param>
        public UiaDriver(IWebDriverCommandInvoker invoker, SessionModel session)
            : base(invoker, session)
        {
            // Additional initialization logic can be added here if needed.
        }
        #endregion

        #region *** Methods      ***
        /// <inheritdoc />
        protected override IEnumerable<(string Name, WebDriverCommandModel Command)> GetCustomCommands()
        {
            // Helper method to create a new WebDriverCommandModel with the specified HTTP method and route.
            static WebDriverCommandModel NewCommand(HttpMethod method, string route) => new()
            {
                Method = method,
                Route = route
            };

            // Return a list of custom commands, each with a unique name and corresponding route.
            return
            [
                // Element
                ("GetUser32Attribute", NewCommand(HttpMethod.Get, "/session/$[session]/element/$[element]/attribute/$[attributeName]")),
                ("MoveUser32MouseToElement", NewCommand(HttpMethod.Post, "/session/$[session]/user32/element/$[element]/mouse/move")),
                ("SendUser32ClickToElement", NewCommand(HttpMethod.Post, "/session/$[session]/user32/element/$[element]/click")),
                ("SendUser32DoubleClickToElement", NewCommand(HttpMethod.Post, "/session/$[session]/user32/element/$[element]/dclick")),
                ("SetUser32Focus", NewCommand(HttpMethod.Get, "/session/$[session]/user32/element/$[element]/focus")),
                // Session
                ("SendUser32Inputs", NewCommand(HttpMethod.Post, "/session/$[session]/user32/inputs")),
                ("SendUser32Keys", NewCommand(HttpMethod.Post, "/session/$[session]/user32/value"))
            ];
        }

        /// <inheritdoc />
        new public IWebElement FindElement(By by)
        {
            // Find the element using the base class method
            var element = base.FindElement(by);

            // Return a new UiaElement instance with the found element ID
            return new UiaElement(driver: this, id: element.Id);
        }

        /// <inheritdoc />
        new public IEnumerable<IWebElement> FindElements(By by)
        {
            // Find the elements using the base class method
            var elements = base
                .FindElements(by)
                .Select(i => (IWebElement)new UiaElement(driver: this, id: i.Id))
                .ToList();

            // Return a read-only collection of the found elements
            return new ReadOnlyCollection<IWebElement>(elements);
        }

        /// <inheritdoc />
        public void SendInputs(params string[] codes)
        {
            SendInputs(1, codes);
        }

        /// <inheritdoc />
        public void SendInputs(int repeat, params string[] codes)
        {
            // Send the keys once per repeat. The server presses them with the default options.
            for (var i = 0; i < repeat; i++)
            {
                SendKeyboardInput(new User32KeyboardInputRequest { ScanCodes = codes });

                // Wait for a short interval before sending the next input
                Thread.Sleep(100);
            }
        }

        /// <inheritdoc />
        /// <remarks>
        /// Input that takes the server more than about 20 seconds is sent in several requests, because one command
        /// fails after a minute by default. The server checks each request on its own: when a later part holds an
        /// unsupported key, the earlier parts are already typed. A held chord is always one request.
        /// </remarks>
        /// <exception cref="ArgumentNullException">The request is <c>null</c>.</exception>
        /// <exception cref="ArgumentException">The request holds both keys and text, or neither.</exception>
        /// <exception cref="ArgumentOutOfRangeException">The delay is outside the range that the server accepts.</exception>
        public void SendKeyboardInput(User32KeyboardInputRequest request)
        {
            // Check the request first, so a wrong one presses no key at all.
            AssertRequest(request);

            // Turn both kinds of input into a list, so long input is split the same way.
            var options = request.Options ?? new User32KeyboardInputOptions();
            string[] keys = request.Text == null
                ? [.. request.ScanCodes]
                : [.. request.Text.Select(i => $"{i}")];

            // Count the time of the keys themselves too, because long text without a pause also takes minutes.
            var keyTime = options.Delay + KeyTimeMilliseconds;

            // Send a held chord, and input that ends well before the command timeout, as one request.
            if (options.StickyKeys || (long)keys.Length * keyTime <= MaxRequestTimeMilliseconds)
            {
                SendPart(driver: this, NewPart(request, part: keys, delay: options.Delay));

                return;
            }

            // Send long input in parts. A pause that is too long for one request is waited for here instead.
            var isLongDelay = keyTime > MaxRequestTimeMilliseconds;
            var size = isLongDelay
                ? 1
                : MaxRequestTimeMilliseconds / keyTime;
            var (serverDelay, clientDelay) = isLongDelay
                ? (0, options.Delay)
                : (options.Delay, 0);

            // Keep the order of the keys, and wait between the parts only when the server does not.
            foreach (var part in keys.Chunk(size))
            {
                SendPart(driver: this, NewPart(request, part, delay: serverDelay));
                Thread.Sleep(clientDelay);
            }

            return;

            // Rejects a request that the server cannot match to one endpoint, or whose delay it does not accept.
            static void AssertRequest(User32KeyboardInputRequest request)
            {
                // Stop at a missing request before its members are read.
                ArgumentNullException.ThrowIfNull(argument: request);

                // Require exactly one kind of input: keys or text.
                var isKeys = request.ScanCodes != null;
                var isText = request.Text != null;

                if (isKeys == isText)
                {
                    const string message = "Set either the scan codes or the text.";
                    throw new ArgumentException(message, nameof(request));
                }

                // Check the delay here, because long pauses are waited for in this process and never reach the server.
                var delay = request.Options?.Delay ?? User32KeyboardInputOptions.DefaultDelay;

                if (delay is < 0 or > User32KeyboardInputOptions.MaxDelay)
                {
                    var message = $"The delay must be from 0 to {User32KeyboardInputOptions.MaxDelay} milliseconds.";
                    throw new ArgumentOutOfRangeException(nameof(request), delay, message);
                }
            }

            // Creates the request for one part, with every option set, because an older server fails without them.
            static User32KeyboardInputRequest NewPart(
                User32KeyboardInputRequest request,
                string[] part,
                int delay
            )
            {
                // Keep the kind of the input, because it selects the endpoint.
                var options = request.Options ?? new User32KeyboardInputOptions();
                var isText = request.Text != null;

                return new User32KeyboardInputRequest
                {
                    Options = new User32KeyboardInputOptions
                    {
                        Delay = delay,
                        KeyboardLayout = options.KeyboardLayout,
                        StickyKeys = options.StickyKeys
                    },
                    ScanCodes = isText
                        ? null
                        : part,
                    Text = isText
                        ? string.Concat(part)
                        : null
                };
            }
        }

        /// <inheritdoc />
        public void SendKeys(string text)
        {
            SendKeys(repeat: 1, text);
        }

        /// <inheritdoc />
        public void SendKeys(string text, TimeSpan delay)
        {
            // Iterate through each character in the provided text.
            foreach (var character in text)
            {
                // Send the current character without a pause of the server, because the pause follows here.
                SendKeyboardInput(new User32KeyboardInputRequest
                {
                    Options = new User32KeyboardInputOptions { Delay = 0 },
                    Text = $"{character}"
                });

                // Wait for the specified delay before sending the next key.
                Thread.Sleep(delay);
            }
        }

        /// <inheritdoc />
        public void SendKeys(int repeat, string text)
        {
            // Send the text once per repeat. The server types it with the default options.
            for (var i = 0; i < repeat; i++)
            {
                SendKeyboardInput(new User32KeyboardInputRequest { Text = text });

                // Wait for a short interval before sending the next input
                Thread.Sleep(100);
            }
        }

        // Sends one request to the endpoint of its input and waits for the answer, which carries the server's error.
        private static void SendPart(UiaDriver driver, User32KeyboardInputRequest request)
        {
            // Text and keys have endpoints of their own.
            var commandName = request.Text == null
                ? "SendUser32Inputs"
                : "SendUser32Keys";
            var command = driver.Invoker.NewCommand(commandName);

            // Address the open session, and return only when the server has pressed the keys.
            command.Session = driver.Session.OpaqueKey;
            command.Data = request;
            driver.Invoker.Invoke(command);
        }
        #endregion
    }
}
