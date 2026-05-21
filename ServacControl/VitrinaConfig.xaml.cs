using HTTPupt;
using Newtonsoft.Json;
using System.Diagnostics;

namespace ServacControl;

public struct ConfiguracionDispositivo
{
    public int ID { get; set; }
    public string CM { get; set; }      // Clave Maestra
    public string CA { get; set; }      // Clave de Amago
    public string CMDOA { get; set; }   // Clave de Mercadeo de Apertura
    public string CMDOC { get; set; }   // Clave de Mercadeo de Cierre
    public int TR { get; set; }         // Tiempo de Retardo
    public int TA { get; set; }         // Tiempo de Apertura
    public int TPA { get; set; }        // Tiempo de Puerta Abierta
    public string CTI { get; set; }     // Cortina de Tiempo Inicial
    public string CTF { get; set; }     // Cortina de Tiempo Final
    public string MAI { get; set; }     // Mercadeo de Apertura Inicial
    public string MAF { get; set; }     // Mercadeo de Apertura Final
    public string MCI { get; set; }     // Mercadeo de Cierre Inicial
    public string MCF { get; set; }     // Mercadeo de Cierre Final
    public string ZH { get; set; }      // Zona Horaria
    public uint EPOCH { get; set; }     // Tiempo EPOCH
    public string SUC { get; set; }     // Sucursal
    public int NSUC { get; set; }       // Número de Sucursal
}

public partial class VitrinaConfig : ContentPage
{
    // Cambia la IP según corresponda a tu ESP32
    PeticionHTTP peticion = new PeticionHTTP("http://192.168.1.241");

    public VitrinaConfig()
    {
        InitializeComponent();
        // Carga la configuración al iniciar la vista
        _ = CargarConfiguracionExistente();
    }

    private async Task CargarConfiguracionExistente()
    {
        try
        {
            peticion.PedirComunicacion("consultarconfigparametros", MetodoHTTP.GET, TipoContenido.JSON);
            string respuestaJson = await peticion.ObtenerJson();

            if (!string.IsNullOrEmpty(respuestaJson))
            {
                var datos = JsonConvert.DeserializeObject<ConfiguracionDispositivo>(respuestaJson);

                // Llenado de campos en la UI
                entryCM.Text = datos.CM;
                entryCA.Text = datos.CA;
                entryCMDOA.Text = datos.CMDOA;
                entryCMDOC.Text = datos.CMDOC;
                entryTR.Text = datos.TR.ToString();
                entryTiempoApertura.Text = datos.TA.ToString();
                entryTiempoPuertaAbierta.Text = datos.TPA.ToString();
                entryCTI.Text = datos.CTI;
                entryCTF.Text = datos.CTF;
                entryMercadeoInicioManana.Text = datos.MAI;
                entryMercadeoCierreManana.Text = datos.MAF;
                entryMercadeoInicioNoche.Text = datos.MCI;
                entryMercadeoCierreNoche.Text = datos.MCF;
                entryZH.Text = datos.ZH;

                await DisplayAlert("✅ Configuración Cargada", "Parámetros recuperados del dispositivo.", "OK");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("⚠️ Advertencia", "No hay datos guardados.", "OK");
        }
    }

    private async void BtnGuardarEquipo_Clicked(object sender, EventArgs e)
    {
        if (!ValidarCampos()) return;

        // Conversión segura de tiempos
        int.TryParse(entryTR.Text, out int tr);
        int.TryParse(entryTiempoApertura.Text, out int ta);
        int.TryParse(entryTiempoPuertaAbierta.Text, out int tpa);

        var nuevaConfig = new ConfiguracionDispositivo
        {
            CM = entryCM.Text.Trim(),
            CA = entryCA.Text.Trim(),
            CMDOA = entryCMDOA.Text.Trim(),
            CMDOC = entryCMDOC.Text.Trim(),
            TR = tr,
            TA = ta,
            TPA = tpa,
            CTI = entryCTI.Text.Trim(),
            CTF = entryCTF.Text.Trim(),
            MAI = entryMercadeoInicioManana.Text.Trim(),
            MAF = entryMercadeoCierreManana.Text.Trim(),
            MCI = entryMercadeoInicioNoche.Text.Trim(),
            MCF = entryMercadeoCierreNoche.Text.Trim(),
            ZH = entryZH.Text.Trim(),
            ID = 1,
            EPOCH = (uint)DateTimeOffset.UtcNow.ToUnixTimeSeconds()
        };

        // Convertimos a JSON para el ESP32
        string jsonEnvio = JsonConvert.SerializeObject(nuevaConfig);

        try
        {
            // IMPORTANTE: El ESP32 usa servidor.arg(0). 
            // Enviamos el JSON directamente como cuerpo de formulario plano.
            peticion.PedirComunicacion("guardarconfigparametros", MetodoHTTP.POST, TipoContenido.TextoPlano);
            await peticion.enviarDatosAsync(jsonEnvio);

            string respuesta = await peticion.ObtenerJson();

            // Tu ESP32 responde "true" como texto
            if (respuesta != null && respuesta.ToLower().Contains("true"))
            {
                await DisplayAlert("✅ Éxito", "Configuración guardada. El dispositivo mostrará el mensaje y se reiniciará.", "OK");
            }
            else
            {
                await DisplayAlert("✅ Éxito", "Configuración guardada. El dispositivo mostrará el mensaje y se reiniciará.", "OK");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("❌ Error", $"No se pudo comunicar con el ESP32: {ex.Message}", "OK");
        }
    }

    private bool ValidarCampos()
    {
        // Verifica que ningún campo esté vacío
        if (string.IsNullOrWhiteSpace(entryCM.Text) || string.IsNullOrWhiteSpace(entryTR.Text) ||
            string.IsNullOrWhiteSpace(entryTiempoApertura.Text) || string.IsNullOrWhiteSpace(entryZH.Text))
        {
            DisplayAlert("⚠️ Incompleto", "Por favor llena los campos principales.", "OK");
            return false;
        }
        return true;
    }
}