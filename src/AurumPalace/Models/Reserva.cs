using System;
using Newtonsoft.Json;

namespace AurumPalace.Models
{
    /// <summary>
    /// Nodo "reserva". "ocupacion" = personas por habitacion; "cantidad" = habitaciones reservadas
    /// (decision D21, por confirmar con el profesor). hotel_id + habitacion_id apuntan a un TipoHabitacion
    /// y cliente_id apunta a usuario.idusuario. El precio lo calcula la app.
    /// </summary>
    public class Reserva : IEntidadFirebase
    {
        public long idreserva { get; set; }
        public DateTime fechainicio { get; set; }
        public DateTime fechafin { get; set; }
        public decimal precio { get; set; }
        public byte ocupacion { get; set; }
        public string nombretomador { get; set; }
        public int cantidad { get; set; }
        public long cliente_id { get; set; }
        public long hotel_id { get; set; }
        public long habitacion_id { get; set; }

        [JsonIgnore]
        public string ClaveFirebase => idreserva.ToString();

        /// <summary>Clave del TipoHabitacion al que pertenece esta reserva.</summary>
        [JsonIgnore]
        public string ClaveTipoHabitacion => TipoHabitacion.CrearClave(hotel_id, habitacion_id);
    }
}
