using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using AurumPalace.Models;
using AurumPalace.Services;

namespace AurumPalace.ViewModels
{
    /// <summary>
    /// Lista del nodo "TipoHabitacion": que habitaciones ofrece cada hotel, a que precio y cuantas tiene.
    /// </summary>
    public class TiposHabitacionViewModel : ListaMantenimientoViewModel<TipoHabitacion>
    {
        private Dictionary<long, string> _hoteles = new Dictionary<long, string>();
        private Dictionary<long, string> _habitaciones = new Dictionary<long, string>();

        public TiposHabitacionViewModel() : this(null, null, null)
        {
        }

        public TiposHabitacionViewModel(IBaseDatosService baseDatos, INavegacionService navegacion, IDialogoService dialogo)
            : base(baseDatos, navegacion, dialogo)
        {
            Titulo = "Tipo de habitación";
        }

        public override string Icono => "ic_door";
        public override string TextoVacio => "No hay tipos de habitación. Primero crea hoteles y habitaciones; luego toca «+ Agregar».";
        public override string Ayuda => "Qué habitaciones ofrece cada hotel, su precio por noche y cuántas tiene.";
        protected override string Nodo => Nodos.TipoHabitacion;

        protected override async Task CargarRelacionadosAsync()
        {
            _hoteles = Nombres(await LeerNodoAsync<Hotel>(Nodos.Hotel), h => h.idhotel, h => h.nombre);
            _habitaciones = Nombres(await LeerNodoAsync<Habitacion>(Nodos.Habitacion), h => h.idhabitacion, h => h.nombre);
        }

        protected override IEnumerable<TipoHabitacion> Ordenar(IEnumerable<TipoHabitacion> registros) =>
            registros.OrderBy(t => NombreHotel(t)).ThenBy(t => t.precio);

        protected override FilaMantenimiento CrearFila(TipoHabitacion t)
        {
            var habitacion = _habitaciones.TryGetValue(t.habitacion_id, out var nombre) ? nombre : "Habitación " + t.habitacion_id;
            var detalle = $"{Formato.Moneda(t.precio)} por noche · {Formato.Cantidad(t.numhabitaciones, "habitación", "habitaciones")}";
            return new FilaMantenimiento($"{NombreHotel(t)} · {habitacion}", detalle, null, t);
        }

        protected override object CrearFormulario(TipoHabitacion t) =>
            new TipoHabitacionFormularioViewModel(t, BaseDatos, Navegacion, Dialogo);

        private string NombreHotel(TipoHabitacion t) =>
            _hoteles.TryGetValue(t.hotel_id, out var nombre) ? nombre : "Hotel " + t.hotel_id;

        private static Dictionary<long, string> Nombres<T>(IEnumerable<T> registros, System.Func<T, long> id, System.Func<T, string> nombre) =>
            registros.GroupBy(id).ToDictionary(g => g.Key, g => nombre(g.First()));
    }

    /// <summary>
    /// Formulario de un tipo de habitacion. Hotel y habitacion se eligen en Picker y forman la clave
    /// compuesta, por eso no se cambian al editar (especificacion 3.4). Precio y cantidad se escriben.
    /// </summary>
    public class TipoHabitacionFormularioViewModel : FormularioMantenimientoViewModel<TipoHabitacion>
    {
        private List<Hotel> _hoteles = new List<Hotel>();
        private List<Habitacion> _habitaciones = new List<Habitacion>();
        private List<string> _nombresHoteles = new List<string>();
        private List<string> _nombresHabitaciones = new List<string>();
        private int _indiceHotel = -1;
        private int _indiceHabitacion = -1;
        private string _descripcion;
        private string _precio;
        private string _numHabitaciones;

        public TipoHabitacionFormularioViewModel(TipoHabitacion original, IBaseDatosService baseDatos, INavegacionService navegacion, IDialogoService dialogo)
            : base(original, baseDatos, navegacion, dialogo)
        {
            Titulo = EsNuevo ? "Nuevo tipo de habitación" : "Editar tipo de habitación";
            if (original != null)
            {
                _descripcion = original.descripcion;
                _precio = original.precio.ToString("0.00", CultureInfo.InvariantCulture);
                _numHabitaciones = original.numhabitaciones.ToString(CultureInfo.InvariantCulture);
            }
        }

        public List<string> NombresHoteles { get => _nombresHoteles; private set => EstablecerPropiedad(ref _nombresHoteles, value); }
        public List<string> NombresHabitaciones { get => _nombresHabitaciones; private set => EstablecerPropiedad(ref _nombresHabitaciones, value); }
        public int IndiceHotel { get => _indiceHotel; set => EstablecerPropiedad(ref _indiceHotel, value); }
        public int IndiceHabitacion { get => _indiceHabitacion; set => EstablecerPropiedad(ref _indiceHabitacion, value); }
        public string Descripcion { get => _descripcion; set => EstablecerPropiedad(ref _descripcion, value); }

        /// <summary>Precio por noche como lo escribe la persona (se convierte al guardar).</summary>
        public string Precio { get => _precio; set => EstablecerPropiedad(ref _precio, value); }

        public string NumHabitaciones { get => _numHabitaciones; set => EstablecerPropiedad(ref _numHabitaciones, value); }

        public string SimboloMoneda => Formato.SimboloMoneda;

        public string ErrorHotel => Error(ValidadorMantenimientos.CampoHotel);
        public string ErrorHabitacion => Error(ValidadorMantenimientos.CampoHabitacion);
        public string ErrorDescripcion => Error(ValidadorMantenimientos.CampoDescripcion);
        public string ErrorPrecio => Error(ValidadorMantenimientos.CampoPrecio);
        public string ErrorNumHabitaciones => Error(ValidadorMantenimientos.CampoNumHabitaciones);

        protected override string Nodo => Nodos.TipoHabitacion;
        protected override string MensajeGuardado => "Tipo de habitación guardado.";
        protected override string MensajeEliminado => "Tipo de habitación eliminado.";
        protected override string PreguntaEliminar => "¿Eliminar este tipo de habitación del hotel?";

        /// <summary>Lee hoteles y habitaciones para los Picker y marca los del registro que se edita.</summary>
        internal override Task CargarAsync() => EjecutarAsync(async () =>
        {
            _hoteles = (await LeerNodoAsync<Hotel>(Nodos.Hotel)).OrderBy(h => h.nombre).ToList();
            _habitaciones = (await LeerNodoAsync<Habitacion>(Nodos.Habitacion)).OrderBy(h => h.capacidad).ThenBy(h => h.nombre).ToList();
            NombresHoteles = _hoteles.Select(h => h.nombre).ToList();
            NombresHabitaciones = _habitaciones
                .Select(h => $"{h.nombre} (hasta {Formato.Cantidad(h.capacidad, "persona", "personas")})")
                .ToList();
            if (Original != null)
            {
                IndiceHotel = _hoteles.FindIndex(h => h.idhotel == Original.hotel_id);
                IndiceHabitacion = _habitaciones.FindIndex(h => h.idhabitacion == Original.habitacion_id);
            }

            if (_hoteles.Count == 0 || _habitaciones.Count == 0)
            {
                MensajeError = "Primero crea al menos un hotel y una habitación.";
            }
        });

        protected override TipoHabitacion Construir()
        {
            var cantidad = Formato.LeerEntero(NumHabitaciones) ?? 0;
            return new TipoHabitacion
            {
                hotel_id = Original?.hotel_id ?? Elegido(_hoteles, IndiceHotel)?.idhotel ?? 0,
                habitacion_id = Original?.habitacion_id ?? Elegido(_habitaciones, IndiceHabitacion)?.idhabitacion ?? 0,
                descripcion = (Descripcion ?? "").Trim(),
                precio = Formato.LeerDecimal(Precio) ?? 0m,
                // Fuera de 1-255 se guarda 0 para que la validacion lo rechace (byte no admite mas de 255).
                numhabitaciones = cantidad >= ValidadorMantenimientos.NumHabitacionesMinimo && cantidad <= ValidadorMantenimientos.NumHabitacionesMaximo
                    ? (byte)cantidad
                    : (byte)0,
            };
        }

        /// <summary>La clave es el par hotel + habitacion: no hay id que calcular.</summary>
        protected override void AsignarIdNuevo(TipoHabitacion registro, IReadOnlyCollection<TipoHabitacion> existentes)
        {
        }

        protected override async Task<Dictionary<string, string>> ValidarAsync(TipoHabitacion registro, IReadOnlyCollection<TipoHabitacion> otros) =>
            ValidadorMantenimientos.ValidarTipoHabitacion(registro, otros,
                await LeerNodoAsync<Hotel>(Nodos.Hotel),
                await LeerNodoAsync<Habitacion>(Nodos.Habitacion));

        protected override async Task<string> MotivoNoEliminarAsync(TipoHabitacion registro) =>
            ReglasEliminacion.TipoHabitacion(registro, await LeerNodoAsync<Reserva>(Nodos.Reserva));

        private static T Elegido<T>(List<T> lista, int indice) where T : class =>
            indice >= 0 && indice < lista.Count ? lista[indice] : null;
    }
}
