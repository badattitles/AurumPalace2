using Newtonsoft.Json;

namespace AurumPalace.Models
{
    /// <summary>
    /// Nodo "hotel": cada hotel del sistema (es multihotel). "categoria" son las estrellas (1 a 5)
    /// y "administrador_id" apunta al nodo administrador.
    /// </summary>
    public class Hotel : IEntidadFirebase
    {
        public long idhotel { get; set; }
        public string nombre { get; set; }
        public string descripcion { get; set; }
        public byte categoria { get; set; }
        public string domicilio { get; set; }
        public string localidad { get; set; }
        public string provincia { get; set; }
        public string codpostal { get; set; }
        public string telefono { get; set; }
        public long administrador_id { get; set; }

        [JsonIgnore]
        public string ClaveFirebase => idhotel.ToString();
    }
}
