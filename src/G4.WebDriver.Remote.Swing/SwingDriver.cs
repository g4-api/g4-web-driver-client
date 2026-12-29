using G4.WebDriver.Exceptions;
using G4.WebDriver.Extensions;
using G4.WebDriver.Models;
using G4.WebDriver.Remote.Swing.Models;

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Net.Http;
using System.Text.Json;

namespace G4.WebDriver.Remote.Swing;

/// <summary>
/// Represents a WebDriver client for the Java Swing WebDriver server, extending <see cref="RemoteWebDriver"/> with the
/// Swing session commands.
/// </summary>
/// <remarks>
/// Creating the driver opens a session that starts an application or attaches to a running one, as
/// <see cref="SwingOptions"/> says. Ending the session ends the application only when the server started it. The class
/// lists <see cref="ISearchContext"/> again, so a lookup made through the <see cref="IWebDriver"/> contract also returns
/// <see cref="SwingElement"/> instances.
/// </remarks>
public class SwingDriver : RemoteWebDriver, ISwingDriver, ISearchContext
{
    #region *** Constants    ***
    // Names the W3C element-reference key that the server uses for a control.
    private const string ElementReferenceKey = "element-6066-11e4-a52e-4f735466cecf";
    #endregion

    #region *** Constructors ***
    /// <summary>
    /// Initializes a new instance of the <see cref="SwingDriver"/> class that starts the Swing driver server from the
    /// current directory with the specified options.
    /// </summary>
    /// <param name="options">The options that name the application to start or to attach to.</param>
    public SwingDriver(SwingOptions options)
        : this(session: options.ConvertToCapabilities().NewSessionModel())
    { }

    /// <summary>
    /// Initializes a new instance of the <see cref="SwingDriver"/> class that starts the Swing driver server from the
    /// current directory with the specified session model and a one-minute command timeout.
    /// </summary>
    /// <param name="session">The session model sent to the server.</param>
    public SwingDriver(SessionModel session)
        : this(
            driverService: new SwingWebDriverService(),
            session,
            timeout: TimeSpan.FromMinutes(1)
        )
    { }

    /// <summary>
    /// Initializes a new instance of the <see cref="SwingDriver"/> class with the specified command invoker and
    /// session model.
    /// </summary>
    /// <param name="invoker">The command invoker that sends every request.</param>
    /// <param name="session">The session model; <c>StartNewSession</c> false reuses an existing session.</param>
    public SwingDriver(IWebDriverCommandInvoker invoker, SessionModel session)
        : base(invoker, session)
    { }

    /// <summary>
    /// Initializes a new instance of the <see cref="SwingDriver"/> class that starts the Swing driver server from the
    /// specified directory with the specified options.
    /// </summary>
    /// <param name="binariesPath">The directory that contains the Swing driver server.</param>
    /// <param name="options">The options that name the application to start or to attach to.</param>
    public SwingDriver(string binariesPath, SwingOptions options)
        : this(binariesPath, session: options.ConvertToCapabilities().NewSessionModel())
    { }

    /// <summary>
    /// Initializes a new instance of the <see cref="SwingDriver"/> class that starts the Swing driver server from the
    /// specified directory with the specified session model and a one-minute command timeout.
    /// </summary>
    /// <param name="binariesPath">The directory that contains the Swing driver server.</param>
    /// <param name="session">The session model sent to the server.</param>
    public SwingDriver(string binariesPath, SessionModel session)
        : this(
            driverService: new SwingWebDriverService(binariesPath),
            session,
            timeout: TimeSpan.FromMinutes(1)
        )
    { }

    /// <summary>
    /// Initializes a new instance of the <see cref="SwingDriver"/> class with the specified remote server address,
    /// options, and a one-minute command timeout.
    /// </summary>
    /// <param name="remoteServerAddress">The address of a running Swing driver server or grid.</param>
    /// <param name="options">The options that name the application to start or to attach to.</param>
    public SwingDriver(Uri remoteServerAddress, SwingOptions options)
        : this(
            remoteServerAddress,
            options,
            timeout: TimeSpan.FromMinutes(1)
        )
    { }

    /// <summary>
    /// Initializes a new instance of the <see cref="SwingDriver"/> class with the specified driver service, options,
    /// and command timeout.
    /// </summary>
    /// <param name="driverService">The service that starts and owns the server process.</param>
    /// <param name="options">The options that name the application to start or to attach to.</param>
    /// <param name="timeout">The time within which the server has to answer each command.</param>
    public SwingDriver(SwingWebDriverService driverService, SwingOptions options, TimeSpan timeout)
        : this(
            driverService,
            session: options.ConvertToCapabilities().NewSessionModel(),
            timeout
        )
    { }

    /// <summary>
    /// Initializes a new instance of the <see cref="SwingDriver"/> class with the specified driver service, session
    /// model, and command timeout.
    /// </summary>
    /// <param name="driverService">The service that starts and owns the server process.</param>
    /// <param name="session">The session model sent to the server.</param>
    /// <param name="timeout">The time within which the server has to answer each command.</param>
    public SwingDriver(SwingWebDriverService driverService, SessionModel session, TimeSpan timeout)
        : base(new WebDriverCommandInvoker(driverService, timeout), session)
    { }

    /// <summary>
    /// Initializes a new instance of the <see cref="SwingDriver"/> class with the specified remote server address,
    /// options, and command timeout.
    /// </summary>
    /// <param name="remoteServerAddress">The address of a running Swing driver server or grid.</param>
    /// <param name="options">The options that name the application to start or to attach to.</param>
    /// <param name="timeout">The time within which the server has to answer each command.</param>
    public SwingDriver(Uri remoteServerAddress, SwingOptions options, TimeSpan timeout)
        : this(
            remoteServerAddress,
            session: options.ConvertToCapabilities().NewSessionModel(),
            timeout
        )
    { }

    /// <summary>
    /// Initializes a new instance of the <see cref="SwingDriver"/> class with the specified remote server address,
    /// session model, and command timeout.
    /// </summary>
    /// <param name="remoteServerAddress">The address of a running Swing driver server or grid.</param>
    /// <param name="session">The session model sent to the server.</param>
    /// <param name="timeout">The time within which the server has to answer each command.</param>
    public SwingDriver(Uri remoteServerAddress, SessionModel session, TimeSpan timeout)
        : this(invoker: new WebDriverCommandInvoker(remoteServerAddress, timeout), session)
    { }
    #endregion

    #region *** Methods      ***
    /// <summary>
    /// Finds the first element that matches the locator and returns it as a <see cref="SwingElement"/>.
    /// </summary>
    /// <param name="by">The locator of the element.</param>
    /// <returns>The matching element.</returns>
    new public IWebElement FindElement(By by)
    {
        // Locate the element through the standard command, then wrap it to expose the Swing members.
        var element = base.FindElement(by);

        return new SwingElement(driver: this, id: element.Id);
    }

    /// <summary>
    /// Finds every element that matches the locator and returns them as <see cref="SwingElement"/> instances.
    /// </summary>
    /// <param name="by">The locator of the elements.</param>
    /// <returns>A read-only collection of the matching elements; empty when nothing matches.</returns>
    new public IEnumerable<IWebElement> FindElements(By by)
    {
        // Locate the elements through the standard command and wrap each one to expose the Swing members.
        var elements = base
            .FindElements(by)
            .Select(element => (IWebElement)new SwingElement(driver: this, id: element.Id))
            .ToList();

        return new ReadOnlyCollection<IWebElement>(elements);
    }

    /// <inheritdoc />
    public IWebElement FindElementAt(int x, int y)
    {
        // The place is a point of the screen, so the current window has to be open there.
        var data = new SwingPointModel
        {
            X = x,
            Y = y
        };
        var response = Send(commandName: "FindSwingElementAt", element: null, data);
        var reference = ((JsonElement)response.Value).GetProperty(ElementReferenceKey);

        return new SwingElement(driver: this, id: reference.GetString());
    }

    /// <inheritdoc />
    public string GetDocument()
    {
        // Read the XML body from the raw response, because the server writes the document outside the JSON value.
        return ReadDocument(Send(commandName: "GetSwingDocument", element: null, data: null));
    }

    /// <inheritdoc />
    public string GetDocument(By by)
    {
        // Find the element first, because the route of the server takes a reference and no locator.
        var element = FindElement(by);

        return ReadDocument(Send(commandName: "GetSwingElementDocument", element.Id, data: null));
    }

    /// <inheritdoc />
    public void InvokeMenu(params string[] path)
    {
        // One request opens every menu on the way and chooses the last one.
        Send(
            commandName: "InvokeSwingMenu",
            element: null,
            data: new SwingPathModel { Path = path }
        );
    }

    /// <inheritdoc />
    public void InvokeMenu(string[] path, TimeSpan timeout)
    {
        // The server waits for each part, because some applications fill a menu when it opens.
        var data = new SwingPathModel
        {
            Path = path,
            Timeout = (int)timeout.TotalMilliseconds
        };
        Send(commandName: "InvokeSwingMenu", element: null, data);
    }

    /// <inheritdoc />
    protected override IEnumerable<(string Name, WebDriverCommandModel Command)> GetCustomCommands()
    {
        // Name the shared start of the routes once so the registry lines stay readable.
        const string elementRoute = "/session/$[session]/swing/element/$[element]";

        // Register each Swing route once; every call copies its template, so the routes stay reusable.
        return
        [
            // Element
            ("CloseSwingFrame", NewCommand(HttpMethod.Post, route: $"{elementRoute}/close")),
            ("CloseSwingNode", NewCommand(HttpMethod.Post, route: $"{elementRoute}/collapse")),
            ("ExpandSwingNode", NewCommand(HttpMethod.Post, route: $"{elementRoute}/expand")),
            ("FindSwingCell", NewCommand(HttpMethod.Post, route: $"{elementRoute}/cell")),
            ("FindSwingItem", NewCommand(HttpMethod.Post, route: $"{elementRoute}/item")),
            ("FindSwingNode", NewCommand(HttpMethod.Post, route: $"{elementRoute}/node")),
            (
                "InvokeSwingContextMenu",
                NewCommand(HttpMethod.Post, route: $"{elementRoute}/contextmenu")
            ),
            ("InvokeSwingElementMenu", NewCommand(HttpMethod.Post, route: $"{elementRoute}/menu")),
            ("InvokeSwingMethod", NewCommand(HttpMethod.Post, route: $"{elementRoute}/call")),
            ("InvokeSwingProperty", NewCommand(HttpMethod.Post, route: $"{elementRoute}/property")),
            ("RestoreSwingFrame", NewCommand(HttpMethod.Post, route: $"{elementRoute}/restore")),
            ("SetSwingFiles", NewCommand(HttpMethod.Post, route: $"{elementRoute}/files")),
            ("SetSwingFrameActive", NewCommand(HttpMethod.Post, route: $"{elementRoute}/activate")),
            (
                "SetSwingFrameMaximized",
                NewCommand(HttpMethod.Post, route: $"{elementRoute}/maximize")
            ),
            (
                "GetSwingElementDocument",
                NewCommand(HttpMethod.Get, route: "/session/$[session]/element/$[element]/dom")
            ),
            // Session
            (
                "FindSwingElementAt",
                NewCommand(HttpMethod.Post, route: "/session/$[session]/swing/element/at")
            ),
            ("GetSwingDocument", NewCommand(HttpMethod.Get, route: "/session/$[session]/dom")),
            (
                "InvokeSwingMenu",
                NewCommand(HttpMethod.Post, route: "/session/$[session]/swing/menu")
            )
        ];

        // Creates one command template for the registry; the template is copied before every invocation.
        static WebDriverCommandModel NewCommand(HttpMethod method, string route) => new()
        {
            Method = method,
            Route = route
        };
    }

    // Sends one Swing command. Each call copies the registered command, so calls never share a route or a body.
    private WebDriverResponseModel Send(string commandName, string element, object data)
    {
        var command = Invoker.NewCommand(commandName);
        command.Session = Session.OpaqueKey;
        command.Element = element;
        command.Data = data;

        return Invoker.Invoke(command);
    }

    // Reads the XML document from a successful response. The server writes the document as raw XML, so the body
    // comes from the transport response instead of the JSON value; JSON protocol errors were already raised by
    // the invoker. A failed status with an XML error document is raised here as a WebDriver exception.
    private static string ReadDocument(WebDriverResponseModel response)
    {
        // Treat a missing transport response as an empty document, which only an empty server reply produces.
        var transportResponse = response.WebDriverResponse;
        if (transportResponse is null)
        {
            return string.Empty;
        }

        // Read the raw body once; it holds either the document or the server's XML error document.
        var document = transportResponse.Content.ReadAsStringAsync().GetAwaiter().GetResult();

        // Report a failed status with the server's error document so the caller sees why it failed.
        if (!transportResponse.IsSuccessStatusCode)
        {
            var statusCode = (int)transportResponse.StatusCode;
            var message = $"The control tree document request failed with status {statusCode}: {document}";
            throw new WebDriverException(message);
        }

        return document;
    }
    #endregion
}
