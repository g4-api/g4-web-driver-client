using G4.WebDriver.Extensions;

using System;

namespace G4.WebDriver.Remote.Swing;

/// <summary>
/// Represents the service that starts and owns a local Java Swing WebDriver server process.
/// </summary>
/// <remarks>
/// The program is Swing.DriverServer.exe on Windows and Swing.DriverServer on Linux and macOS.
/// The convenience constructors pick the first free port from 5557, the server's own default, so the Swing server can
/// run beside the UIA and SAP servers.
/// </remarks>
/// <param name="binariesPath">The directory that contains the server executable.</param>
/// <param name="executableName">The file name of the server executable.</param>
/// <param name="arguments">The extra command-line arguments passed to the server.</param>
/// <param name="port">The port the server listens on.</param>
/// <param name="downloadUrl">The location the base service downloads a missing executable from.</param>
public class SwingWebDriverService(
    string binariesPath,
    string executableName,
    string arguments,
    int port,
    string downloadUrl
) : WebDriverService(binariesPath, executableName, arguments, port, downloadUrl)
{
    #region *** Constants    ***
    // Defines the first port probed for a free listener, matching the server's own default port.
    private const int DefaultPort = 5557;
    #endregion

    #region *** Fields       ***
    // Names the program that the convenience constructors start. Only Windows programs have an extension.
    private static readonly string s_executableName = OperatingSystem.IsWindows()
        ? "Swing.DriverServer.exe"
        : "Swing.DriverServer";
    #endregion

    #region *** Constructors ***
    /// <summary>
    /// Initializes a new instance of the <see cref="SwingWebDriverService"/> class that starts the Swing driver server
    /// from the current directory on the first free port from 5557.
    /// </summary>
    public SwingWebDriverService()
        : this(binariesPath: ".", s_executableName)
    { }

    /// <summary>
    /// Initializes a new instance of the <see cref="SwingWebDriverService"/> class that starts the Swing driver server
    /// from the specified directory on the first free port from 5557.
    /// </summary>
    /// <param name="binariesPath">The directory that contains the Swing driver server.</param>
    public SwingWebDriverService(string binariesPath)
        : this(binariesPath, s_executableName)
    { }

    /// <summary>
    /// Initializes a new instance of the <see cref="SwingWebDriverService"/> class that starts the specified
    /// executable without extra arguments on the first free port from 5557.
    /// </summary>
    /// <param name="binariesPath">The directory that contains the server executable.</param>
    /// <param name="executableName">The file name of the server executable.</param>
    public SwingWebDriverService(string binariesPath, string executableName)
        : this(binariesPath, executableName, arguments: string.Empty)
    { }

    /// <summary>
    /// Initializes a new instance of the <see cref="SwingWebDriverService"/> class that starts the specified
    /// executable with extra arguments on the first free port from 5557.
    /// </summary>
    /// <param name="binariesPath">The directory that contains the server executable.</param>
    /// <param name="executableName">The file name of the server executable.</param>
    /// <param name="arguments">The extra command-line arguments passed to the server.</param>
    public SwingWebDriverService(string binariesPath, string executableName, string arguments)
        : this(
            binariesPath,
            executableName,
            arguments,
            port: GetFreePort()
        )
    { }

    /// <summary>
    /// Initializes a new instance of the <see cref="SwingWebDriverService"/> class that starts the specified
    /// executable on the specified port without a download location.
    /// </summary>
    /// <param name="binariesPath">The directory that contains the server executable.</param>
    /// <param name="executableName">The file name of the server executable.</param>
    /// <param name="arguments">The extra command-line arguments passed to the server.</param>
    /// <param name="port">The port the server listens on.</param>
    public SwingWebDriverService(
        string binariesPath,
        string executableName,
        string arguments,
        int port
    )
        : this(
            binariesPath,
            executableName,
            arguments,
            port,
            downloadUrl: string.Empty
        )
    { }
    #endregion

    #region *** Properties   ***
    /// <inheritdoc />
    public override string PortParameterFormat => "--port {0}";
    #endregion

    #region *** Methods      ***
    // Finds the first free local port from the server's default port, so a second server on the same machine
    // moves to the next free port instead of failing to bind. The probe opens no lasting listener.
    private static int GetFreePort()
    {
        return WebDriverUtilities.GetFreePort(defaultPort: DefaultPort);
    }
    #endregion
}
