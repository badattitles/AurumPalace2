using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AurumPalace.Models;
using AurumPalace.Services;

namespace AurumPalace.ViewModels
{
    /// <summary>Lista del nodo "hotel": nombre, estrellas, ubicacion y quien lo administra.</summary>
    public class HotelesViewModel : ListaMantenimientoViewModel<Hotel>
    {
        private Dictionary<long, string> _administradores = new Dictionary<long, string>();

        public HotelesViewModel() : this(null, null, null)
        {
        }

        public HotelesViewModel(IBaseDatosService baseDatos, INavegacionService navegacion, IDialogoService dialogo)
            : base(baseDatos, navegacion, dialogo)
        {
            Titulo = "Hoteles";
        }

        public override string Icono => "ic_hotel";
        public override string TextoVacio => "No hay hoteles todavía. Primero crea un administrador y luego toca «+ Agregar».";
        protected override string Nodo => Nodos.Hotel;

        protected override async Task CargarRelacionadosAsync() =>
            _administradores = (await LeerNodoAsync<Administrador>(Nodos.Administrador))
                .GroupBy(a => a.administrador_id)
                .ToDictionary(g => g.Key, g => g.First().nombre);

        protected override IEnumerable<Hotel> Ordenar(IEnumerable<Hotel> registros) => registros.OrderBy(h => h.nombre);

        protected override FilaMantenimiento CrearFila(Hotel h)
        {
            var administrador = _administradores.TryGetValue(h.administrador_id, out var nombre) ? nombre : "sin administrador";
            var detalle = $"{Formato.Estrellas(h.categoria)} · {h.localidad}, {h.provincia} · Adm.: {administrador}";
            return new FilaMantenimiento(h.nombre, detalle, null, h);
        }

        protected override object CrearFormulario(Hotel h) => new HotelFormularioViewModel(h, BaseDatos, Navegacion, Dialogo);
    }

    /// <summary>
    /// Formulario de un hotel. La categoria se elige con un Stepper (1 a 5 estrellas) y el administrador
    /// con un Picker que muestra los administradores activos (y el actual, aunque este inactivo).
    /// </summary>
    public class HotelFormularioViewModel : FormularioMantenimientoViewModel<Hotel>
    {
        /// <summary>Estrellas con las que empieza un hotel nuevo.</summary>
        public const int CategoriaInicial = 3;

        private string _nombre;
        private string _descripcion;
        private double _categoria = CategoriaInicial;
        private string _domicilio;
        private string _localidad;
        private string _provincia;
        private string _codPostal;
        private string _telefono;
        private int _indiceAdministrador = -1;
        private List<Administrador> _opciones = new List<Administrador>();
        private List<string> _nombresAdministradores = new List<string>();

        public HotelFormularioViewModel(Hotel original, IBaseDatosService baseDatos, INavegacionService navegacion, IDialogoService dialogo)
            : base(original, baseDatos, navegacion, dialogo)
        {
            Titulo = EsNuevo ? "Nuevo hotel" : "Editar hotel";
            if (original != null)
            {
                _nombre = original.nombre;
                _descripcion = original.descripcion;
                _categoria = original.categoria;
                _domicilio = original.domicilio;
                _localidad = original.localidad;
                _provincia = original.provincia;
                _codPostal = original.codpostal;
                _telefono = original.telefono;
            }
        }

        public string Nombre { get => _nombre; set => EstablecerPropiedad(ref _nombre, value); }
        public string Descripcion { get => _descripcion; set => EstablecerPropiedad(ref _descripcion, value); }
        public string Domicilio { get => _domicilio; set => EstablecerPropiedad(ref _domicilio, value); }
        public string Localidad { get => _localidad; set => EstablecerPropiedad(ref _localidad, value); }
        public string Provincia { get => _provincia; set => EstablecerPropiedad(ref _provincia, value); }
        public string CodPostal { get => _codPostal; set => EstablecerPropiedad(ref _codPostal, value); }
        public string Telefono { get => _telefono; set => EstablecerPropiedad(ref _telefono, value); }

        /// <summary>Estrellas (1 a 5). Es double porque el Stepper trabaja con double.</summary>
        public double Categoria
        {
            get => _categoria;
            set
            {
                if (EstablecerPropiedad(ref _categoria, value))
                {
                    NotificarCambio(nameof(Estrellas));
                }
            }
        }

        public string Estrellas => Formato.Estrellas((int)Categoria);
        public double CategoriaMinima => ValidadorMantenimientos.CategoriaMinima;
        public double CategoriaMaxima => ValidadorMantenimientos.CategoriaMaxima;

        /// <summary>Nombres que muestra el Picker de administradores.</summary>
        public List<string> NombresAdministradores
        {
            get => _nombresAdministradores;
            private set => EstablecerPropiedad(ref _nombresAdministradores, value);
        }

        /// <summary>Posicion elegida en el Picker (-1 = ninguno).</summary>
        public int IndiceAdministrador
        {
            get => _indiceAdministrador;
            set => EstablecerPropiedad(ref _indiceAdministrador, value);
        }

        public string ErrorNombre => Error(ValidadorMantenimientos.CampoNombre);
        public string ErrorDescripcion => Error(ValidadorMantenimientos.CampoDescripcion);
        public string ErrorCategoria => Error(ValidadorMantenimientos.CampoCategoria);
        public string ErrorDomicilio => Error(ValidadorMantenimientos.CampoDomicilio);
        public string ErrorLocalidad => Error(ValidadorMantenimientos.CampoLocalidad);
        public string ErrorProvincia => Error(ValidadorMantenimientos.CampoProvincia);
        public string ErrorCodPostal => Error(ValidadorMantenimientos.CampoCodPostal);
        public string ErrorTelefono => Error(ValidadorMantenimientos.CampoTelefono);
        public string ErrorAdministrador => Error(ValidadorMantenimientos.CampoAdministrador);

        protected override string Nodo => Nodos.Hotel;
        protected override string MensajeGuardado => "Hotel guardado.";
        protected override string MensajeEliminado => "Hotel eliminado.";
        protected override string PreguntaEliminar => $"¿Eliminar el hotel {Original?.nombre}?";

        /// <summary>Lee los administradores para el Picker: los activos y, al editar, el que ya tenia el hotel.</summary>
        internal override Task CargarAsync() => EjecutarAsync(async () =>
        {
            var actual = Original?.administrador_id;
            _opciones = (await LeerNodoAsync<Administrador>(Nodos.Administrador))
                .Where(a => a.is_active || a.administrador_id == actual)
                .OrderBy(a => a.nombre)
                .ToList();
            NombresAdministradores = _opciones.Select(a => a.is_active ? a.nombre : a.nombre + " (inactivo)").ToList();
            IndiceAdministrador = _opciones.FindIndex(a => a.administrador_id == actual);
            if (_opciones.Count == 0)
            {
                MensajeError = "Primero crea un administrador en Mantenimiento > Administradores.";
            }
        });

        protected override Hotel Construir() => new Hotel
        {
            idhotel = Original?.idhotel ?? 0,
            nombre = Limpiar(Nombre),
            descripcion = Limpiar(Descripcion),
            categoria = (byte)Categoria,
            domicilio = Limpiar(Domicilio),
            localidad = Limpiar(Localidad),
            provincia = Limpiar(Provincia),
            codpostal = Limpiar(CodPostal),
            telefono = Limpiar(Telefono),
            administrador_id = IndiceAdministrador >= 0 && IndiceAdministrador < _opciones.Count
                ? _opciones[IndiceAdministrador].administrador_id
                : 0,
        };

        protected override void AsignarIdNuevo(Hotel registro, IReadOnlyCollection<Hotel> existentes) =>
            registro.idhotel = GeneradorId.Siguiente(existentes.Select(h => h.idhotel));

        protected override async Task<Dictionary<string, string>> ValidarAsync(Hotel registro, IReadOnlyCollection<Hotel> otros)
        {
            var administradores = await LeerNodoAsync<Administrador>(Nodos.Administrador);
            var errores = ValidadorMantenimientos.ValidarHotel(registro, otros, administradores);

            // Si el hotel ya tenia un administrador que luego se desactivo, se puede seguir guardando sin cambiarlo.
            if (Original != null && registro.administrador_id == Original.administrador_id
                && administradores.Any(a => a.administrador_id == registro.administrador_id))
            {
                errores.Remove(ValidadorMantenimientos.CampoAdministrador);
            }

            return errores;
        }

        protected override async Task<string> MotivoNoEliminarAsync(Hotel registro) =>
            ReglasEliminacion.Hotel(registro,
                await LeerNodoAsync<TipoHabitacion>(Nodos.TipoHabitacion),
                await LeerNodoAsync<Reserva>(Nodos.Reserva));

        private static string Limpiar(string texto) => (texto ?? "").Trim();
    }
}
