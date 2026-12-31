using System;

namespace G4.WebDriver.Remote.Uia
{
    /// <summary>
    /// Represents a web driver that can interact with the user32.dll for native Windows UI automation.
    /// </summary>
    public interface IUser32Driver
    {
        /// <summary>
        /// Sends input scan codes to the WebDriver server.
        /// </summary>
        /// <param name="codes">The scan codes to send.</param>
        public void SendInputs(params string[] codes);

        /// <summary>
        /// Sends input scan codes to the WebDriver server multiple times.
        /// </summary>
        /// <param name="repeat">The number of times to repeat the input.</param>
        /// <param name="codes">The scan codes to send.</param>
        public void SendInputs(int repeat, params string[] codes);

        /// <summary>
        /// Sends one keyboard input with its layout, delay and sticky mode.
        /// </summary>
        /// <remarks>
        /// Set either the keys or the text of the request, never both. A server error, such as an unknown key, is thrown
        /// to the caller.
        /// </remarks>
        /// <param name="request">The keys or the text to send, and the options.</param>
        public void SendKeyboardInput(User32KeyboardInputRequest request);

        /// <summary>
        /// Sends text input to the WebDriver server.
        /// </summary>
        /// <param name="text">The text to send.</param>
        public void SendKeys(string text);

        /// <summary>
        /// Sends each character of the specified text as a key input with a delay between each keystroke.
        /// </summary>
        /// <param name="text">The text to be sent as key inputs.</param>
        /// <param name="delay">The delay to wait between sending each key.</param>
        public void SendKeys(string text, TimeSpan delay);

        /// <summary>
        /// Sends text input to the WebDriver server multiple times.
        /// </summary>
        /// <param name="repeat">The number of times to repeat the input.</param>
        /// <param name="text">The text to send.</param>
        public void SendKeys(int repeat, string text);
    }
}
