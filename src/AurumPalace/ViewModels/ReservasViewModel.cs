using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AurumPalace.Models;
using AurumPalace.Services;

namespace AurumPalace.ViewModels
{
    /// <summary>
    /// Lista del nodo "reserva". Sirve para dos pantallas (D29):
    /// - Mantenimiento > Reservas (administrador): todas las reservas; tocar una la abre para editar o eliminar.
    /// - Mis reservas (cliente): solo las suyas (cliente_id = su idusuario); puede crear, pero no cambiarlas.
    /// </summary>
    public class ReservasViewModel : ListaMantenimientoViewModel<Reserva>
    {
        private readonly Func<DateTime> _ahora;
        private ISesionService _sesion;
        private Dictionary<long, string> _hoteles = new Dictionary<long, string>();
        private Dictionary<long, string> _habitaciones = new Dictionary<long, string>();

        public ReservasViewModel() : this(false)
        {
        }

        /// <summary>Constructor de la app: soloMias = true para la pantalla "Mis reservas".</summary>
        public ReservasViewModel(bool soloMias) : this(null, null, null, null, soloMias)
        {
        }

        public ReservasViewModel(IBaseDatosService baseDatos, INavegacionService navegacion, IDialogoService dialogo,
            ISesionService sesion, bool soloMias, Func<DateTime> ahora = null)
            : base(baseDatos, navegacion, dialogo)
        {
            _sesion = sesion;
            _ahora = ahora ?? (() => DateTime.Now);
            SoloMias = soloMias;
            Titulo = soloMias ? "Mis reservas" : "Reservas";
        }

        /// <summary>True en "Mis reservas" (cliente).</summary>
        public bool SoloMias { get; }

        public override string Icono => "ic_calendar";
        public override bool PuedeEditar => !SoloMias;

        public override string Ayuda => SoloMias
            ? "Aquí ves tus reservas. Para cambiar o cancelar una, habla con la administración del hotel."
            : "Todas las reservas, de la más reciente a la más antigua.";

        public override string TextoVacio => SoloMias
            ? "Aún no tienes reservas. Toca «+ Agregar» para reservar."
            : "No hay reservas todavía. Primero crea los tipos de habitación; luego toca «+ Agregar».";

        protected override string Nodo => Nodos.Reserva;

        private ISesionService Sesion => Servicio(ref _sesion);

        protected override async Task CargarRelacionadosAsync()
        {
            _hoteles = (await LeerNodoAsync<Hotel>(Nodos.Hotel)).GroupBy(h => h.idhotel).ToDictionary(g => g.Key, g => g.First().nombre);
            _habitaciones = (await LeerNodoAsync<Habitacion>(Nodos.Habitacion)).GroupBy(h => h.idhabitacion).ToDictionary(g => g.Key, g => g.First().nombre);
        }

        /// <summary>Historial: la entrada mas reciente primero. En "Mis reservas" solo las del cliente.</summary>
        protected override IEnumerable<Reserva> Ordenar(IEnumerable<Reserva> registros)
        {
            var miId = Sesion?.Usuario?.idusuario ?? -1;
            return registros
                .Where(r => !SoloMias || r.cliente_id == miId)
                .OrderByDescending(r => r.fechainicio)
                .ThenByDescending(r => r.idreserva);
        }

        protected override FilaMantenimiento CrearFila(Reserva r)
        {
            var hotel = _hoteles.TryGetValue(r.hotel_id, out var h) ? h : "Hotel " + r.hotel_id;
            var habitacion = _habitaciones.TryGetValue(r.habitacion_id, out var hab) ? hab : "Habitación " + r.habitacion_id;
            var noches = ReglasReserva.Noches(r.fechainicio, r.fechafin);
            var detalle = $"{hotel} · {habitacion} · {Formato.Cantidad(r.cantidad, "habitación", "habitaciones")} · " +
                          $"{Formato.Cantidad(r.ocupacion, "persona", "personas")} c/u\n" +
                          $"{Formato.Fecha(r.fechainicio)} → {Formato.Fecha(r.fechafin)} · {Formato.Cantidad(noches, "noche", "noches")} · {Formato.Moneda(r.precio)}";
            return new FilaMantenimiento($"#{r.idreserva} · {r.nombretomador}", detalle, Estado(r), r);
        }

        protected override object CrearFormulario(Reserva r) =>
            new ReservaFormularioViewModel(r, BaseDatos, Navegacion, Dialogo, Sesion, SoloMias, _ahora);

        /// <summary>Etiqueta segun la fecha de hoy: Próxima, En curso o Terminada.</summary>
        private string Estado(Reserva r)
        {
            var hoy = _ahora().Date;
            if (r.fechafin.Date <= hoy)
            {
                return "Terminada";
            }

            return r.fechainicio.Date <= hoy ? "En curso" : "Próxima";
        }
    }
}
