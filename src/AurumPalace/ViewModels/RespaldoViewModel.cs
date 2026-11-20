using System;
using System.Threading.Tasks;
using System.Windows.Input;
using AurumPalace.Services;
using Xamarin.Forms;

namespace AurumPalace.ViewModels
{
    /// <summary>
    /// Respaldo (backup) de la base, solo para administradores (especificacion 3.5). "Crear respaldo" LEE los
    /// 6 nodos de ReservasHotel y guarda un archivo ReservasHotel_aaaammdd_hhmm.json en la carpeta privada
    /// de la app; "Compartir" lo envia a donde la persona elija. No escribe nada en Firebase.
    /// Restaurar desde un archivo no esta incluido: escribiria en la base real (punto de control, D36).
    /// </summary>
    public class RespaldoViewModel : VistaModeloBase
    {
        /// <summary>Subcarpeta de la carpeta privada de la app donde se guardan los respaldos.</summary>
        public const string CarpetaRespaldos = "Respaldos";

        private readonly Func<DateTime> _ahora;
        private IBaseDatosService _baseDatos;
        private IArchivoService _archivos;
        private string _rutaArchivo;
        private string _nombreArchivo;
        private string _resumen;
        private string _mensajeError;

        public RespaldoViewModel() : this(null, null, null)
        {
        }

        public RespaldoViewModel(IBaseDatosService baseDatos, IArchivoService archivos, Func<DateTime> ahora)
        {
            _baseDatos = baseDatos;
            _archivos = archivos;
            _ahora = ahora ?? (() => DateTime.Now);
            Titulo = "Respaldo";
            CrearCommand = new Command(async () => await CrearAsync(), () => !EstaOcupado);
            CompartirCommand = new Command(async () => await CompartirAsync(), () => !EstaOcupado && HayArchivo);
        }

        /// <summary>Aviso fijo: el archivo lleva datos personales.</summary>
        public string Aviso =>
            "El respaldo incluye los datos de todos los usuarios, con sus correos. Compártelo solo a un lugar privado " +
            "(tu correo o tu Drive) y no lo subas al repositorio.";

        public bool HayArchivo => _rutaArchivo != null;

        /// <summary>Nombre del ultimo archivo creado.</summary>
        public string NombreArchivo
        {
            get => _nombreArchivo;
            private set => EstablecerPropiedad(ref _nombreArchivo, value);
        }

        /// <summary>Ruta completa en el telefono (para el informe y para quien quiera ubicarlo).</summary>
        public string RutaArchivo
        {
            get => _rutaArchivo;
            private set
            {
                if (EstablecerPropiedad(ref _rutaArchivo, value))
                {
                    NotificarCambio(nameof(HayArchivo));
                    ((Command)CompartirCommand).ChangeCanExecute();
                }
            }
        }

        /// <summary>Cuantos registros trae cada nodo.</summary>
        public string Resumen
        {
            get => _resumen;
            private set => EstablecerPropiedad(ref _resumen, value);
        }

        public string MensajeError
        {
            get => _mensajeError;
            private set => EstablecerPropiedad(ref _mensajeError, value);
        }

        public ICommand CrearCommand { get; }
        public ICommand CompartirCommand { get; }

        internal async Task CrearAsync()
        {
            CambiarOcupado(true);
            MensajeError = null;
            try
            {
                var json = await Servicio(ref _baseDatos).ObtenerTodoJsonAsync();
                var contenido = Respaldo.Preparar(json);
                var nombre = Respaldo.NombreArchivo(_ahora());
                RutaArchivo = await Servicio(ref _archivos).GuardarAsync(CarpetaRespaldos, nombre, contenido.Json, conBom: false);
                NombreArchivo = nombre;
                Resumen = $"Respaldo creado con {Formato.Cantidad(contenido.Total, "registro", "registros")}:\n" +
                          Respaldo.Resumen(contenido);
            }
            catch (ErrorFirebaseException ex)
            {
                MensajeError = ex.MensajeUsuario;
            }
            finally
            {
                CambiarOcupado(false);
            }
        }

        internal async Task CompartirAsync()
        {
            if (!HayArchivo)
            {
                return;
            }

            MensajeError = null;
            try
            {
                await Servicio(ref _archivos).CompartirAsync(RutaArchivo, "Respaldo de Aurum Palace");
            }
            catch (ErrorFirebaseException ex)
            {
                MensajeError = ex.MensajeUsuario;
            }
        }

        private void CambiarOcupado(bool valor)
        {
            EstaOcupado = valor;
            ((Command)CrearCommand).ChangeCanExecute();
            ((Command)CompartirCommand).ChangeCanExecute();
        }
    }
}
