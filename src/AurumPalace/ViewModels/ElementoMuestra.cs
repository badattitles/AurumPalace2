namespace AurumPalace.ViewModels
{
    /// <summary>
    /// Un elemento de la pantalla de muestra de diseno: el nombre del recurso de imagen de Android
    /// (por ejemplo "ic_hotel") y para que se usara en la app.
    /// </summary>
    public class ElementoMuestra
    {
        public ElementoMuestra(string recurso, string uso)
        {
            Recurso = recurso;
            Uso = uso;
        }

        /// <summary>Nombre del dibujo en Resources/drawable del proyecto Android, sin extension.</summary>
        public string Recurso { get; }

        /// <summary>Texto corto que explica donde aparece.</summary>
        public string Uso { get; }
    }
}
