using System.Collections.ObjectModel;
using _177918.Models;
namespace _177918;

public partial class TrainingsPage : ContentPage
{
	private bool _allExpanded;

	public TrainingsPage()
	{
		InitializeComponent();
        BindingContext = this;
    }
    
    public ObservableCollection<Training> All => TrainingStore.All;

    private async void OnProfileClicked(object? sender, EventArgs args)
    {
        await Shell.Current.GoToAsync("..");
    }

    private async void OnTrainingClicked(object? sender, SelectionChangedEventArgs args)
    {

        if (args.CurrentSelection.FirstOrDefault() is not Training selected)
        {
            return;
        }

        await Shell.Current.GoToAsync(nameof(TrainingDetailsPage),
            new ShellNavigationQueryParameters { ["Training"] = selected });

        ((CollectionView)sender!).SelectedItem = null;

    }

}
