using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using AurumPalace.Models;
using AurumPalace.Services;
using Xamarin.Forms;

namespace AurumPalace.ViewModels
{
    /// <summary>
    /// ViewModel de la pantalla Inicio: saludo segun la hora y el rol, y 3 indicadores (especificacion 3.3):
    /// hoteles activos, reservas vigentes y llegadas de hoy. El administrador ve los de todo el sistema;
    /// el cliente ve solo sus propias reservas. Los numeros se recalculan cada vez que la pantalla aparece.
    /// </summary>
    public class InicioViewModel : VistaModeloBase
    {
        private readonly Func<DateTime> _ahora;
        private ISesionService _sesion;
        private IBaseDatosService _baseDatos;
        private string _hotelesActivos = "—";
        private string _reservasVigentes = "—";
        private string _llegadasHoy = "—";
        private string _mensajeError;

        public InicioViewModel() : this(null, () => DateTime.Now)
        {
        }

        public InicioViewModel(ISesionService sesion, Func<DateTime> ahora) : this(sesion, null, ahora)
        {
        }

        public InicioViewModel(ISesionService sesion, IBaseDatosService baseDatos, Func<DateTime> ahora)
        {
            _sesion = sesion;
            _baseDatos = baseDatos;
            _ahora = ahora ?? (() => DateTime.Now);
            Titulo = "Inicio";
            var usuario = Servicio(ref _sesion).Usuario;
            var nombre = usuario?.nombres?.Split(' ')[0];
            SaludoTexto = string.IsNullOrEmpty(nombre)
                ? Saludo.SegunHora(_ahora().Hour)
                : $"{Saludo.SegunHora(_ahora().Hour)}, {nombre}";
            EsAdmin = Servicio(ref _sesion).EsAdmin;
            Rol = EsAdmin ? "Entraste como administrador." : "Entraste como cliente.";
            CargarCommand = new Command(async () => await CargarAsync(), () => !EstaOcupado);
        }

        public string SaludoTexto { get; }
        public string Rol { get; }
        public bool EsAdmin { get; }

        /// <summary>Textos bajo cada numero: el cliente ve "tus" reservas.</summary>
        public string EtiquetaVigentes => EsAdmin ? "Reservas vigentes" : "Tus reservas vigentes";
        public string EtiquetaLlegadas => EsAdmin ? "Llegadas de hoy" : "Tus llegadas de hoy";

        public string HotelesActivos
        {
            get => _hotelesActivos;
            private set => EstablecerPropiedad(ref _hotelesActivos, value);
        }

        public string ReservasVigentes
        {
            get => _reservasVigentes;
            private set => EstablecerPropiedad(ref _reservasVigentes, value);
        }

        public string LlegadasHoy
        {
            get => _llegadasHoy;
            private set => EstablecerPropiedad(ref _llegadasHoy, value);
        }

        public string MensajeError
        {
            get => _mensajeError;
            private set => EstablecerPropiedad(ref _mensajeError, value);
        }

        /// <summary>La pagina lo ejecuta al aparecer (AlAparecerBehavior).</summary>
        public ICommand CargarCommand { get; }

        internal async Task CargarAsync()
        {
            EstaOcupado = true;
            MensajeError = null;
            try
            {
                var db = Servicio(ref _baseDatos);
                var hoteles = (await db.ObtenerTodosAsync<Hotel>(Nodos.Hotel)).Values;
                var tipos = (await db.ObtenerTodosAsync<TipoHabitacion>(Nodos.TipoHabitacion)).Values;
                var reservas = (await db.ObtenerTodosAsync<Reserva>(Nodos.Reserva)).Values;
                var clienteId = EsAdmin ? (long?)null : Servicio(ref _sesion).Usuario?.idusuario ?? -1;

                var numeros = Indicadores.Calcular(hoteles.Where(h => h != null), tipos.Where(t => t != null),
                    reservas.Where(r => r != null), _ahora(), clienteId);
                HotelesActivos = numeros.HotelesActivos.ToString();
                ReservasVigentes = numeros.ReservasVigentes.ToString();
                LlegadasHoy = numeros.LlegadasHoy.ToString();
            }
            catch (ErrorFirebaseException ex)
            {
                MensajeError = ex.MensajeUsuario;
            }
            finally
            {
                EstaOcupado = false;
            }
        }
    }
}
