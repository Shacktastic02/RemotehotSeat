using System.Windows;

namespace RemoteHotSeat.Client;

/// <summary>
/// Main remote-player window. Later this will host the video renderer,
/// controller capture, connection controls, and ownership indicator.
/// </summary>
public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    /// <summary>
    /// Placeholder for joining a host session.
    /// Later: validate the pairing code, authenticate, negotiate WebRTC,
    /// and subscribe to session/ownership updates.
    /// </summary>
    private void Connect_Click(object sender, RoutedEventArgs e)
    {
        ConnectionStatusText.Text =
            "Connection is not implemented yet. This is a UI placeholder.";
    }
}
