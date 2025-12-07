using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FlexiTrack.Models;
using FlexiTrack.Services;

namespace FlexiTrack.ViewModels;

public partial class HomeViewModel : ObservableObject
{
    private readonly DatabaseService _db;
    private readonly NotificationService _notificationService;

    public ObservableCollection<Session> Sessions { get; } = new();

    [ObservableProperty]
    private string greeting = "Welcome";

    public HomeViewModel(DatabaseService db, NotificationService notificationService)
    {
        _db = db;
        _notificationService = notificationService;

        UpdateGreeting();

        LoadSessionsCommand = new AsyncRelayCommand(LoadSessionsAsync);
        MarkCompletedCommand = new AsyncRelayCommand<Session>(MarkCompletedAsync);
        DeleteSessionCommand = new AsyncRelayCommand<Session>(DeleteSessionAsync);
    }

    public IAsyncRelayCommand LoadSessionsCommand { get; }
    public IAsyncRelayCommand<Session> MarkCompletedCommand { get; }
    public IAsyncRelayCommand<Session> DeleteSessionCommand { get; }

    private void UpdateGreeting()
    {
        var hour = DateTime.Now.Hour;
        if (hour < 12) Greeting = "Good morning";
        else if (hour < 18) Greeting = "Good afternoon";
        else Greeting = "Good evening";
    }

    private async Task LoadSessionsAsync()
    {
        Sessions.Clear();

        var allSessions = await _db.GetSessionsAsync();
        var allTracks = await _db.GetTracksAsync();

        // map TrackId -> TrackName
        var trackMap = allTracks.ToDictionary(t => t.Id, t => t.Name);

        // HOME shows only sessions that are NOT completed
        var uncompleted = allSessions
            .Where(s => !s.IsCompleted)
            .OrderBy(s => s.ScheduledDate);

        foreach (var s in uncompleted)
        {
            if (trackMap.TryGetValue(s.TrackId, out var name))
                s.TrackName = name;
            else
                s.TrackName = "Unknown track";

            Sessions.Add(s);
        }

        // ---------- Reminder logic: ONLY for past, uncompleted sessions ----------
        var now = DateTime.Now;

        Session? target = null;
        DateTime targetTime = DateTime.MinValue;

        foreach (var session in uncompleted)
        {
            if (TryGetScheduledDateTime(session, out var scheduled))
            {
                if (scheduled <= now && scheduled > targetTime)
                {
                    target = session;
                    targetTime = scheduled;
                }
            }
        }

        if (target != null)
        {
            var timeText = string.IsNullOrWhiteSpace(target.Time)
                ? "earlier"
                : target.Time;

            await _notificationService.ShowInfoAsync(
                "Session reminder",
                $"Hey achiever, your session for '{target.TrackName}' at {timeText} is still pending. Let’s get it done!");
        }
    }

    // Helper: combine ScheduledDate + Time into one DateTime, if possible
    private bool TryGetScheduledDateTime(Session session, out DateTime scheduled)
    {
        scheduled = session.ScheduledDate.Date;

        if (string.IsNullOrWhiteSpace(session.Time))
            return false;

        if (DateTime.TryParse(session.Time, CultureInfo.CurrentCulture, DateTimeStyles.None, out var dt))
        {
            scheduled = session.ScheduledDate.Date + dt.TimeOfDay;
            return true;
        }

        if (TimeSpan.TryParse(session.Time, out var ts))
        {
            scheduled = session.ScheduledDate.Date + ts;
            return true;
        }

        return false;
    }

    // DONE: mark completed + log completion (for Progress counter)
    private async Task MarkCompletedAsync(Session? session)
    {
        if (session is null) return;

        session.IsCompleted = true;
        await _db.UpdateSessionAsync(session);

        // Log this completion (so Progress always remembers it)
        await _db.AddCompletedLogAsync(DateTime.Today);

        // Reload list so it disappears from Home
        await LoadSessionsAsync();
    }

    // DELETE (for mistakes): remove session completely
    private async Task DeleteSessionAsync(Session? session)
    {
        if (session is null) return;

        await _db.DeleteSessionAsync(session);
        await LoadSessionsAsync();
    }
}
