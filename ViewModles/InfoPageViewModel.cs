using System;
using System.Collections.Generic;
using System.Text;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace _177918.ViewModles;

public partial class InfoPageViewModel : ObservableObject
{
    [RelayCommand]
    private async Task GoBack() => await Shell.Current.GoToAsync("..");

    [RelayCommand]
    private async Task GoToStats() => await Shell.Current.GoToAsync(nameof(StatsPage));

    [RelayCommand]
    private async Task GoToTrainings() => await Shell.Current.GoToAsync(nameof(TrainingsPage));
}
