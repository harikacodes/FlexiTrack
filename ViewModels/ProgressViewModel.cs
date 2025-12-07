using System.Collections.ObjectModel;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FlexiTrack.Models;
using FlexiTrack.Services;

namespace FlexiTrack.ViewModels;

public partial class ProgressViewModel : ObservableObject
{
    private readonly DatabaseService _db;

    public ObservableCollection<Session> Sessions { get; } = new();

    [ObservableProperty]
    private int completedThisWeek;

    public ProgressViewModel(DatabaseService db)
    {
        _db = db;
        LoadProgressCommand = new AsyncRelayCommand(LoadProgressAsync);
    }

    public IAsyncRelayCommand LoadProgressCommand { get; }

    private async Task LoadProgressAsync()
    {
        Sessions.Clear();

        var allSessions = await _db.GetSessionsAsync();
        var allTracks = await _db.GetTracksAsync();
        var allLogs = await _db.GetCompletedLogsAsync();

        // Map TrackId -> TrackName
        var trackMap = allTracks.ToDictionary(t => t.Id, t => t.Name);

        // LIST: only sessions whose track still exists (clean UI)
        var validSessions = allSessions
            .Where(s => trackMap.ContainsKey(s.TrackId))
            .ToList();

        foreach (var s in validSessions)
        {
            s.TrackName = trackMap[s.TrackId];
            Sessions.Add(s);
        }

        // COUNTER: based on completion logs in LAST 7 DAYS
        var today = DateTime.Today;
        var sevenDaysAgo = today.AddDays(-6); // today + previous 6 days

        CompletedThisWeek = allLogs.Count(l =>
            l.CompletedDate.Date >= sevenDaysAgo &&
            l.CompletedDate.Date <= today);
    }
}
