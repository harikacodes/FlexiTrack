using FlexiTrack.Views;

namespace FlexiTrack;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        // Additional routes for navigation (if needed)
        Routing.RegisterRoute(nameof(CreateTrackPage), typeof(CreateTrackPage));
    }
}
