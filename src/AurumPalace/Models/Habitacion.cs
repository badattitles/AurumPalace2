using Newtonsoft.Json;

namespace AurumPalace.Models
{
    /// <summary>
    /// Nodo "habitacion": tipo generico de habitacion (Sencilla, Doble, Suite...) compartido por los hoteles.
    /// "capacidad" es el maximo de personas.
    /// </summary>
    public class Habitacion : IEntidadFirebase
    {
        public long idhabitacion { get; set; }
        public string nombre { get; set; }
        public byte capacidad { get; set; }

        [JsonIgnore]
        public string ClaveFirebase => idhabitacion.ToString();
    }
}
