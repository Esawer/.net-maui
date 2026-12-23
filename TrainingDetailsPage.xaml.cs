using _177918.Models;
using _177918.ViewModles;

namespace _177918;

[QueryProperty(nameof(Training), "Training")]
public partial class TrainingDetailsPage : ContentPage
{
    private readonly TrainingDetailsPageViewModel _vm = new();

    public TrainingDetailsPage()
    {
        InitializeComponent();
        BindingContext = _vm;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        if(_vm.Training is Training training)
        {
            _vm.Training = null;
            _vm.Training = training;
        }
    }


    public Training Training
    {
        set => _vm.Training = value;
    }
}
