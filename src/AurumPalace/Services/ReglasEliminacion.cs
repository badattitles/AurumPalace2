using System.Collections.Generic;
using System.Linq;
using AurumPalace.Models;

namespace AurumPalace.Services
{
    /// <summary>
    /// Cuando NO se puede eliminar un registro (especificacion 5, punto 5): si otros registros dependen de el,
    /// borrarlo dejaria datos huerfanos. Cada metodo devuelve el motivo en espanol, o null si se puede borrar.
    /// </summary>
    public static class ReglasEliminacion
    {
        /// <summary>Un administrador asignado a algun hotel no se borra: se sugiere desactivarlo.</summary>
        public static string Administrador(Administrador a, IEnumerable<Hotel> hoteles)
        {
            var asignados = hoteles.Count(h => h.administrador_id == a.administrador_id);
            return asignados == 0
                ? null
                : $"No se puede eliminar: administra {Hoteles(asignados)}. Puedes desactivarlo.";
        }

        /// <summary>Un hotel con tipos de habitacion o reservas no se borra.</summary>
        public static string Hotel(Hotel h, IEnumerable<TipoHabitacion> tipos, IEnumerable<Reserva> reservas)
        {
            if (tipos.Any(t => t.hotel_id == h.idhotel))
            {
                return "No se puede eliminar: el hotel tiene tipos de habitación.";
            }

            return reservas.Any(r => r.hotel_id == h.idhotel)
                ? "No se puede eliminar: el hotel tiene reservas."
                : null;
        }

        /// <summary>Una habitacion usada en algun tipo de habitacion o reserva no se borra.</summary>
        public static string Habitacion(Habitacion h, IEnumerable<TipoHabitacion> tipos, IEnumerable<Reserva> reservas)
        {
            if (tipos.Any(t => t.habitacion_id == h.idhabitacion))
            {
                return "No se puede eliminar: la habitación está asignada a un hotel (tipo de habitación).";
            }

            return reservas.Any(r => r.habitacion_id == h.idhabitacion)
                ? "No se puede eliminar: la habitación tiene reservas."
                : null;
        }

        /// <summary>Un tipo de habitacion con reservas no se borra (las reservas apuntan a su par hotel + habitacion).</summary>
        public static string TipoHabitacion(TipoHabitacion t, IEnumerable<Reserva> reservas) =>
            reservas.Any(r => r.hotel_id == t.hotel_id && r.habitacion_id == t.habitacion_id)
                ? "No se puede eliminar: este tipo de habitación tiene reservas."
                : null;

        /// <summary>Nadie se borra a si mismo, ni se borra un usuario que tiene reservas.</summary>
        public static string Usuario(Usuario u, string uidActual, IEnumerable<Reserva> reservas)
        {
            if (u.IdFirebase != null && u.IdFirebase == uidActual)
            {
                return "No puedes eliminar tu propia cuenta.";
            }

            return reservas.Any(r => r.cliente_id == u.idusuario)
                ? "No se puede eliminar: el usuario tiene reservas. Puedes desactivarlo."
                : null;
        }

        private static string Hoteles(int cantidad) => cantidad == 1 ? "1 hotel" : $"{cantidad} hoteles";
    }
}
