using System;
using System.Collections.Generic;

namespace G4.WebDriver.Remote.Swing;

/// <summary>
/// Represents the element-level Swing commands that the W3C element commands do not cover.
/// </summary>
/// <remarks>
/// A command that does not fit the control fails with a WebDriver exception, and a control that is gone fails with a
/// stale-element exception.
/// </remarks>
public interface ISwingElement
{
    #region *** Methods      ***
    /// <summary>
    /// Closes an internal frame, or the window of the control.
    /// </summary>
    void CloseFrame();

    /// <summary>
    /// Collapses a node of a tree.
    /// </summary>
    void CloseNode();

    /// <summary>
    /// Expands a node of a tree and waits for its children.
    /// </summary>
    void ExpandNode();

    /// <summary>
    /// Finds a cell of a table by the texts of its row.
    /// </summary>
    /// <param name="where">The texts of the row by the header of their column.</param>
    /// <param name="column">The header of the column; null finds the whole row.</param>
    /// <returns>The cell or the row.</returns>
    IWebElement FindCell(IDictionary<string, string> where, string column);

    /// <summary>
    /// Finds a cell of a table by its positions.
    /// </summary>
    /// <param name="row">The position of the row from 0, in the order the user sees.</param>
    /// <param name="column">The position of the column from 0.</param>
    /// <returns>The cell.</returns>
    IWebElement FindCell(int row, int column);

    /// <summary>
    /// Finds a cell of a table by its row and the header of its column.
    /// </summary>
    /// <param name="row">The position of the row from 0, in the order the user sees.</param>
    /// <param name="column">The header of the column; null finds the whole row.</param>
    /// <returns>The cell or the row.</returns>
    IWebElement FindCell(int row, string column);

    /// <summary>
    /// Finds an entry of a list or a combo box, or a tab, by its position.
    /// </summary>
    /// <param name="index">The position from 0.</param>
    /// <returns>The entry or the tab.</returns>
    IWebElement FindItem(int index);

    /// <summary>
    /// Finds an entry of a list or a combo box, or a tab, by its text.
    /// </summary>
    /// <param name="text">The exact text. The first match wins.</param>
    /// <returns>The entry or the tab.</returns>
    IWebElement FindItem(string text);

    /// <summary>
    /// Opens the folders of a tree and finds a node.
    /// </summary>
    /// <param name="path">The exact texts from the top.</param>
    /// <returns>The node.</returns>
    IWebElement FindNode(params string[] path);

    /// <summary>
    /// Opens the folders of a tree and finds a node within a time.
    /// </summary>
    /// <param name="path">The exact texts from the top.</param>
    /// <param name="timeout">The time to wait for parts that load late.</param>
    /// <returns>The node.</returns>
    IWebElement FindNode(string[] path, TimeSpan timeout);

    /// <summary>
    /// Reads an allow-listed property of the control, such as <c>rowCount</c> of a table.
    /// </summary>
    /// <param name="name">The name of the property.</param>
    /// <returns>The value: a number, a flag, a text, or null.</returns>
    object GetPropertyValue(string name);

    /// <summary>
    /// Right-clicks the control and chooses an item of its context menu in one step.
    /// </summary>
    /// <param name="path">The exact texts from the top, such as <c>File</c>, <c>Export</c>, <c>PDF</c>.</param>
    void InvokeContextMenu(params string[] path);

    /// <summary>
    /// Right-clicks the control and chooses an item of its context menu within a time.
    /// </summary>
    /// <param name="path">The exact texts from the top, such as <c>File</c>, <c>Export</c>, <c>PDF</c>.</param>
    /// <param name="timeout">The time to wait for parts that load late.</param>
    void InvokeContextMenu(string[] path, TimeSpan timeout);

    /// <summary>
    /// Chooses an item below this menu, or from the menu bar of this internal frame.
    /// </summary>
    /// <param name="path">The exact texts from the top, such as <c>File</c>, <c>Export</c>, <c>PDF</c>.</param>
    void InvokeMenu(params string[] path);

    /// <summary>
    /// Chooses an item below this menu, or from the menu bar of this internal frame, within a time.
    /// </summary>
    /// <param name="path">The exact texts from the top, such as <c>File</c>, <c>Export</c>, <c>PDF</c>.</param>
    /// <param name="timeout">The time to wait for parts that load late.</param>
    void InvokeMenu(string[] path, TimeSpan timeout);

    /// <summary>
    /// Calls an allow-listed method of the control, such as <c>selectAll</c> of a text field.
    /// </summary>
    /// <param name="method">The name of the method.</param>
    /// <param name="arguments">The whole numbers and flags in call order.</param>
    /// <returns>The result: a number, a flag, a text, or null when there is none.</returns>
    object InvokeMethod(string method, params object[] arguments);

    /// <summary>
    /// Gives an internal frame its normal size.
    /// </summary>
    void RestoreFrame();

    /// <summary>
    /// Chooses files in a file chooser and confirms it.
    /// </summary>
    /// <param name="paths">The full paths on the machine of the application.</param>
    void SetFiles(params string[] paths);

    /// <summary>
    /// Brings an internal frame, or the window of the control, to the front.
    /// </summary>
    void SetFrameActive();

    /// <summary>
    /// Maximizes an internal frame.
    /// </summary>
    void SetFrameMaximized();

    /// <summary>
    /// Writes an allow-listed property of the control, such as <c>value</c> of a slider.
    /// </summary>
    /// <param name="name">The name of the property.</param>
    /// <param name="value">The new value: a whole number or a flag.</param>
    void SetProperty(string name, object value);
    #endregion
}
