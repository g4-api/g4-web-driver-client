using G4.WebDriver.Exceptions;
using G4.WebDriver.Models;

using System;

namespace G4.WebDriver.Remote.Swing;

/// <summary>
/// Represents the session-level Swing commands that the W3C WebDriver protocol does not cover.
/// </summary>
public interface ISwingDriver
{
    #region *** Methods      ***
    /// <summary>
    /// Finds the element at a place of the screen in the current window.
    /// </summary>
    /// <param name="x">The horizontal position in the coordinates that element rectangles use.</param>
    /// <param name="y">The vertical position in the coordinates that element rectangles use.</param>
    /// <returns>The innermost element at this place.</returns>
    IWebElement FindElementAt(int x, int y);

    /// <summary>
    /// Gets the control tree of every open window as an XML document.
    /// </summary>
    /// <returns>The XML document.</returns>
    string GetDocument();

    /// <summary>
    /// Gets the control tree below the first element that matches the locator as an XML document.
    /// </summary>
    /// <param name="by">The locator of the element.</param>
    /// <returns>The XML document.</returns>
    /// <exception cref="NoSuchElementException">Thrown when no element matches the locator.</exception>
    string GetDocument(By by);

    /// <summary>
    /// Chooses an item from the menu bar of the current window.
    /// </summary>
    /// <param name="path">The exact texts from the top, such as <c>File</c>, <c>Export</c>, <c>PDF</c>.</param>
    void InvokeMenu(params string[] path);

    /// <summary>
    /// Chooses an item from the menu bar of the current window within a time.
    /// </summary>
    /// <param name="path">The exact texts from the top, such as <c>File</c>, <c>Export</c>, <c>PDF</c>.</param>
    /// <param name="timeout">The time to wait for parts that load late.</param>
    void InvokeMenu(string[] path, TimeSpan timeout);
    #endregion
}
