using FlexiTrack.ViewModels;

namespace FlexiTrack.Views;

public partial class ScheduleSessionPage : ContentPage
{
    private readonly ScheduleSessionViewModel _vm;

    public ScheduleSessionPage()
    {
        InitializeComponent();

        _vm = new ScheduleSessionViewModel(
            App.DatabaseService,
            App.NotificationService
        );

        BindingContext = _vm;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _vm.LoadTracksCommand.Execute(null);
    }
}
