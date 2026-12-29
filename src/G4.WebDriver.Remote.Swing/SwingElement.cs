using G4.WebDriver.Extensions;
using G4.WebDriver.Models;
using G4.WebDriver.Remote.Swing.Models;

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text.Json;

namespace G4.WebDriver.Remote.Swing;

/// <summary>
/// Represents a Swing control, or a cell, node, entry, or tab inside one, with the Swing commands that the W3C element
/// commands do not cover.
/// </summary>
/// <remarks>
/// The element holds only its reference and the owning driver's invoker and session. Child lookups return
/// <see cref="SwingElement"/> instances. The class lists <see cref="ISearchContext"/> again, so a child lookup made
/// through the <see cref="IWebElement"/> contract returns them as well.
/// </remarks>
/// <param name="driver">The driver that owns the session the element belongs to.</param>
/// <param name="id">The WebDriver element reference.</param>
public class SwingElement(IWebDriver driver, string id)
    : WebElement(driver, id), ISwingElement, ISearchContext
{
    #region *** Constants    ***
    // Names the W3C element-reference key that the server uses for a control.
    private const string ElementReferenceKey = "element-6066-11e4-a52e-4f735466cecf";
    #endregion

    #region *** Fields       ***
    // Holds the owning driver's invoker, which sends every Swing element command.
    private readonly IWebDriverCommandInvoker _invoker = driver.Invoker;

    // Holds the owning driver's session, whose opaque key fills the session placeholder of each route.
    private readonly SessionIdModel _session = ((IWebDriverSession)driver).Session;
    #endregion

    #region *** Methods      ***
    /// <summary>
    /// Finds the first child element that matches the locator and returns it as a <see cref="SwingElement"/>.
    /// </summary>
    /// <param name="by">The locator of the child element.</param>
    /// <returns>The matching child element.</returns>
    new public IWebElement FindElement(By by)
    {
        // Locate the child through the standard element command, then wrap it to keep the Swing members.
        var element = base.FindElement(by);

        return new SwingElement(Driver, element.Id);
    }

    /// <summary>
    /// Finds every child element that matches the locator and returns them as <see cref="SwingElement"/> instances.
    /// </summary>
    /// <param name="by">The locator of the child elements.</param>
    /// <returns>A read-only collection of the matching child elements; empty when nothing matches.</returns>
    new public IEnumerable<IWebElement> FindElements(By by)
    {
        // Locate the children through the standard element command and wrap each one to keep the Swing members.
        var elements = base
            .FindElements(by)
            .Select(element => (IWebElement)new SwingElement(Driver, element.Id))
            .ToList();

        return new ReadOnlyCollection<IWebElement>(elements);
    }

    /// <inheritdoc />
    public void CloseFrame()
    {
        // The application can ask a question first, so a frame that stays open is no failure.
        Send(commandName: "CloseSwingFrame", data: null);
    }

    /// <inheritdoc />
    public void CloseNode()
    {
        // A node that is already closed stays as it is.
        Send(commandName: "CloseSwingNode", data: null);
    }

    /// <inheritdoc />
    public void ExpandNode()
    {
        // The server waits, because many trees load their children when a node opens.
        Send(commandName: "ExpandSwingNode", data: null);
    }

    /// <inheritdoc />
    public IWebElement FindCell(IDictionary<string, string> where, string column)
    {
        // Require the texts, because a search without them has no row to find.
        ArgumentNullException.ThrowIfNull(argument: where);

        // Let the server search, so a row outside the visible part is found as well.
        var data = new SwingCellModel
        {
            Column = column,
            Where = where
        };

        return NewElement(Send(commandName: "FindSwingCell", data));
    }

    /// <inheritdoc />
    public IWebElement FindCell(int row, int column)
    {
        // Let the server search, so a row outside the visible part is found as well.
        var data = new SwingCellModel
        {
            Column = column,
            Row = row
        };

        return NewElement(Send(commandName: "FindSwingCell", data));
    }

    /// <inheritdoc />
    public IWebElement FindCell(int row, string column)
    {
        // Let the server search, so a row outside the visible part is found as well.
        var data = new SwingCellModel
        {
            Column = column,
            Row = row
        };

        return NewElement(Send(commandName: "FindSwingCell", data));
    }

    /// <inheritdoc />
    public IWebElement FindItem(int index)
    {
        // Let the server search, so an entry outside the visible part is found as well.
        var data = new SwingItemModel { Index = index };

        return NewElement(Send(commandName: "FindSwingItem", data));
    }

    /// <inheritdoc />
    public IWebElement FindItem(string text)
    {
        // Require the text before sending a request the server refuses.
        ArgumentNullException.ThrowIfNull(argument: text);

        // Let the server search, so an entry outside the visible part is found as well.
        var data = new SwingItemModel { Text = text };

        return NewElement(Send(commandName: "FindSwingItem", data));
    }

    /// <inheritdoc />
    public IWebElement FindNode(params string[] path)
    {
        // The server opens each folder on the way, because a closed one lists no children.
        return NewElement(Send(commandName: "FindSwingNode", data: NewPath(path, timeout: null)));
    }

    /// <inheritdoc />
    public IWebElement FindNode(string[] path, TimeSpan timeout)
    {
        // The server opens each folder on the way, because a closed one lists no children.
        return NewElement(Send(commandName: "FindSwingNode", data: NewPath(path, timeout)));
    }

    /// <inheritdoc />
    public object GetPropertyValue(string name)
    {
        // Require the name before sending a request the server refuses.
        ArgumentException.ThrowIfNullOrWhiteSpace(argument: name);

        // A request without a value reads the property.
        var data = new SwingPropertyModel { Name = name };

        return ConvertValue(Send(commandName: "InvokeSwingProperty", data));
    }

    /// <inheritdoc />
    public void InvokeContextMenu(params string[] path)
    {
        // One request opens the menu and chooses, because the menu closes when another window comes to the front.
        Send(commandName: "InvokeSwingContextMenu", data: NewPath(path, timeout: null));
    }

    /// <inheritdoc />
    public void InvokeContextMenu(string[] path, TimeSpan timeout)
    {
        // One request opens the menu and chooses, because the menu closes when another window comes to the front.
        Send(commandName: "InvokeSwingContextMenu", data: NewPath(path, timeout));
    }

    /// <inheritdoc />
    public void InvokeMenu(params string[] path)
    {
        // One request opens every menu on the way and chooses the last one.
        Send(commandName: "InvokeSwingElementMenu", data: NewPath(path, timeout: null));
    }

    /// <inheritdoc />
    public void InvokeMenu(string[] path, TimeSpan timeout)
    {
        // One request opens every menu on the way and chooses the last one.
        Send(commandName: "InvokeSwingElementMenu", data: NewPath(path, timeout));
    }

    /// <inheritdoc />
    public object InvokeMethod(string method, params object[] arguments)
    {
        // Require the name before sending a request the server refuses.
        ArgumentException.ThrowIfNullOrWhiteSpace(argument: method);

        // A method that is not on the allow-list fails with a WebDriver exception.
        var data = new SwingMethodCallModel
        {
            Arguments = arguments ?? [],
            Member = method
        };

        return ConvertValue(Send(commandName: "InvokeSwingMethod", data));
    }

    /// <inheritdoc />
    public void RestoreFrame()
    {
        // A frame that already has its normal size stays as it is.
        Send(commandName: "RestoreSwingFrame", data: null);
    }

    /// <inheritdoc />
    public void SetFiles(params string[] paths)
    {
        // The chooser closes when it accepts the files.
        var data = new SwingFilesModel { Paths = paths };
        Send(commandName: "SetSwingFiles", data);
    }

    /// <inheritdoc />
    public void SetFrameActive()
    {
        // Swing sends keys to the active frame only.
        Send(commandName: "SetSwingFrameActive", data: null);
    }

    /// <inheritdoc />
    public void SetFrameMaximized()
    {
        // A frame that is already maximized stays as it is.
        Send(commandName: "SetSwingFrameMaximized", data: null);
    }

    /// <inheritdoc />
    public void SetProperty(string name, object value)
    {
        // Require both, because the server takes a request without a value as a read.
        ArgumentException.ThrowIfNullOrWhiteSpace(argument: name);
        ArgumentNullException.ThrowIfNull(argument: value);

        // A property that is not on the allow-list fails with a WebDriver exception.
        var data = new SwingPropertyModel
        {
            Name = name,
            Value = value
        };
        Send(commandName: "InvokeSwingProperty", data);
    }

    // Converts the JSON value of a response into a plain .NET value: a text, a flag, a whole number as long, another
    // number as double, or null. The server returns no other kinds for methods and properties.
    private static object ConvertValue(WebDriverResponseModel response)
    {
        // Pass through anything that is not JSON, including the null value of an empty response.
        if (response.Value is not JsonElement element)
        {
            return response.Value;
        }

        // Separate cases keep each boxed type; one numeric expression widens every number to double.
        return element.ValueKind switch
        {
            JsonValueKind.String => element.GetString(),
            JsonValueKind.Number when element.TryGetInt64(out var number) => number,
            JsonValueKind.Number => element.GetDouble(),
            JsonValueKind.True or JsonValueKind.False => element.GetBoolean(),
            _ => null
        };
    }

    // Wraps the element reference of a response, so the caller keeps the Swing members on the control it found.
    private SwingElement NewElement(WebDriverResponseModel response)
    {
        var reference = ((JsonElement)response.Value).GetProperty(ElementReferenceKey);

        return new SwingElement(Driver, id: reference.GetString());
    }

    // Creates the body of a path command. Without a time the server uses its own.
    private static SwingPathModel NewPath(string[] path, TimeSpan? timeout)
    {
        return new SwingPathModel
        {
            Path = path,
            Timeout = (int?)timeout?.TotalMilliseconds
        };
    }

    // Sends one Swing command for this element. Each call copies the registered command, so elements used one after
    // another or in parallel never share a route or a body.
    private WebDriverResponseModel Send(string commandName, object data)
    {
        var command = _invoker.NewCommand(commandName);
        command.Session = _session.OpaqueKey;
        command.Element = Id;

        // The transport sends a body with every POST, so a command without data sends an empty object.
        command.Data = data ?? new object();

        return _invoker.Invoke(command);
    }
    #endregion
}
