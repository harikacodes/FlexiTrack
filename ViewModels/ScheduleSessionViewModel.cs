using System.Collections.Generic;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FlexiTrack.Models;
using FlexiTrack.Services;

namespace FlexiTrack.ViewModels;

public partial class ScheduleSessionViewModel : ObservableObject
{
    private readonly DatabaseService _db;
    private readonly NotificationService _notificationService;

    [ObservableProperty] private DateTime selectedDate = DateTime.Today;
    [ObservableProperty] private string selectedTime = string.Empty;
    [ObservableProperty] private string repetition = "Once";
    [ObservableProperty] private Track? selectedTrack;

    public List<Track> AvailableTracks { get; private set; } = new();

    public ScheduleSessionViewModel(DatabaseService db, NotificationService notificationService)
    {
        _db = db;
        _notificationService = notificationService;

        LoadTracksCommand = new AsyncRelayCommand(LoadTracksAsync);
        SaveSessionCommand = new AsyncRelayCommand(SaveSessionAsync);
    }

    public IAsyncRelayCommand LoadTracksCommand { get; }
    public IAsyncRelayCommand SaveSessionCommand { get; }

    private async Task LoadTracksAsync()
    {
        AvailableTracks = await _db.GetTracksAsync();
        OnPropertyChanged(nameof(AvailableTracks));
    }

    private async Task SaveSessionAsync()
    {
        if (SelectedTrack is null)
            return;

        var session = new Session
        {
            TrackId = SelectedTrack.Id,
            ScheduledDate = SelectedDate,
            Time = string.IsNullOrWhiteSpace(SelectedTime) ? "6:00 PM" : SelectedTime,
            Repetition = string.IsNullOrWhiteSpace(Repetition) ? "Once" : Repetition
        };

        await _db.SaveSessionAsync(session);

        await _notificationService.NotifySessionScheduledAsync(
            session.ScheduledDate,
            session.Time,
            SelectedTrack.Name);

        // Stay on Schedule tab
        await Shell.Current.GoToAsync("//ScheduleSessionPage");
    }
}
