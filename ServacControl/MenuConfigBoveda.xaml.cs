namespace ServacControl;

public partial class MenuConfigBoveda : ContentPage
{
	public MenuConfigBoveda()
	{
		InitializeComponent();
	}
    private async void BtnIP_Clicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ConfigIP());
    }
    private async void BtnEquipo_Clicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new BovedaConfig());
    }
    private async void BtnWiFi_Clicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ConfigWiFi());
    }
}