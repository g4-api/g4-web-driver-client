using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace G4.WebDriver.Remote.Swing.Models;

/// <summary>
/// Selects the running application a session attaches to. Every member that is set must match.
/// </summary>
public class SwingAttachModel
{
    #region *** Properties   ***
    /// <summary>
    /// Gets or sets the main class, or the path or file name of the jar. Null matches every application.
    /// </summary>
    public string MainClass { get; set; }

    /// <summary>
    /// Gets or sets the identifier of the process. Null matches every application.
    /// </summary>
    public int? ProcessId { get; set; }

    /// <summary>
    /// Gets or sets the exact title of one window, in any casing. Null matches every application.
    /// </summary>
    public string WindowTitle { get; set; }
    #endregion
}

/// <summary>
/// Represents the request body that finds a cell of a table, or a whole row when there is no column.
/// </summary>
public class SwingCellModel
{
    #region *** Properties   ***
    /// <summary>
    /// Gets or sets the column: its header as a string or its position as a number. Null names the whole row.
    /// </summary>
    public object Column { get; set; }

    /// <summary>
    /// Gets or sets the position of the row in the order the user sees. Null searches with <see cref="Where"/>.
    /// </summary>
    public int? Row { get; set; }

    /// <summary>
    /// Gets or sets the texts of the row by the header of their column. Used when <see cref="Row"/> is null.
    /// </summary>
    public IDictionary<string, string> Where { get; set; }
    #endregion
}

/// <summary>
/// Represents the request body that chooses files in a file chooser.
/// </summary>
public class SwingFilesModel
{
    #region *** Properties   ***
    /// <summary>
    /// Gets or sets the full paths on the machine of the application.
    /// </summary>
    [Required]
    public string[] Paths { get; set; }
    #endregion
}

/// <summary>
/// Represents the request body that finds an entry of a list or a combo box, or a tab.
/// </summary>
public class SwingItemModel
{
    #region *** Properties   ***
    /// <summary>
    /// Gets or sets the position from 0. Used when <see cref="Text"/> is null.
    /// </summary>
    public int? Index { get; set; }

    /// <summary>
    /// Gets or sets the exact text. The first match wins.
    /// </summary>
    public string Text { get; set; }
    #endregion
}

/// <summary>
/// Represents the request body that calls an allow-listed method on a control.
/// </summary>
/// <remarks>
/// This is the client copy of the server's contract; the server rejects methods that are not on its allow-list.
/// </remarks>
public class SwingMethodCallModel
{
    #region *** Properties   ***
    /// <summary>
    /// Gets or sets the arguments in call order: whole numbers and flags. An empty list means none.
    /// </summary>
    public IList<object> Arguments { get; set; } = [];

    /// <summary>
    /// Gets or sets the name of the method, such as <c>selectAll</c>.
    /// </summary>
    [Required]
    public string Member { get; set; }
    #endregion
}

/// <summary>
/// Represents the request body that names a node of a tree or an item of a menu by the texts that lead to it.
/// </summary>
public class SwingPathModel
{
    #region *** Properties   ***
    /// <summary>
    /// Gets or sets the exact texts from the top.
    /// </summary>
    [Required]
    public string[] Path { get; set; }

    /// <summary>
    /// Gets or sets the time in milliseconds to wait for parts that load late. Null uses the server's 3 seconds.
    /// </summary>
    public int? Timeout { get; set; }
    #endregion
}

/// <summary>
/// Represents the request body that finds the element at a place of the screen.
/// </summary>
public class SwingPointModel
{
    #region *** Properties   ***
    /// <summary>
    /// Gets or sets the horizontal position in the coordinates that element rectangles use.
    /// </summary>
    public int X { get; set; }

    /// <summary>
    /// Gets or sets the vertical position in the coordinates that element rectangles use.
    /// </summary>
    public int Y { get; set; }
    #endregion
}

/// <summary>
/// Represents the request body that reads or writes an allow-listed property of a control.
/// </summary>
/// <remarks>
/// This is the client copy of the server's contract; the server rejects properties that are not on its allow-list.
/// </remarks>
public class SwingPropertyModel
{
    #region *** Properties   ***
    /// <summary>
    /// Gets or sets the name of the property, such as <c>value</c>.
    /// </summary>
    [Required]
    public string Name { get; set; }

    /// <summary>
    /// Gets or sets the new value: a whole number or a flag. Null reads the property.
    /// </summary>
    public object Value { get; set; }
    #endregion
}
