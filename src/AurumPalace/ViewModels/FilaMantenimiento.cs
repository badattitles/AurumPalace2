namespace AurumPalace.ViewModels
{
    /// <summary>
    /// Una fila de la lista de un mantenimiento: lo que se ve (titulo, detalle y una etiqueta opcional,
    /// como "Inactivo") y el registro de Firebase que representa. Asi una sola pagina de lista sirve para
    /// todos los mantenimientos: cada ViewModel decide que texto mostrar.
    /// </summary>
    public class FilaMantenimiento
    {
        public FilaMantenimiento(string titulo, string detalle, string etiqueta, object entidad)
        {
            Titulo = titulo;
            Detalle = detalle;
            Etiqueta = etiqueta;
            Entidad = entidad;
        }

        public string Titulo { get; }
        public string Detalle { get; }

        /// <summary>Marca corta a la derecha (por ejemplo "Inactivo" o "Admin"); null = sin marca.</summary>
        public string Etiqueta { get; }

        /// <summary>El registro (Hotel, Habitacion...) que se abre al tocar la fila.</summary>
        public object Entidad { get; }
    }
}
