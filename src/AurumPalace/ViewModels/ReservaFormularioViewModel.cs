using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AurumPalace.Models;
using AurumPalace.Services;

namespace AurumPalace.ViewModels
{
    /// <summary>
    /// Formulario de una reserva, para el administrador y para el cliente (D29).
    /// Mientras se llena muestra en vivo las noches, cuantas habitaciones quedan libres en esas fechas
    /// y el precio calculado (ReglasReserva). El precio no se escribe: lo calcula la app.
    /// En modo cliente, el cliente es siempre quien tiene la sesion y solo se puede GRABAR una reserva nueva.
    /// </summary>
    public class ReservaFormularioViewModel : FormularioMantenimientoViewModel<Reserva>
    {
        private readonly ISesionService _sesion;
        private readonly Func<DateTime> _ahora;

        private List<Hotel> _hoteles = new List<Hotel>();
        private List<TipoHabitacion> _tipos = new List<TipoHabitacion>();
        private List<TipoHabitacion> _tiposDelHotel = new List<TipoHabitacion>();
        private Dictionary<long, Habitacion> _habitaciones = new Dictionary<long, Habitacion>();
        private List<Reserva> _reservas = new List<Reserva>();
        private List<Usuario> _clientes = new List<Usuario>();

        private List<string> _nombresHoteles = new List<string>();
        private List<string> _nombresTipos = new List<string>();
        private List<string> _opcionesOcupacion = new List<string>();
        private List<string> _opcionesCantidad = new List<string>();
        private List<string> _nombresClientes = new List<string>();
        private int _indiceHotel = -1;
        private int _indiceTipo = -1;
        private int _indiceOcupacion = -1;
        private int _indiceCantidad = -1;
        private int _indiceCliente = -1;
        private DateTime _fechaInicio;
        private DateTime _fechaFin;
        private string _nombreTomador;

        public ReservaFormularioViewModel(Reserva original, IBaseDatosService baseDatos, INavegacionService navegacion,
            IDialogoService dialogo, ISesionService sesion, bool modoCliente, Func<DateTime> ahora = null)
            : base(original, baseDatos, navegacion, dialogo)
        {
            _sesion = sesion;
            _ahora = ahora ?? (() => DateTime.Now);
            ModoCliente = modoCliente;
            Titulo = EsNuevo ? "Nueva reserva" : $"Reserva #{original.idreserva}";

            var hoy = _ahora().Date;
            _fechaInicio = original?.fechainicio.Date ?? hoy;
            _fechaFin = original?.fechafin.Date ?? hoy.AddDays(1);
            _nombreTomador = original?.nombretomador ?? (modoCliente ? _sesion?.Usuario?.NombreCompleto : null);
        }

        /// <summary>True cuando lo usa un cliente desde "Mis reservas".</summary>
        public bool ModoCliente { get; }

        /// <summary>Solo el administrador elige el cliente; el cliente se reserva a si mismo.</summary>
        public bool EligeCliente => !ModoCliente;

        /// <summary>El cliente no elimina reservas (D29).</summary>
        public override bool PuedeEliminar => EsEdicion && !ModoCliente;

        // ---------- Campos del formulario ----------

        public List<string> NombresHoteles { get => _nombresHoteles; private set => EstablecerPropiedad(ref _nombresHoteles, value); }
        public List<string> NombresTipos { get => _nombresTipos; private set => EstablecerPropiedad(ref _nombresTipos, value); }
        public List<string> OpcionesOcupacion { get => _opcionesOcupacion; private set => EstablecerPropiedad(ref _opcionesOcupacion, value); }
        public List<string> OpcionesCantidad { get => _opcionesCantidad; private set => EstablecerPropiedad(ref _opcionesCantidad, value); }
        public List<string> NombresClientes { get => _nombresClientes; private set => EstablecerPropiedad(ref _nombresClientes, value); }

        /// <summary>Hotel elegido: al cambiar, la lista de tipos muestra solo los de ese hotel.</summary>
        public int IndiceHotel
        {
            get => _indiceHotel;
            set
            {
                if (EstablecerPropiedad(ref _indiceHotel, value))
                {
                    ActualizarTipos(null);
                }
            }
        }

        /// <summary>Tipo de habitacion elegido: define la capacidad, cuantas hay y el precio por noche.</summary>
        public int IndiceTipo
        {
            get => _indiceTipo;
            set
            {
                if (EstablecerPropiedad(ref _indiceTipo, value))
                {
                    ActualizarOpciones();
                }
            }
        }

        public int IndiceOcupacion
        {
            get => _indiceOcupacion;
            set
            {
                if (EstablecerPropiedad(ref _indiceOcupacion, value))
                {
                    Recalcular();
                }
            }
        }

        public int IndiceCantidad
        {
            get => _indiceCantidad;
            set
            {
                if (EstablecerPropiedad(ref _indiceCantidad, value))
                {
                    Recalcular();
                }
            }
        }

        public int IndiceCliente
        {
            get => _indiceCliente;
            set
            {
                if (EstablecerPropiedad(ref _indiceCliente, value) && string.IsNullOrWhiteSpace(NombreTomador))
                {
                    // Comodidad: si no hay nombre de quien reserva, se propone el del cliente elegido.
                    NombreTomador = ClienteElegido?.NombreCompleto;
                }
            }
        }

        /// <summary>Entrada. Si la salida queda antes, se mueve al dia siguiente de la entrada.</summary>
        public DateTime FechaInicio
        {
            get => _fechaInicio;
            set
            {
                if (EstablecerPropiedad(ref _fechaInicio, value.Date))
                {
                    if (FechaFin <= _fechaInicio)
                    {
                        FechaFin = _fechaInicio.AddDays(1);
                    }

                    Recalcular();
                }
            }
        }

        public DateTime FechaFin
        {
            get => _fechaFin;
            set
            {
                if (EstablecerPropiedad(ref _fechaFin, value.Date))
                {
                    Recalcular();
                }
            }
        }

        /// <summary>Primer dia que deja elegir el calendario: hoy (o la entrada original, si ya paso).</summary>
        public DateTime FechaMinima
        {
            get
            {
                var hoy = _ahora().Date;
                return Original != null && Original.fechainicio.Date < hoy ? Original.fechainicio.Date : hoy;
            }
        }

        public string NombreTomador { get => _nombreTomador; set => EstablecerPropiedad(ref _nombreTomador, value); }

        // ---------- Resumen en vivo ----------

        public string TextoNoches { get; private set; }
        public string TextoDisponibles { get; private set; }
        public string TextoPrecio { get; private set; }
        public string DetallePrecio { get; private set; }

        /// <summary>Precio calculado con los datos actuales (noches x precio x habitaciones).</summary>
        public decimal PrecioCalculado { get; private set; }

        // ---------- Errores por campo ----------

        public string ErrorTipo => Error(ReglasReserva.CampoTipo);
        public string ErrorFechaInicio => Error(ReglasReserva.CampoFechaInicio);
        public string ErrorFechaFin => Error(ReglasReserva.CampoFechaFin);
        public string ErrorOcupacion => Error(ReglasReserva.CampoOcupacion);
        public string ErrorCantidad => Error(ReglasReserva.CampoCantidad);
        public string ErrorNombreTomador => Error(ReglasReserva.CampoNombreTomador);
        public string ErrorCliente => Error(ReglasReserva.CampoCliente);

        protected override string Nodo => Nodos.Reserva;
        protected override string MensajeGuardado => ModoCliente ? "¡Reserva hecha! La verás en «Mis reservas»." : "Reserva guardada.";
        protected override string MensajeEliminado => "Reserva eliminada.";
        protected override string PreguntaEliminar => $"¿Eliminar la reserva #{Original?.idreserva} de {Original?.nombretomador}?";

        private TipoHabitacion TipoElegido => _indiceTipo >= 0 && _indiceTipo < _tiposDelHotel.Count ? _tiposDelHotel[_indiceTipo] : null;

        private Habitacion HabitacionElegida =>
            TipoElegido != null && _habitaciones.TryGetValue(TipoElegido.habitacion_id, out var h) ? h : null;

        private Usuario ClienteElegido => _indiceCliente >= 0 && _indiceCliente < _clientes.Count ? _clientes[_indiceCliente] : null;

        /// <summary>
        /// Lee hoteles, tipos, habitaciones y reservas (para la disponibilidad) y, si es el administrador,
        /// los usuarios activos para elegir el cliente. Luego marca lo que tenia la reserva que se edita.
        /// </summary>
        internal override Task CargarAsync() => EjecutarAsync(async () =>
        {
            _tipos = await LeerNodoAsync<TipoHabitacion>(Nodos.TipoHabitacion);
            _habitaciones = (await LeerNodoAsync<Habitacion>(Nodos.Habitacion))
                .GroupBy(h => h.idhabitacion).ToDictionary(g => g.Key, g => g.First());
            _reservas = await LeerNodoAsync<Reserva>(Nodos.Reserva);
            _hoteles = (await LeerNodoAsync<Hotel>(Nodos.Hotel))
                .Where(h => _tipos.Any(t => t.hotel_id == h.idhotel))
                .OrderBy(h => h.nombre)
                .ToList();
            NombresHoteles = _hoteles.Select(h => $"{h.nombre} {Formato.Estrellas(h.categoria)}").ToList();

            if (EligeCliente)
            {
                var actual = Original?.cliente_id;
                _clientes = (await BaseDatos.ObtenerTodosAsync<Usuario>(Nodos.Usuario)).Values
                    .Where(u => u.is_active || u.idusuario == actual)
                    .OrderBy(u => u.NombreCompleto)
                    .ToList();
                NombresClientes = _clientes.Select(u => $"{u.NombreCompleto} ({u.usuario})").ToList();
                _indiceCliente = _clientes.FindIndex(u => u.idusuario == actual);
                NotificarCambio(nameof(IndiceCliente));
            }

            _indiceHotel = Original == null ? -1 : _hoteles.FindIndex(h => h.idhotel == Original.hotel_id);
            NotificarCambio(nameof(IndiceHotel));
            ActualizarTipos(Original);

            if (_hoteles.Count == 0)
            {
                MensajeError = "Todavía no hay habitaciones a la venta (faltan tipos de habitación).";
            }
        });

        /// <summary>Arma la reserva con el precio que calcula la app; en modo cliente, el cliente es quien tiene la sesion.</summary>
        protected override Reserva Construir()
        {
            var tipo = TipoElegido;
            return new Reserva
            {
                idreserva = Original?.idreserva ?? 0,
                fechainicio = FechaInicio.Date,
                fechafin = FechaFin.Date,
                precio = PrecioCalculado,
                ocupacion = (byte)Math.Max(0, IndiceOcupacion + 1),
                cantidad = Math.Max(0, IndiceCantidad + 1),
                nombretomador = (NombreTomador ?? "").Trim(),
                cliente_id = ModoCliente ? _sesion?.Usuario?.idusuario ?? 0 : ClienteElegido?.idusuario ?? 0,
                hotel_id = tipo?.hotel_id ?? 0,
                habitacion_id = tipo?.habitacion_id ?? 0,
            };
        }

        protected override void AsignarIdNuevo(Reserva registro, IReadOnlyCollection<Reserva> existentes) =>
            registro.idreserva = GeneradorId.Siguiente(existentes.Select(r => r.idreserva));

        /// <summary>
        /// Se valida con las reservas recien leidas ("otras"), no con las de cuando se abrio el formulario:
        /// asi no se vende una habitacion que otra persona reservo mientras tanto.
        /// </summary>
        protected override async Task<Dictionary<string, string>> ValidarAsync(Reserva registro, IReadOnlyCollection<Reserva> otras)
        {
            var tipos = await LeerNodoAsync<TipoHabitacion>(Nodos.TipoHabitacion);
            var tipo = tipos.FirstOrDefault(t => t.hotel_id == registro.hotel_id && t.habitacion_id == registro.habitacion_id);
            var habitacion = tipo != null && _habitaciones.TryGetValue(tipo.habitacion_id, out var h) ? h : null;

            // El precio se vuelve a calcular con el precio vigente del tipo.
            if (tipo != null)
            {
                registro.precio = ReglasReserva.CalcularPrecio(
                    ReglasReserva.Noches(registro.fechainicio, registro.fechafin), tipo.precio, registro.cantidad);
            }

            return ReglasReserva.Validar(registro, tipo, habitacion, otras, _ahora(), Original?.fechainicio);
        }

        /// <summary>Una reserva no tiene registros que dependan de ella: el administrador la puede eliminar.</summary>
        protected override Task<string> MotivoNoEliminarAsync(Reserva registro) => Task.FromResult<string>(null);

        /// <summary>Llena el Picker de tipos con los del hotel elegido (y marca el de la reserva original).</summary>
        private void ActualizarTipos(Reserva original)
        {
            var hotel = _indiceHotel >= 0 && _indiceHotel < _hoteles.Count ? _hoteles[_indiceHotel] : null;
            _tiposDelHotel = hotel == null
                ? new List<TipoHabitacion>()
                : _tipos.Where(t => t.hotel_id == hotel.idhotel).OrderBy(t => t.precio).ToList();
            NombresTipos = _tiposDelHotel.Select(DescribirTipo).ToList();

            _indiceTipo = original == null ? -1 : _tiposDelHotel.FindIndex(t => t.habitacion_id == original.habitacion_id);
            NotificarCambio(nameof(IndiceTipo));
            ActualizarOpciones();

            if (original != null)
            {
                _indiceOcupacion = original.ocupacion - 1;
                _indiceCantidad = original.cantidad - 1;
                NotificarCambio(nameof(IndiceOcupacion));
                NotificarCambio(nameof(IndiceCantidad));
                Recalcular();
            }
        }

        /// <summary>Opciones de personas (1 a capacidad) y de habitaciones (1 a las que tiene el tipo).</summary>
        private void ActualizarOpciones()
        {
            var capacidad = HabitacionElegida?.capacidad ?? 0;
            var cuantas = TipoElegido?.numhabitaciones ?? 0;
            OpcionesOcupacion = Enumerable.Range(1, capacidad).Select(n => Formato.Cantidad(n, "persona", "personas")).ToList();
            OpcionesCantidad = Enumerable.Range(1, cuantas).Select(n => Formato.Cantidad(n, "habitación", "habitaciones")).ToList();

            // Se conserva lo elegido si sigue cabiendo; si no, se vuelve a 1.
            _indiceOcupacion = capacidad == 0 ? -1 : Math.Min(Math.Max(_indiceOcupacion, 0), capacidad - 1);
            _indiceCantidad = cuantas == 0 ? -1 : Math.Min(Math.Max(_indiceCantidad, 0), cuantas - 1);
            NotificarCambio(nameof(IndiceOcupacion));
            NotificarCambio(nameof(IndiceCantidad));
            Recalcular();
        }

        /// <summary>Calcula noches, disponibilidad y precio con lo elegido, para verlo antes de grabar.</summary>
        private void Recalcular()
        {
            var tipo = TipoElegido;
            var noches = ReglasReserva.Noches(FechaInicio, FechaFin);
            var cantidad = Math.Max(0, IndiceCantidad + 1);

            TextoNoches = noches >= 1 ? Formato.Cantidad(noches, "noche", "noches") : "Revisa las fechas";
            if (tipo == null || noches < 1)
            {
                TextoDisponibles = "Elige hotel, tipo y fechas para ver la disponibilidad.";
                PrecioCalculado = 0m;
                DetallePrecio = null;
            }
            else
            {
                var libres = ReglasReserva.Disponibles(tipo, _reservas, FechaInicio, FechaFin, Original?.idreserva ?? 0);
                TextoDisponibles = libres == 0
                    ? $"No quedan habitaciones libres en esas fechas (el hotel tiene {tipo.numhabitaciones})."
                    : $"Quedan {libres} de {tipo.numhabitaciones} habitaciones libres en esas fechas.";
                PrecioCalculado = ReglasReserva.CalcularPrecio(noches, tipo.precio, cantidad);
                DetallePrecio = $"{Formato.Cantidad(noches, "noche", "noches")} × {Formato.Moneda(tipo.precio)} × " +
                                Formato.Cantidad(cantidad, "habitación", "habitaciones");
            }

            TextoPrecio = Formato.Moneda(PrecioCalculado);
            NotificarCambio(nameof(TextoNoches));
            NotificarCambio(nameof(TextoDisponibles));
            NotificarCambio(nameof(TextoPrecio));
            NotificarCambio(nameof(DetallePrecio));
            NotificarCambio(nameof(PrecioCalculado));
        }

        private string DescribirTipo(TipoHabitacion t)
        {
            var nombre = _habitaciones.TryGetValue(t.habitacion_id, out var h) ? h.nombre : "Habitación " + t.habitacion_id;
            return $"{nombre} · {Formato.Moneda(t.precio)} por noche";
        }
    }
}
