using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using AurumPalace.Models;
using AurumPalace.Services;
using Xamarin.Forms;

namespace AurumPalace.ViewModels
{
    /// <summary>
    /// Reporte de reservas (especificacion 3.5), solo para administradores. Lee los nodos una vez al aparecer
    /// y filtra en memoria cada vez que cambia un filtro (hotel, rango de fechas, cliente), sin volver a Firebase.
    /// Muestra los totales y exporta el resultado filtrado a CSV para compartirlo. No escribe en la base.
    /// </summary>
    public class ReporteViewModel : VistaModeloBase
    {
        /// <summary>Subcarpeta de la carpeta privada de la app donde se guardan los CSV.</summary>
        public const string CarpetaReportes = "Reportes";

        private readonly Func<DateTime> _ahora;
        private IBaseDatosService _baseDatos;
        private IDialogoService _dialogo;
        private IArchivoService _archivos;

        private List<Reserva> _reservas = new List<Reserva>();
        private List<Usuario> _usuarios = new List<Usuario>();
        private List<Hotel> _hoteles = new List<Hotel>();
        private Dictionary<long, string> _nombresHoteles = new Dictionary<long, string>();
        private Dictionary<long, string> _nombresHabitaciones = new Dictionary<long, string>();
        private Dictionary<long, string> _nombresClientes = new Dictionary<long, string>();
        private List<Reserva> _resultado = new List<Reserva>();
        private IReadOnlyList<FilaMantenimiento> _filas = new List<FilaMantenimiento>();
        private string _mensajeVacio;

        private IReadOnlyList<string> _opcionesHotel = new[] { TodosLosHoteles };
        private int _indiceHotel;
        private bool _usarFechas;
        private DateTime _desde;
        private DateTime _hasta;
        private string _cliente;
        private string _textoTotales;
        private string _errorFechas;
        private string _mensajeError;

        public const string TodosLosHoteles = "Todos los hoteles";

        public ReporteViewModel() : this(null, null, null, null)
        {
        }

        public ReporteViewModel(IBaseDatosService baseDatos, IDialogoService dialogo, IArchivoService archivos, Func<DateTime> ahora)
        {
            _baseDatos = baseDatos;
            _dialogo = dialogo;
            _archivos = archivos;
            _ahora = ahora ?? (() => DateTime.Now);
            Titulo = "Reportes";

            // Rango por defecto: el mes actual (solo se aplica si se activa "Filtrar por fechas").
            var hoy = _ahora().Date;
            _desde = new DateTime(hoy.Year, hoy.Month, 1);
            _hasta = _desde.AddMonths(1).AddDays(-1);

            CargarCommand = new Command(async () => await CargarAsync(), () => !EstaOcupado);
            ExportarCommand = new Command(async () => await ExportarAsync(), () => !EstaOcupado);
            LimpiarCommand = new Command(Limpiar);
        }

        /// <summary>
        /// Filas del reporte. Es una lista que se REEMPLAZA entera en cada filtro (no una ObservableCollection que
        /// se vacia y se llena fila por fila): asi la CollectionView de Android recibe un solo cambio.
        /// </summary>
        public IReadOnlyList<FilaMantenimiento> Filas
        {
            get => _filas;
            private set => EstablecerPropiedad(ref _filas, value);
        }

        /// <summary>"Todos los hoteles" y luego cada hotel por nombre.</summary>
        public IReadOnlyList<string> OpcionesHotel
        {
            get => _opcionesHotel;
            private set => EstablecerPropiedad(ref _opcionesHotel, value);
        }

        public int IndiceHotel
        {
            get => _indiceHotel;
            set
            {
                if (EstablecerPropiedad(ref _indiceHotel, value))
                {
                    Aplicar();
                }
            }
        }

        /// <summary>Si es false, las fechas no filtran (se ve todo el historial).</summary>
        public bool UsarFechas
        {
            get => _usarFechas;
            set
            {
                if (EstablecerPropiedad(ref _usarFechas, value))
                {
                    Aplicar();
                }
            }
        }

        public DateTime Desde
        {
            get => _desde;
            set
            {
                if (EstablecerPropiedad(ref _desde, value.Date))
                {
                    Aplicar();
                }
            }
        }

        public DateTime Hasta
        {
            get => _hasta;
            set
            {
                if (EstablecerPropiedad(ref _hasta, value.Date))
                {
                    Aplicar();
                }
            }
        }

        /// <summary>Texto del cliente: busca en el nombre del tomador, el nombre del usuario o su usuario.</summary>
        public string Cliente
        {
            get => _cliente;
            set
            {
                if (EstablecerPropiedad(ref _cliente, value))
                {
                    Aplicar();
                }
            }
        }

        /// <summary>"3 reservas · 10 noches · RD$ 45,000.00".</summary>
        public string TextoTotales
        {
            get => _textoTotales;
            private set => EstablecerPropiedad(ref _textoTotales, value);
        }

        public string ErrorFechas
        {
            get => _errorFechas;
            private set => EstablecerPropiedad(ref _errorFechas, value);
        }

        public string MensajeError
        {
            get => _mensajeError;
            private set => EstablecerPropiedad(ref _mensajeError, value);
        }

        /// <summary>Explica por que la lista esta vacia (null si hay resultados o si ya se muestra un error de fechas).</summary>
        public string MensajeVacio
        {
            get => _mensajeVacio;
            private set => EstablecerPropiedad(ref _mensajeVacio, value);
        }

        public const string SinReservas = "Todavía no hay reservas.";
        public const string SinReservasEnFechas = "No hay reservas en esas fechas.";
        public const string SinReservasConFiltros = "No hay reservas con esos filtros.";

        private string TextoSinResultados(bool filtraFechas)
        {
            if (ErrorFechas != null)
            {
                return null;
            }

            if (_reservas.Count == 0)
            {
                return SinReservas;
            }

            return filtraFechas ? SinReservasEnFechas : SinReservasConFiltros;
        }

        public ICommand CargarCommand { get; }
        public ICommand ExportarCommand { get; }
        public ICommand LimpiarCommand { get; }

        /// <summary>Reservas que quedaron despues de filtrar (las que se exportan).</summary>
        public IReadOnlyList<Reserva> Resultado => _resultado;

        private IBaseDatosService BaseDatos => Servicio(ref _baseDatos);
        private IDialogoService Dialogo => Servicio(ref _dialogo);
        private IArchivoService Archivos => Servicio(ref _archivos);

        internal async Task CargarAsync()
        {
            CambiarOcupado(true);
            MensajeError = null;
            try
            {
                // Recuerda el hotel elegido antes de releer, para conservarlo si sigue existiendo.
                var elegido = HotelElegido();
                _reservas = (await BaseDatos.ObtenerTodosAsync<Reserva>(Nodos.Reserva)).Values.Where(r => r != null).ToList();
                _hoteles = (await BaseDatos.ObtenerTodosAsync<Hotel>(Nodos.Hotel)).Values.Where(h => h != null)
                    .OrderBy(h => h.nombre).ToList();
                var habitaciones = (await BaseDatos.ObtenerTodosAsync<Habitacion>(Nodos.Habitacion)).Values.Where(h => h != null);
                _usuarios = (await BaseDatos.ObtenerTodosAsync<Usuario>(Nodos.Usuario)).Values.Where(u => u != null).ToList();

                _nombresHoteles = _hoteles.GroupBy(h => h.idhotel).ToDictionary(g => g.Key, g => g.First().nombre);
                _nombresHabitaciones = habitaciones.GroupBy(h => h.idhabitacion).ToDictionary(g => g.Key, g => g.First().nombre);
                _nombresClientes = _usuarios.GroupBy(u => u.idusuario).ToDictionary(g => g.Key, g => g.First().NombreCompleto);

                OpcionesHotel = new[] { TodosLosHoteles }.Concat(_hoteles.Select(h => h.nombre)).ToList();
                var nuevoIndice = elegido == null ? 0 : _hoteles.FindIndex(h => h.idhotel == elegido) + 1;
                _indiceHotel = -1;
                IndiceHotel = Math.Max(0, nuevoIndice);
                Aplicar();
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

        /// <summary>Vuelve a los filtros iniciales: todos los hoteles, sin fechas, sin cliente.</summary>
        internal void Limpiar()
        {
            _cliente = null;
            NotificarCambio(nameof(Cliente));
            _usarFechas = false;
            NotificarCambio(nameof(UsarFechas));
            _indiceHotel = 0;
            NotificarCambio(nameof(IndiceHotel));
            Aplicar();
        }

        /// <summary>Guarda el resultado filtrado como CSV y abre "Compartir".</summary>
        internal async Task ExportarAsync()
        {
            if (_resultado.Count == 0)
            {
                await Dialogo.AvisarAsync("Exportar", "No hay reservas para exportar con estos filtros.");
                return;
            }

            CambiarOcupado(true);
            try
            {
                var csv = ExportadorCsv.Generar(_resultado, _nombresHoteles, _nombresHabitaciones, _nombresClientes);
                var ruta = await Archivos.GuardarAsync(CarpetaReportes, ExportadorCsv.NombreArchivo(_ahora()), csv, conBom: true);
                await Archivos.CompartirAsync(ruta, "Reporte de reservas");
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

        private long? HotelElegido() =>
            _indiceHotel > 0 && _indiceHotel <= _hoteles.Count ? _hoteles[_indiceHotel - 1].idhotel : (long?)null;

        /// <summary>Filtra en memoria y rehace las filas y los totales.</summary>
        private void Aplicar()
        {
            DateTime? desde = UsarFechas ? Desde : (DateTime?)null;
            DateTime? hasta = UsarFechas ? Hasta : (DateTime?)null;
            ErrorFechas = ReglasReporte.ValidarRango(desde, hasta);
            _resultado = ErrorFechas != null
                ? new List<Reserva>()
                : ReglasReporte.Filtrar(_reservas, new FiltroReporte { HotelId = HotelElegido(), Desde = desde, Hasta = hasta, Cliente = Cliente }, _usuarios);

            // Se entrega una lista NUEVA de una sola vez (nunca Clear + Add uno por uno): en Android, la
            // CollectionView se cerraba al pasar de "sin resultados" a "con resultados" agregando filas sueltas.
            Filas = _resultado.Select(CrearFila).ToList();
            MensajeVacio = Filas.Count > 0 ? null : TextoSinResultados(desde != null);

            var totales = ReglasReporte.Totales(_resultado);
            TextoTotales = $"{Formato.Cantidad(totales.Reservas, "reserva", "reservas")} · " +
                           $"{Formato.Cantidad(totales.Noches, "noche", "noches")} · {Formato.Moneda(totales.Monto)}";
        }

        private FilaMantenimiento CrearFila(Reserva r)
        {
            var hotel = _nombresHoteles.TryGetValue(r.hotel_id, out var h) ? h : "Hotel " + r.hotel_id;
            var habitacion = _nombresHabitaciones.TryGetValue(r.habitacion_id, out var hab) ? hab : "Habitación " + r.habitacion_id;
            var noches = ReglasReserva.Noches(r.fechainicio, r.fechafin);
            var detalle = $"{hotel} · {habitacion} · {Formato.Cantidad(r.cantidad, "habitación", "habitaciones")}\n" +
                          $"{Formato.Fecha(r.fechainicio)} → {Formato.Fecha(r.fechafin)} · {Formato.Cantidad(noches, "noche", "noches")}";
            return new FilaMantenimiento($"#{r.idreserva} · {r.nombretomador}", detalle, Formato.Moneda(r.precio), r);
        }

        private void CambiarOcupado(bool valor)
        {
            EstaOcupado = valor;
            ((Command)CargarCommand).ChangeCanExecute();
            ((Command)ExportarCommand).ChangeCanExecute();
        }
    }
}
