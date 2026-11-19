using AurumPalace.Resources;
using AurumPalace.Views;
using Xamarin.Forms;

namespace AurumPalace
{
    /// <summary>
    /// Punto de arranque de la app (como Program.cs en otros proyectos). No es una vista ni tiene XAML:
    /// primero carga el tema de marca y luego abre la primera pantalla. El orden importa: las paginas
    /// buscan sus estilos al crearse, asi que el tema debe existir antes.
    /// Aqui tambien se registraran los servicios (Firebase, sesion, navegacion) en la Fase 1.
    /// </summary>
    public class App : Application
    {
        public App()
        {
            Resources.MergedDictionaries.Add(new Tema());
            MainPage = new StartPage();
        }
    }
}
