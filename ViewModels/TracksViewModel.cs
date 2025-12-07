using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FlexiTrack.Models;
using FlexiTrack.Services;

namespace FlexiTrack.ViewModels;

public partial class TracksViewModel : ObservableObject
{
    private readonly DatabaseService _db;

    public ObservableCollection<Track> Tracks { get; } = new();

    public TracksViewModel(DatabaseService db)
    {
        _db = db;

        LoadTracksCommand = new AsyncRelayCommand(LoadTracksAsync);
        CreateTrackCommand = new AsyncRelayCommand(NavigateToCreateAsync);
        DeleteTrackCommand = new AsyncRelayCommand<Track>(DeleteTrackAsync);
    }

    public IAsyncRelayCommand LoadTracksCommand { get; }
    public IAsyncRelayCommand CreateTrackCommand { get; }
    public IAsyncRelayCommand<Track> DeleteTrackCommand { get; }

    private async Task LoadTracksAsync()
    {
        Tracks.Clear();

        var list = await _db.GetTracksAsync();
        foreach (var t in list)
            Tracks.Add(t);
    }

    private async Task NavigateToCreateAsync()
    {
        await Shell.Current.GoToAsync(nameof(FlexiTrack.Views.CreateTrackPage));
    }

    private async Task DeleteTrackAsync(Track? track)
    {
        if (track is null) return;

        // Delete the track itself
        await _db.DeleteTrackAsync(track);

        // Optional: you could also delete its sessions here in future work

        await LoadTracksAsync();
    }
}
