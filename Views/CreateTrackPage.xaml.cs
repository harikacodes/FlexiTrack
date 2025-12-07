using FlexiTrack.ViewModels;

namespace FlexiTrack.Views;

public partial class CreateTrackPage : ContentPage
{
    public CreateTrackPage(CreateTrackViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}
