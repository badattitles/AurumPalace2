namespace AurumPalace.ViewModels
{
    /// <summary>
    /// Pantalla provisional para las secciones del menu que se construyen en fases siguientes.
    /// Asi el menu ya navega de verdad y cada fase solo reemplaza esta pantalla por la real.
    /// </summary>
    public class PendienteViewModel : VistaModeloBase
    {
        public PendienteViewModel(string titulo, string icono, int fase)
        {
            Titulo = titulo;
            Icono = icono;
            Mensaje = $"Esta sección llega en la Fase {fase}.";
        }

        public string Icono { get; }
        public string Mensaje { get; }
    }
}
