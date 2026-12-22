using _177918.ViewModles;

namespace _177918;

public partial class StatsPage : ContentPage
{
	public StatsPage()
	{
		InitializeComponent();
        BindingContext = new StatsPageViewModel();
    }

}
