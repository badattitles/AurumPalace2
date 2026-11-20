using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AurumPalace.Models;
using AurumPalace.Services;

namespace AurumPalace.ViewModels
{
    /// <summary>
    /// Lista del nodo "habitacion": los tipos genericos (Sencilla, Doble, Suite...) que comparten los hoteles.
    /// </summary>
    public class HabitacionesViewModel : ListaMantenimientoViewModel<Habitacion>
    {
        public HabitacionesViewModel() : this(null, null, null)
        {
        }

        public HabitacionesViewModel(IBaseDatosService baseDatos, INavegacionService navegacion, IDialogoService dialogo)
            : base(baseDatos, navegacion, dialogo)
        {
            Titulo = "Habitaciones";
        }

        public override string Icono => "ic_bed";
        public override string TextoVacio => "No hay habitaciones todavía. Toca «+ Agregar».";
        public override string Ayuda => "Tipos generales (Sencilla, Doble, Suite...). El precio por hotel va en Tipo de habitación.";
        protected override string Nodo => Nodos.Habitacion;

        protected override IEnumerable<Habitacion> Ordenar(IEnumerable<Habitacion> registros) =>
            registros.OrderBy(h => h.capacidad).ThenBy(h => h.nombre);

        protected override FilaMantenimiento CrearFila(Habitacion h) =>
            new FilaMantenimiento(h.nombre, "Hasta " + Formato.Cantidad(h.capacidad, "persona", "personas"), null, h);

        protected override object CrearFormulario(Habitacion h) =>
            new HabitacionFormularioViewModel(h, BaseDatos, Navegacion, Dialogo);
    }

    /// <summary>Formulario de una habitacion: nombre unico y capacidad de 1 a 10 personas (Stepper).</summary>
    public class HabitacionFormularioViewModel : FormularioMantenimientoViewModel<Habitacion>
    {
        /// <summary>Capacidad con la que empieza una habitacion nueva.</summary>
        public const int CapacidadInicial = 2;

        private string _nombre;
        private double _capacidad = CapacidadInicial;

        public HabitacionFormularioViewModel(Habitacion original, IBaseDatosService baseDatos, INavegacionService navegacion, IDialogoService dialogo)
            : base(original, baseDatos, navegacion, dialogo)
        {
            Titulo = EsNuevo ? "Nueva habitación" : "Editar habitación";
            if (original != null)
            {
                _nombre = original.nombre;
                _capacidad = original.capacidad;
            }
        }

        public string Nombre
        {
            get => _nombre;
            set => EstablecerPropiedad(ref _nombre, value);
        }

        /// <summary>Es double porque el Stepper trabaja con double.</summary>
        public double Capacidad
        {
            get => _capacidad;
            set
            {
                if (EstablecerPropiedad(ref _capacidad, value))
                {
                    NotificarCambio(nameof(TextoCapacidad));
                }
            }
        }

        public string TextoCapacidad => "Hasta " + Formato.Cantidad((int)Capacidad, "persona", "personas");
        public double CapacidadMinima => ValidadorMantenimientos.CapacidadMinima;
        public double CapacidadMaxima => ValidadorMantenimientos.CapacidadMaxima;

        public string ErrorNombre => Error(ValidadorMantenimientos.CampoNombre);
        public string ErrorCapacidad => Error(ValidadorMantenimientos.CampoCapacidad);

        protected override string Nodo => Nodos.Habitacion;
        protected override string MensajeGuardado => "Habitación guardada.";
        protected override string MensajeEliminado => "Habitación eliminada.";
        protected override string PreguntaEliminar => $"¿Eliminar la habitación {Original?.nombre}?";

        protected override Habitacion Construir() => new Habitacion
        {
            idhabitacion = Original?.idhabitacion ?? 0,
            nombre = (Nombre ?? "").Trim(),
            capacidad = (byte)Capacidad,
        };

        protected override void AsignarIdNuevo(Habitacion registro, IReadOnlyCollection<Habitacion> existentes) =>
            registro.idhabitacion = GeneradorId.Siguiente(existentes.Select(h => h.idhabitacion));

        protected override Task<Dictionary<string, string>> ValidarAsync(Habitacion registro, IReadOnlyCollection<Habitacion> otros) =>
            Task.FromResult(ValidadorMantenimientos.ValidarHabitacion(registro, otros));

        protected override async Task<string> MotivoNoEliminarAsync(Habitacion registro) =>
            ReglasEliminacion.Habitacion(registro,
                await LeerNodoAsync<TipoHabitacion>(Nodos.TipoHabitacion),
                await LeerNodoAsync<Reserva>(Nodos.Reserva));
    }
}
