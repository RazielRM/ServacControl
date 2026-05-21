namespace ServacControl;

public partial class MenuConfig : ContentPage
{
	public MenuConfig()
	{
		InitializeComponent();
	}

    private async void BtnIP_Clicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ConfigIP());
    }
    private async void BtnEquipo_Clicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new VitrinaConfig());
    }

    private async void BtnWiFi_Clicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ConfigWiFi());
    }
}