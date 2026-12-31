namespace G4.WebDriver.Remote.Uia;

/// <summary>
/// Sets how the UIA driver server sends the keys of a <see cref="User32KeyboardInputRequest"/>.
/// </summary>
/// <remarks>The property names match the options of the server, so they are part of the wire contract.</remarks>
public class User32KeyboardInputOptions
{
    #region *** Constants    ***
    /// <summary>
    /// The pause after each key, in milliseconds, when the caller sets none.
    /// </summary>
    public const int DefaultDelay = 100;

    /// <summary>
    /// The keyboard layout when the caller sets none.
    /// </summary>
    public const string DefaultKeyboardLayout = "en-US";

    /// <summary>
    /// The longest pause, in milliseconds, that the server accepts.
    /// </summary>
    public const int MaxDelay = 60_000;
    #endregion

    #region *** Properties   ***
    /// <summary>
    /// Gets or sets the pause after each key, in milliseconds.
    /// </summary>
    /// <remarks>
    /// <c>0</c> means no pause. The server rejects a negative value and a value above <see cref="MaxDelay"/>.
    /// </remarks>
    public int Delay { get; set; } = DefaultDelay;

    /// <summary>
    /// Gets or sets the keyboard layout that gives the keys their characters, such as <c>en-US</c>.
    /// </summary>
    public string KeyboardLayout { get; set; } = DefaultKeyboardLayout;

    /// <summary>
    /// Gets or sets a value indicating whether all keys are held together, as in <c>Ctrl+C</c>.
    /// </summary>
    /// <remarks>
    /// When <c>false</c>, each key is pressed and released before the next one. The value counts for text too, so keep it
    /// <c>false</c> to type the characters one after another.
    /// </remarks>
    public bool StickyKeys { get; set; }
    #endregion
}
