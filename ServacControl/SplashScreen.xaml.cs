using Microsoft.Maui.Controls;
using System;
using System.Diagnostics;
using System.Threading.Tasks;

namespace ServacControl
{
    public partial class SplashScreen : ContentPage
    {
        // Variables de control de tiempo
        private const uint FadeDuration = 800;
        private const int DisplayTime = 2000; // 2 segundos visible
        private bool _hasNavigated = false;

        public SplashScreen()
        {
            InitializeComponent();
            logoImage.Opacity = 0;
            logoImage.Scale = 0.9;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            if (_hasNavigated) return;
            _hasNavigated = true;

            // 1. Ejecuta la secuencia de animación
            await AnimateServacLogo();

            // 2. Navega al menú principal
            NavigateToMainMenu();
        }

        private async Task AnimateServacLogo()
        {
            // Asignar el logo (asegúrate de que el nombre del archivo sea correcto)
            logoImage.Source = "servac.png";

            // Animación de Entrada (Fade in + Zoom suave)
            await Task.WhenAll(
                logoImage.FadeTo(1, FadeDuration, Easing.CubicOut),
                logoImage.ScaleTo(1, FadeDuration, Easing.CubicOut)
            );

            // Tiempo que permanece el logo en pantalla
            await Task.Delay(DisplayTime);

            // Animación de Salida (Fade out + Desvanecimiento)
            await Task.WhenAll(
                logoImage.FadeTo(0, FadeDuration, Easing.CubicIn),
                logoImage.ScaleTo(1.1, FadeDuration, Easing.CubicIn)
            );

            await Task.Delay(200); // Pequeña pausa antes de cambiar de pantalla
        }

        private async void NavigateToMainMenu()
        {
            try
            {
                if (Shell.Current != null)
                {
                    // Navegación usando Shell
                    await Shell.Current.GoToAsync($"//{nameof(MenuPrincipal)}", true);
                }
                else
                {
                    // Navegación tradicional
                    Application.Current.MainPage = new NavigationPage(new MenuPrincipal());
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error al navegar: {ex.Message}");
            }
        }
    }
}