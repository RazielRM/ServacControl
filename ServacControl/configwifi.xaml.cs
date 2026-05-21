using HTTPupt;
using Newtonsoft.Json;
using System.Diagnostics;

namespace ServacControl;

public class ConfigWiFiModel
{
    public string SSID { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public bool Activo { get; set; }
    public bool PasswordConfigurado { get; set; }
}

public partial class ConfigWiFi : ContentPage
{
    // IP del ESP32 en modo configuración/AP
    PeticionHTTP peticion = new PeticionHTTP("http://192.168.1.241");

    public ConfigWiFi()
    {
        InitializeComponent();
        _ = CargarConfiguracionWiFiExistente();
    }

    private async Task CargarConfiguracionWiFiExistente()
    {
        try
        {
            peticion.PedirComunicacion("consultarconfigwifi", MetodoHTTP.GET, TipoContenido.JSON);
            string respuestaJson = await peticion.ObtenerJson();

            if (!string.IsNullOrWhiteSpace(respuestaJson))
            {
                var datos = JsonConvert.DeserializeObject<ConfigWiFiModel>(respuestaJson);

                if (datos != null)
                {
                    entrySSID.Text = datos.SSID;
                    switchWiFiActivo.IsToggled = datos.Activo;

                    if (datos.PasswordConfigurado)
                    {
                        entryPassword.Placeholder = "Contraseña ya configurada";
                        labelPasswordInfo.Text = "Ya existe una contraseña guardada. Escribe una nueva solo si deseas cambiarla.";
                    }
                    else
                    {
                        entryPassword.Placeholder = "Contraseña de la red WiFi";
                        labelPasswordInfo.Text = "Aún no hay contraseña WiFi configurada.";
                    }

                    await DisplayAlert("✅ Configuración cargada", "Datos WiFi recuperados correctamente.", "OK");
                    return;
                }
            }

            await DisplayAlert("⚠️ Sin configuración", "No hay datos WiFi guardados en la tarjeta.", "OK");
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Error al cargar WiFi: {ex.Message}");
            await DisplayAlert("❌ Error de conexión", "No se pudo conectar con el ESP32.", "OK");
        }
    }

    private async void BtnGuardar_Clicked(object sender, EventArgs e)
    {
        if (!ValidarCampos())
            return;

        ConfigWiFiModel configWiFi = new ConfigWiFiModel()
        {
            SSID = entrySSID.Text.Trim(),
            Password = entryPassword.Text?.Trim() ?? string.Empty,
            Activo = switchWiFiActivo.IsToggled
        };

        string jsonEnvio = JsonConvert.SerializeObject(configWiFi);

        try
        {
            peticion.PedirComunicacion("guardarconfigwifi", MetodoHTTP.POST, TipoContenido.TextoPlano);

            await peticion.enviarDatosAsync(jsonEnvio);

            string respuesta = await peticion.ObtenerJson();

            if (respuesta != null && respuesta.ToLower().Contains("true"))
            {
                await DisplayAlert("✅ Éxito", "Configuración WiFi guardada. El dispositivo se reiniciará.", "OK");
            }
            else
            {
                await DisplayAlert("✅ Guardado", "La configuración WiFi fue enviada al dispositivo.", "OK");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("❌ Error", $"Fallo de comunicación: {ex.Message}", "OK");
        }
    }

    private bool ValidarCampos()
    {
        if (string.IsNullOrWhiteSpace(entrySSID.Text))
        {
            DisplayAlert("⚠️ Campo requerido", "Ingresa el nombre de la red WiFi.", "OK");
            return false;
        }

        if (switchWiFiActivo.IsToggled && string.IsNullOrWhiteSpace(entryPassword.Text))
        {
            DisplayAlert("⚠️ Campo requerido", "Ingresa la contraseña de la red WiFi.", "OK");
            return false;
        }

        if (!string.IsNullOrWhiteSpace(entryPassword.Text) && entryPassword.Text.Length < 8)
        {
            DisplayAlert("⚠️ Contraseña inválida", "La contraseña WiFi normalmente debe tener mínimo 8 caracteres.", "OK");
            return false;
        }

        return true;
    }

    private void BtnMostrarPassword_Clicked(object sender, EventArgs e)
    {
        entryPassword.IsPassword = !entryPassword.IsPassword;

        btnMostrarPassword.Text = entryPassword.IsPassword
            ? "Mostrar"
            : "Ocultar";
    }
}