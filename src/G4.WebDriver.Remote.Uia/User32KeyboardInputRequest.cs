using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace G4.WebDriver.Remote.Uia;

/// <summary>
/// Describes one native keyboard input: either keys by name or text to type.
/// </summary>
/// <remarks>
/// Set <see cref="ScanCodes"/> or <see cref="Text"/>, never both. The value that is not set stays out of the request,
/// because the server has one endpoint for keys and another one for text.
/// </remarks>
public class User32KeyboardInputRequest
{
    #region *** Properties   ***
    /// <summary>
    /// Gets or sets the options of the input.
    /// </summary>
    /// <remarks>A <c>null</c> value uses the default options.</remarks>
    public User32KeyboardInputOptions Options { get; set; } = new();

    /// <summary>
    /// Gets or sets the names of the keys to press, in order, such as <c>Ctrl</c> and <c>C</c>.
    /// </summary>
    /// <remarks><c>GET /scancodes</c> on the server lists the names.</remarks>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IEnumerable<string> ScanCodes { get; set; }

    /// <summary>
    /// Gets or sets the text to type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string Text { get; set; }
    #endregion
}
