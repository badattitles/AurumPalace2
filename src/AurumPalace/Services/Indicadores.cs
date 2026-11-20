using System;
using System.Collections.Generic;
using System.Linq;
using AurumPalace.Models;

namespace AurumPalace.Services
{
    /// <summary>
    /// Los 3 numeros de la pantalla Inicio (especificacion 3.3), calculados sin tocar Firebase:
    /// - Hoteles activos: hoteles que ya tienen al menos un tipo de habitacion, es decir, que pueden recibir
    ///   reservas (el nodo hotel no tiene un campo "activo"; ver D36).
    /// - Reservas vigentes: las que aun no terminan (en curso o proximas): salida despues de hoy.
    /// - Llegadas de hoy: reservas cuya entrada es hoy.
    /// </summary>
    public class Indicadores
    {
        public int HotelesActivos { get; set; }
        public int ReservasVigentes { get; set; }
        public int LlegadasHoy { get; set; }

        /// <summary>
        /// Calcula los indicadores. Si clienteId tiene valor (un cliente en Inicio), las reservas se limitan a
        /// las suyas; el administrador ve las de todos.
        /// </summary>
        public static Indicadores Calcular(IEnumerable<Hotel> hoteles, IEnumerable<TipoHabitacion> tipos,
            IEnumerable<Reserva> reservas, DateTime hoy, long? clienteId = null)
        {
            var conTipos = new HashSet<long>((tipos ?? Enumerable.Empty<TipoHabitacion>()).Select(t => t.hotel_id));
            var dia = hoy.Date;
            var lista = (reservas ?? Enumerable.Empty<Reserva>())
                .Where(r => clienteId == null || r.cliente_id == clienteId)
                .ToList();

            return new Indicadores
            {
                HotelesActivos = (hoteles ?? Enumerable.Empty<Hotel>()).Count(h => conTipos.Contains(h.idhotel)),
                ReservasVigentes = lista.Count(r => r.fechafin.Date > dia),
                LlegadasHoy = lista.Count(r => r.fechainicio.Date == dia),
            };
        }
    }
}
