using FlexiTrack.ViewModels;

namespace FlexiTrack.Views;

public partial class HomePage : ContentPage
{
    private readonly HomeViewModel _vm;

    public HomePage()
    {
        InitializeComponent();
        _vm = new HomeViewModel(App.DatabaseService, App.NotificationService);
        BindingContext = _vm;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _vm.LoadSessionsCommand.Execute(null);
    }
}
