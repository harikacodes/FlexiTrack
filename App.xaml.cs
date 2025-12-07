using FlexiTrack.Services;

namespace FlexiTrack;

public partial class App : Application
{
    public static DatabaseService DatabaseService { get; private set; }
    public static NotificationService NotificationService { get; private set; }

    public App()
    {
        InitializeComponent();

        string dbPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "flexitrack.db3");

        DatabaseService = new DatabaseService(dbPath);
        NotificationService = new NotificationService();

        MainPage = new AppShell();
    }
}

