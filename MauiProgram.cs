using FlexiTrack.Services;
using FlexiTrack.ViewModels;
using FlexiTrack.Views;

namespace FlexiTrack;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();

        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        // ---------- SERVICES ----------
        string dbPath = Path.Combine(FileSystem.AppDataDirectory, "flexitrack.db3");
        builder.Services.AddSingleton(new DatabaseService(dbPath));
        builder.Services.AddSingleton<NotificationService>();

        // ---------- VIEWMODELS ----------
        builder.Services.AddSingleton<HomeViewModel>();
        builder.Services.AddSingleton<TracksViewModel>();
        builder.Services.AddSingleton<CreateTrackViewModel>();
        builder.Services.AddSingleton<ScheduleSessionViewModel>();
        builder.Services.AddSingleton<ProgressViewModel>();

        // ---------- PAGES ----------
        builder.Services.AddSingleton<AppShell>();
        builder.Services.AddSingleton<HomePage>();
        builder.Services.AddSingleton<TracksPage>();
        builder.Services.AddSingleton<CreateTrackPage>();
        builder.Services.AddSingleton<ScheduleSessionPage>();
        builder.Services.AddSingleton<ProgressPage>();

        return builder.Build();
    }
}
