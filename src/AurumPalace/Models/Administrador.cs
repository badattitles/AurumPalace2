using Newtonsoft.Json;

namespace AurumPalace.Models
{
    /// <summary>
    /// Nodo "administrador": personas que dirigen hoteles (un hotel apunta a su administrador).
    /// No es lo mismo que usuario.is_admin, que es el permiso dentro de la app (decision D21).
    /// </summary>
    public class Administrador : IEntidadFirebase
    {
        public long administrador_id { get; set; }
        public string nombre { get; set; }
        public bool is_active { get; set; } = true;

        [JsonIgnore]
        public string ClaveFirebase => administrador_id.ToString();
    }
}
