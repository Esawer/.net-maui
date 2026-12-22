using _177918.ViewModles;

namespace _177918;

public partial class InfoPage : ContentPage
{
	public InfoPage()
	{
		InitializeComponent();
        BindingContext = new InfoPageViewModel();
    }

}