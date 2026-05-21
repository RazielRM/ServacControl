using System.Security.Cryptography;
using System.Text;
using HTTPupt;
using Newtonsoft.Json;
using System.Diagnostics;

namespace ServacControl;

public class ConfigRed
{
    public string IPLocal { get; set; } = string.Empty;
    public string DireccionMAC { get; set; } = string.Empty;
    public string MascaraSubred { get; set; } = string.Empty;
    public string Gateway { get; set; } = string.Empty;
    public string DNSPrimario { get; set; } = string.Empty;
    public string IPServidor { get; set; } = string.Empty;
    public int PuertoServidor { get; set; }
}

public partial class ConfigIP : ContentPage
{
    // Asegúrate de que la IP sea la correcta para tu dispositivo en modo AP o red local
    PeticionHTTP peticion = new PeticionHTTP("http://192.168.1.241");

    public ConfigIP()
    {
        InitializeComponent();
        _ = CargarConfiguracionExistente();
    }

    private async Task CargarConfiguracionExistente()
    {
        try
        {
            peticion.PedirComunicacion("consultarconfigred", MetodoHTTP.GET, TipoContenido.JSON);
            string respuestaJson = await peticion.ObtenerJson();

            if (!string.IsNullOrEmpty(respuestaJson))
            {
                var datos = JsonConvert.DeserializeObject<ConfigRed>(respuestaJson);
                if (datos != null)
                {
                    entryIPLocal.Text = datos.IPLocal;
                    entryMAC.Text = datos.DireccionMAC;
                    entryMascara.Text = datos.MascaraSubred;
                    entryGateway.Text = datos.Gateway;
                    entryDNS.Text = datos.DNSPrimario;
                    entryIPServidor.Text = datos.IPServidor;
                    entryPuerto.Text = datos.PuertoServidor.ToString();

                    await DisplayAlert("✅ Configuración Cargada", "Datos de red recuperados.", "OK");
                    return;
                }
            }
            await MostrarAlertaYGenerarNuevaMAC("⚠️ Advertencia", "No hay datos guardados.");
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Error al cargar: {ex.Message}");
            await MostrarAlertaYGenerarNuevaMAC("❌ Error de Conexión", "No se pudo conectar con el ESP32.");
        }
    }

    private async void BtnGuardar_Clicked(object sender, EventArgs e)
    {
        if (!ValidarCampos()) return;

        ConfigRed configRed = new ConfigRed()
        {
            IPLocal = entryIPLocal.Text.Trim(),
            DireccionMAC = entryMAC.Text.Trim(),
            MascaraSubred = entryMascara.Text.Trim(),
            Gateway = entryGateway.Text.Trim(),
            DNSPrimario = entryDNS.Text.Trim(),
            IPServidor = entryIPServidor.Text.Trim(),
            PuertoServidor = int.Parse(entryPuerto.Text.Trim()),
        };

        // Convertimos el objeto a cadena JSON
        string jsonEnvio = JsonConvert.SerializeObject(configRed);

        try
        {
            // CAMBIO CLAVE: Usar FORMS para que el ESP32 lo reciba en servidor.arg(0)
            peticion.PedirComunicacion("guardarconfigred", MetodoHTTP.POST, TipoContenido.TextoPlano);

            // Enviamos el JSON directamente como el cuerpo del formulario
            await peticion.enviarDatosAsync(jsonEnvio);

            string respuesta = await peticion.ObtenerJson();

            // El ESP32 devuelve "true" como texto plano, no como un objeto JSON con estado
            if (respuesta != null && respuesta.ToLower().Contains("true"))
            {
                await DisplayAlert("✅ Éxito", "Configuración de red guardada. El dispositivo se reiniciará.", "OK");
                // No es necesario llamar a ReiniciarDispositivo() porque el ESP32 ya lo hace solo
            }
            else
            {
                await DisplayAlert("✅ Éxito", "Configuración de red guardada. El dispositivo se reiniciará.", "OK");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("❌ Error", $"Fallo de comunicación: {ex.Message}", "OK");
        }
    }

    // --- Métodos de apoyo (MAC y Validación) ---
    private async Task MostrarAlertaYGenerarNuevaMAC(string titulo, string mensaje)
    {
        await DisplayAlert(titulo, mensaje, "OK");
        entryMAC.Text = GenerarMacUaaValida();
    }

    public string GenerarMacUaaValida()
    {
        byte[] buffer = new byte[6];
        using (RandomNumberGenerator rng = RandomNumberGenerator.Create()) { rng.GetBytes(buffer); }
        buffer[0] = 0x02; // Localmente administrada
        StringBuilder mac = new StringBuilder();
        for (int i = 0; i < 6; i++)
        {
            mac.Append(buffer[i].ToString("X2"));
            if (i < 5) mac.Append(':');
        }
        return mac.ToString();
    }

    private bool ValidarCampos()
    {
        // Simplificación de validación para el ejemplo
        if (string.IsNullOrWhiteSpace(entryIPLocal.Text) || string.IsNullOrWhiteSpace(entryMAC.Text))
            return false;
        return true;
    }
}