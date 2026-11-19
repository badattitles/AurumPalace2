namespace AurumPalace.ViewModels
{
    /// <summary>
    /// ViewModel de la pantalla de bienvenida (StartPage). En la Fase 0 solo informa el estado de la base;
    /// en la Fase 2 tendra el comando que lleva a LoginRegisterPage al terminar la animacion de entrada.
    /// </summary>
    public class StartViewModel : VistaModeloBase
    {
        private string _estado;

        public StartViewModel()
        {
            Titulo = "Bienvenida";
            Estado = "Fase 0 · Base Xamarin.Forms lista";
        }

        /// <summary>Texto de estado que se muestra bajo la marca.</summary>
        public string Estado
        {
            get => _estado;
            set => EstablecerPropiedad(ref _estado, value);
        }
    }
}
