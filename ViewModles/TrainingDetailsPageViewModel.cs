using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using _177918.Models;

namespace _177918.ViewModles;

public partial class TrainingDetailsPageViewModel : ObservableObject
{
    [ObservableProperty]
    private Training? training;

    [RelayCommand]
    private async Task GoBack() => await Shell.Current.GoToAsync("..");

    [RelayCommand]
    private async Task GoToEditPage(Training? training)
    {
        if (training == null) return;

        await Shell.Current.GoToAsync(nameof(EditPage),
            new ShellNavigationQueryParameters { ["Training"] = training });
    }
}
