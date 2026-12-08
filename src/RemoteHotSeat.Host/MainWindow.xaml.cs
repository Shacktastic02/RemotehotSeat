using System.Windows;
using RemoteHotSeat.Core.Session;

namespace RemoteHotSeat.Host;

/// <summary>
/// Main host UI. Keep this class focused on presentation and user actions.
/// Put session orchestration in a separate service as the application grows.
/// </summary>
public partial class MainWindow : Window
{
    private SessionInfo? _session;

    public MainWindow()
    {
        InitializeComponent();
    }

    /// <summary>
    /// Temporary button handler proving that the shared session model is usable.
    /// Later this will call a HostSessionService that starts networking,
    /// initializes the virtual controller, and begins capture.
    /// </summary>
    private void CreateSession_Click(object sender, RoutedEventArgs e)
    {
        _session = new SessionInfo(
            Guid.NewGuid(),
            SessionStatus.Created,
            DateTimeOffset.UtcNow,
            GameName: null);

        SessionStatusText.Text = $"Placeholder session created: {_session.SessionId}";
    }
}
