namespace AurumPalace.Models
{
    /// <summary>
    /// Nombres de la base y de los 6 nodos de Firebase, exactamente como los define el documento del profesor.
    /// Se escriben una sola vez aqui para no repetir textos en los servicios y evitar errores de tipeo.
    /// </summary>
    public static class Nodos
    {
        /// <summary>Nodo raiz: la "base de datos" ReservasHotel dentro de Realtime Database.</summary>
        public const string Raiz = "ReservasHotel";

        public const string Usuario = "usuario";
        public const string Administrador = "administrador";
        public const string Hotel = "hotel";
        public const string Habitacion = "habitacion";
        public const string TipoHabitacion = "TipoHabitacion";
        public const string Reserva = "reserva";
    }
}
