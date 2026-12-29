using G4.WebDriver.Attributes;
using G4.WebDriver.Remote.Swing.Models;

using System;
using System.Collections.Generic;

namespace G4.WebDriver.Remote.Swing;

/// <summary>
/// Provides the options for a Java Swing WebDriver session, sent as the <c>swing:options</c> capability.
/// </summary>
/// <remarks>
/// Set <see cref="App"/> or <see cref="JavaArguments"/> to start an application, or <see cref="Attach"/> to use one
/// that already runs. The server ends an application with the session only when it started it. Every value is
/// written straight to the vendor options, and an unset (null) value is omitted.
/// </remarks>
[WebDriverOptions(prefix: "swing", optionsKey: "options")]
public class SwingOptions : WebDriverOptionsBase
{
    #region *** Constants    ***
    /// <summary>
    /// The browser name sent with Swing sessions, which grids and hubs can route on.
    /// </summary>
    public const string SwingBrowserName = "Swing";
    #endregion

    #region *** Fields       ***
    // Holds the Swing option values read back by the property getters; the base options mirror every change.
    private readonly Dictionary<string, object> _swingOptions = new(StringComparer.OrdinalIgnoreCase);
    #endregion

    #region *** Constructors ***
    /// <summary>
    /// Initializes a new instance of the <see cref="SwingOptions"/> class with the Swing browser name and no
    /// application, so the caller chooses one to start or to attach to.
    /// </summary>
    public SwingOptions()
    {
        // Name the browser up front so every session request carries a routable Swing browser name.
        BrowserName = SwingBrowserName;
    }
    #endregion

    #region *** Properties   ***
    /// <summary>
    /// Gets or sets the jar, or the program that starts the application.
    /// </summary>
    /// <remarks>
    /// Null when <see cref="JavaArguments"/> name the main class, or when the session attaches.
    /// </remarks>
    public string App
    {
        get => GetOption<string>(instance: this, key: "app");
        set => SetOption(instance: this, key: "app", value);
    }

    /// <summary>
    /// Gets or sets the arguments of the application.
    /// </summary>
    /// <remarks>
    /// Null starts the application without arguments.
    /// </remarks>
    public string[] Arguments
    {
        get => GetOption<string[]>(instance: this, key: "arguments");
        set => SetOption(instance: this, key: "arguments", value);
    }

    /// <summary>
    /// Gets or sets the running application to attach to.
    /// </summary>
    /// <remarks>
    /// Null starts an application instead. The server refuses a request that does both.
    /// </remarks>
    public SwingAttachModel Attach
    {
        get => GetOption<SwingAttachModel>(instance: this, key: "attach");
        set => SetOption(instance: this, key: "attach", value);
    }

    /// <summary>
    /// Gets or sets the arguments of the JVM, such as the class path and the main class.
    /// </summary>
    /// <remarks>
    /// Used for a jar or a main class only. A program that starts its own JVM reads its own settings.
    /// </remarks>
    public string[] JavaArguments
    {
        get => GetOption<string[]>(instance: this, key: "javaArguments");
        set => SetOption(instance: this, key: "javaArguments", value);
    }

    /// <summary>
    /// Gets or sets the Java program that runs a jar or a main class.
    /// </summary>
    /// <remarks>
    /// Null uses <c>java</c> from the search path of the server.
    /// </remarks>
    public string JavaPath
    {
        get => GetOption<string>(instance: this, key: "javaPath");
        set => SetOption(instance: this, key: "javaPath", value);
    }

    /// <summary>
    /// Gets or sets a value indicating whether actions move the real mouse and press the real keys.
    /// </summary>
    /// <remarks>
    /// Null and false send the events to the application only, so its window can stay in the background.
    /// </remarks>
    public bool? RealInput
    {
        get => GetOption<bool?>(instance: this, key: "realInput");
        set => SetOption(instance: this, key: "realInput", value);
    }

    /// <summary>
    /// Gets or sets the time in milliseconds until the first window of the application is open.
    /// </summary>
    /// <remarks>
    /// Null uses the setting of the server.
    /// </remarks>
    public int? StartTimeout
    {
        get => GetOption<int?>(instance: this, key: "startTimeout");
        set => SetOption(instance: this, key: "startTimeout", value);
    }

    /// <summary>
    /// Gets or sets the folder the application starts in.
    /// </summary>
    /// <remarks>
    /// Null uses the folder of the application.
    /// </remarks>
    public string WorkingDirectory
    {
        get => GetOption<string>(instance: this, key: "workingDirectory");
        set => SetOption(instance: this, key: "workingDirectory", value);
    }
    #endregion

    #region *** Methods      ***
    // Reads one Swing option for a property getter; an option that was never set, or was cleared, returns the
    // type's default (null). The helper only reads the instance's option state.
    private static T GetOption<T>(SwingOptions instance, string key)
    {
        // Return the stored value when present so the getter reflects the latest assignment.
        return instance._swingOptions.TryGetValue(key, out var value)
            ? (T)value
            : default;
    }

    // Stores one Swing option and mirrors it into the base vendor options, which the base class always serializes
    // under swing:options regardless of default values. A null value removes the option from both stores so the
    // server falls back to its own defaults.
    private static void SetOption(SwingOptions instance, string key, object value)
    {
        // Remove a cleared option from both stores so no stale value reaches the session request.
        if (value is null)
        {
            instance._swingOptions.Remove(key);
            instance.DeleteOption(key);

            return;
        }

        // Record the value for the getter and the capability conversion together so both views stay in sync.
        instance._swingOptions[key] = value;
        instance.AddOptions(key, value);
    }
    #endregion
}
