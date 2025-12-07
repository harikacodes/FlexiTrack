using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FlexiTrack.Models;
using FlexiTrack.Services;

namespace FlexiTrack.ViewModels;

public partial class CreateTrackViewModel : ObservableObject
{
    private readonly DatabaseService _db;

    public ObservableCollection<string> TrackTypes { get; } =
        new ObservableCollection<string>
        {
            "Study",
            "Work",
            "Skill Development",
            "Health",
            "Personal",
            "Other"
        };

    public ObservableCollection<string> ColorOptions { get; } =
        new ObservableCollection<string>
        {
            "Red",
            "Blue",
            "Green",
            "Purple",
            "Orange",
            "Pink",
            "Teal",
            "Purple",
            "Black",
            "Silver",
            "Gold",
            "Sky Blue",
            "Yellow"
        };

    [ObservableProperty]
    private string name = string.Empty;

    [ObservableProperty]
    private string selectedTrackType;

    [ObservableProperty]
    private string selectedColor;

    public IAsyncRelayCommand SaveTrackCommand { get; }

    // IMPORTANT: keep this signature so DI works: CreateTrackViewModel(DatabaseService db)
    public CreateTrackViewModel(DatabaseService db)
    {
        _db = db;

        // default values for dropdowns
        selectedTrackType = TrackTypes.First();
        selectedColor = ColorOptions.First();

        SaveTrackCommand = new AsyncRelayCommand(SaveTrackAsync);
    }

    private async Task SaveTrackAsync()
    {
        if (string.IsNullOrWhiteSpace(Name))
            return;

        var track = new Track
        {
            Name = Name,
            Category = SelectedTrackType,
            ColorHex = SelectedColor
        };

        await _db.SaveTrackAsync(track);

        // clear name for next entry
        Name = string.Empty;

        // go back to tracks page
        await Shell.Current.GoToAsync("..");
    }
}
