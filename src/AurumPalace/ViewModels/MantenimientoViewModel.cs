using System.Collections.Generic;
using System.Threading.Tasks;
using AurumPalace.Services;

namespace AurumPalace.ViewModels
{
    /// <summary>Un mosaico del menu de Mantenimiento: texto, icono y a que mantenimiento lleva.</summary>
    public class OpcionMantenimiento
    {
        public OpcionMantenimiento(string texto, string icono, Mantenimiento destino)
        {
            Texto = texto;
            Icono = icono;
            Destino = destino;
        }

        public string Texto { get; }
        public string Icono { get; }
        public Mantenimiento Destino { get; }
    }

    /// <summary>
    /// Menu de Mantenimiento (solo administradores): los 6 CRUD del documento en mosaicos.
    /// Tocar uno abre su lista; Tipo de habitación y Reservas llegan en la Fase 4.
    /// </summary>
    public class MantenimientoViewModel : VistaModeloBase
    {
        private INavegacionService _navegacion;
        private OpcionMantenimiento _opcionSeleccionada;

        public MantenimientoViewModel() : this(null)
        {
        }

        public MantenimientoViewModel(INavegacionService navegacion)
        {
            _navegacion = navegacion;
            Titulo = "Mantenimiento";
        }

        public IReadOnlyList<OpcionMantenimiento> Opciones { get; } = new List<OpcionMantenimiento>
        {
            new OpcionMantenimiento("Usuarios", "ic_user", Mantenimiento.Usuarios),
            new OpcionMantenimiento("Administradores", "ic_admin", Mantenimiento.Administradores),
            new OpcionMantenimiento("Hoteles", "ic_hotel", Mantenimiento.Hoteles),
            new OpcionMantenimiento("Habitaciones", "ic_bed", Mantenimiento.Habitaciones),
            new OpcionMantenimiento("Tipo de habitación", "ic_door", Mantenimiento.TiposHabitacion),
            new OpcionMantenimiento("Reservas", "ic_calendar", Mantenimiento.Reservas),
        };

        /// <summary>La vista enlaza aqui el mosaico tocado: se abre su lista y la seleccion se limpia.</summary>
        public OpcionMantenimiento OpcionSeleccionada
        {
            get => _opcionSeleccionada;
            set
            {
                if (EstablecerPropiedad(ref _opcionSeleccionada, value) && value != null)
                {
                    _ = AbrirAsync(value);
                }
            }
        }

        internal async Task AbrirAsync(OpcionMantenimiento opcion)
        {
            await Servicio(ref _navegacion).AbrirMantenimientoAsync(opcion.Destino);
            OpcionSeleccionada = null;
        }
    }
}
