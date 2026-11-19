using Xamarin.Forms;

namespace AurumPalace.Views
{
    /// <summary>
    /// Pantalla de bienvenida. Por la regla MVVM del documento, aqui solo se carga el XAML:
    /// los datos vienen de StartViewModel y las animaciones iran en Behaviors.
    /// </summary>
    public partial class StartPage : ContentPage
    {
        public StartPage()
        {
            InitializeComponent();
        }
    }
}
