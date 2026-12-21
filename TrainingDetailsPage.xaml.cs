using _177918.Models;

namespace _177918;

[QueryProperty(nameof(Training), "Training")]
public partial class TrainingDetailsPage : ContentPage
{
    public TrainingDetailsPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        var training = BindingContext;
        BindingContext = null;
        BindingContext = training;
    }


    public Training Training
    {
        set => BindingContext = value;
    }

    private async void OnBackClicked(object? sender, EventArgs args)
    {
        await Shell.Current.GoToAsync("..");
    }

    private async void OnEditClicked(object? sender, EventArgs args)
    {

        if (BindingContext is not Training training)
        {
            return;
        }

        await Shell.Current.GoToAsync(nameof(EditPage), new Dictionary<string, object?>
        {
            ["Training"] = training
        });
    }
}
