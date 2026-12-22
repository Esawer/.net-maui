using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;


namespace _177918.ViewModles;

public partial class  StatsPageViewModel : ObservableObject
{
    [RelayCommand]
    private async Task GoBack() => await Shell.Current.GoToAsync("..");
}
