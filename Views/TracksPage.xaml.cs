using FlexiTrack.ViewModels;

namespace FlexiTrack.Views;

public partial class TracksPage : ContentPage
{
    private readonly TracksViewModel _vm;

    public TracksPage()
    {
        InitializeComponent();
        _vm = new TracksViewModel(App.DatabaseService);
        BindingContext = _vm;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _vm.LoadTracksCommand.Execute(null);
    }
}
