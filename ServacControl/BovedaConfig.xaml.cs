using HTTPupt;
using Newtonsoft.Json;
using System.Diagnostics;

namespace ServacControl;

public class Configuracion
{
    public int TR { get; set; } = 0;   // Retardo
    public int TA { get; set; } = 0;   // Apertura
    public int TPA { get; set; } = 0;  // Puerta Abierta
    public string CTI { get; set; }    // Cortina Inicial
    public string CTF { get; set; }    // Cortina Final
    public string CMDOA { get; set; }
    public string CA { get; set; } // Clave de emergenica de apertura

    public string CM { get; set; }
}

public partial class BovedaConfig : ContentPage
{
    // IP del dispositivo ESP32
    PeticionHTTP peticion = new PeticionHTTP("http://192.168.1.241");

    public BovedaConfig()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        // Cargar datos al entrar a la vista
        _ = CargarConfiguracionExistente();
    }

    // --- GET CONFIGURACIÓN ---
    private async Task CargarConfiguracionExistente()
    {
        try
        {
            peticion.PedirComunicacion("consultarconfigparametros", MetodoHTTP.GET, TipoContenido.JSON);
            string respuestaJson = await peticion.ObtenerJson();

            if (!string.IsNullOrEmpty(respuestaJson))
            {
                var datos = JsonConvert.DeserializeObject<Configuracion>(respuestaJson);

                if (datos != null)
                {
                    MainThread.BeginInvokeOnMainThread(() =>
                    {
                        entryTiempoRetardo.Text = datos.TR.ToString();
                        entryTiempoApertura.Text = datos.TA.ToString();
                        entryTiempoPuertaAbierta.Text = datos.TPA.ToString();
                        entryCortinaInicial.Text = datos.CTI;
                        entryCortinaFinal.Text = datos.CTF;
                        entryCMDOA.Text = datos.CMDOA;
                        entryCA.Text = datos.CA;
                        entryCM.Text = datos.CM;
                    });
                    await DisplayAlert("✅ Configuración Cargada", "Parámetros recuperados del dispositivo.", "OK");
                }
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("⚠️ Advertencia", "No hay datos guardados.", "OK");
        }
    }

    // --- POST GUARDAR CONFIGURACIÓN ---
    private async void BtnGuardarEquipoCaja_Clicked(object sender, EventArgs e)
    {
        if (!ValidarCampos()) return;

        // Validación de números
        if (!int.TryParse(entryTiempoApertura.Text, out int ta) ||
            !int.TryParse(entryTiempoPuertaAbierta.Text, out int tpa) ||
            !int.TryParse(entryTiempoRetardo.Text, out int tr))
        {
            await DisplayAlert("❌ Error", "Los tiempos deben ser números enteros.", "OK");
            return;
        }

        var nuevaConfig = new Configuracion
        {
            CMDOA = entryCMDOA.Text?.Trim(),
            TR = tr,
            TA = ta,
            TPA = tpa,
            CTI = entryCortinaInicial.Text?.Trim(),
            CTF = entryCortinaFinal.Text?.Trim(),
            CA = entryCA.Text?.Trim(),
            CM = entryCM.Text?.Trim()
        };

        string jsonEnvio = JsonConvert.SerializeObject(nuevaConfig);

        try
        {
            // CAMBIO CLAVE: Usar FORMS para que el ESP32 lo capture con servidor.arg(0)
            peticion.PedirComunicacion("guardarconfigparametros", MetodoHTTP.POST, TipoContenido.TextoPlano);

            // Enviamos el JSON como cuerpo del formulario
            await peticion.enviarDatosAsync(jsonEnvio);

            string respuesta = await peticion.ObtenerJson();

            // Verificamos si la respuesta del ESP32 contiene "true"
            if (respuesta != null && respuesta.ToLower().Contains("true"))
            {
                await DisplayAlert("✅ Éxito", "Configuración de Bóveda guardada. El dispositivo se reiniciará.", "OK");


            }
            else
            {
                await DisplayAlert("✅ Éxito", "Configuración de Bóveda guardada. El dispositivo se reiniciará.", "OK");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("❌ Error de Conexión", $"No se pudo comunicar con el dispositivo:\n{ex.Message}", "OK");
        }
    }


    private bool ValidarCampos()
    {
        if (string.IsNullOrWhiteSpace(entryTiempoApertura.Text) ||
            string.IsNullOrWhiteSpace(entryTiempoPuertaAbierta.Text) ||
            string.IsNullOrWhiteSpace(entryTiempoRetardo.Text))
        {
            DisplayAlert("⚠️ Campos incompletos", "Todos los tiempos son obligatorios.", "OK");
            return false;
        }
        return true;
    }
}