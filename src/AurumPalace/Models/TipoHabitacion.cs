using Newtonsoft.Json;

namespace AurumPalace.Models
{
    /// <summary>
    /// Nodo "TipoHabitacion": asocia un hotel con una habitacion, con su precio por noche y cuantas
    /// habitaciones de ese tipo tiene el hotel. Su clave es compuesta (hotel_id + habitacion_id),
    /// como pide el documento; en Firebase se escribe "hotel_habitacion", por ejemplo "3_5".
    /// </summary>
    public class TipoHabitacion : IEntidadFirebase
    {
        public long hotel_id { get; set; }
        public long habitacion_id { get; set; }
        public string descripcion { get; set; }
        public decimal precio { get; set; }
        public byte numhabitaciones { get; set; }

        /// <summary>Arma la clave compuesta de un par hotel + habitacion.</summary>
        public static string CrearClave(long hotelId, long habitacionId) => $"{hotelId}_{habitacionId}";

        [JsonIgnore]
        public string ClaveFirebase => CrearClave(hotel_id, habitacion_id);
    }
}
