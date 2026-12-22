using _177918.Models;
using _177918.ViewModles;
using System.Collections.ObjectModel;
namespace _177918;

public partial class TrainingsPage : ContentPage
{
	private bool _allExpanded;
    private readonly TrainingsPageViewModel _vm = new();

	public TrainingsPage()
	{
		InitializeComponent();
        BindingContext = _vm;
    }
    
    private async void OnTrainingClicked(object? sender, SelectionChangedEventArgs args)
    {

        if (args.CurrentSelection.FirstOrDefault() is not Training selected)
        {
            return;
        }

        await _vm.GoToTraining(selected);

        ((CollectionView)sender!).SelectedItem = null;

    }

}
