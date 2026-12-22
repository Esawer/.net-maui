using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using _177918.Models;

namespace _177918.ViewModles;

public partial class TrainingsPageViewModel : ObservableObject
{
    public ObservableCollection<Training> All => TrainingStore.All;

    [RelayCommand]
    private async Task GoBack () => await Shell.Current.GoToAsync("..");

    public async Task GoToTraining(Training training)
    {
        await Shell.Current.GoToAsync(nameof(TrainingDetailsPage),
            new ShellNavigationQueryParameters { ["Training"] = training });
    }

}
