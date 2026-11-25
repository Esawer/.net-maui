using _177918.Models;

namespace _177918;

[QueryProperty(nameof(Training), "Training")]
public partial class TrainingDetailsPage : ContentPage
{
    public TrainingDetailsPage()
    {
        InitializeComponent();
    }


    public Training Training
    {
        set => BindingContext = value;
    }

    private async void OnBackClicked(object? sender, EventArgs args)
    {
        await Shell.Current.GoToAsync("..");
    }
}
