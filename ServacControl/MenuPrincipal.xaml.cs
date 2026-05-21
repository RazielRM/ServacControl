using Microsoft.Maui.Controls;
using System;

namespace ServacControl
{

	public partial class MenuPrincipal : ContentPage
	{
		public MenuPrincipal()
		{
			InitializeComponent();
		}

        private async void OnImageTapped(object sender, TappedEventArgs e)
        {
            string navigationTarget = e.Parameter as string;

            // Navegación directa
            switch (navigationTarget)
            {
                case "VitrinaIsla":
                    await Navigation.PushAsync(new MenuConfig());
                    break;
                case "Vitrinas":
                    await Navigation.PushAsync(new MenuConfig());
                    break;
                case "CajaFuerte":
                    await Navigation.PushAsync(new MenuConfigBoveda());
                    break;
                default:
                    // Opcional: Manejar un error inesperado.
                    // Console.WriteLine($"Error de navegación: {navigationTarget}"); 
                    break;
            }
        }
    }
}