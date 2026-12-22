using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace _177918.ViewModles;

public partial class MainPageViewModel : ObservableObject
{
    [RelayCommand]
    private async Task GoToInfo() => await Shell.Current.GoToAsync(nameof(InfoPage));

    [RelayCommand]
    private async Task GoToTraining() => await Shell.Current.GoToAsync(nameof(TrainingPage));

}