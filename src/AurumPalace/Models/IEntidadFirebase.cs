namespace AurumPalace.Models
{
    /// <summary>
    /// Toda entidad que se guarda en Firebase sabe cual es su clave dentro del nodo
    /// (por ejemplo "3" para el hotel 3, o "3_5" para el TipoHabitacion del hotel 3 y la habitacion 5).
    /// Asi un mismo servicio puede guardar y borrar cualquier entidad.
    /// </summary>
    public interface IEntidadFirebase
    {
        /// <summary>Clave del registro dentro de su nodo. No se guarda como campo.</summary>
        string ClaveFirebase { get; }
    }
}
