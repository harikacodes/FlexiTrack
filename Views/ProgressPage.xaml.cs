using FlexiTrack.ViewModels;

namespace FlexiTrack.Views;

public partial class ProgressPage : ContentPage
{
    private readonly ProgressViewModel _vm;

    public ProgressPage()
    {
        InitializeComponent();
        _vm = new ProgressViewModel(App.DatabaseService);
        BindingContext = _vm;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _vm.LoadProgressCommand.Execute(null);
    }
}
