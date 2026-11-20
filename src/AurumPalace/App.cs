using System;
using System.Net.Http;
using AurumPalace.Configuracion;
using AurumPalace.Models;
using AurumPalace.Resources;
using AurumPalace.Services;
using AurumPalace.Views;
using Xamarin.Forms;

namespace AurumPalace
{
    /// <summary>
    /// Punto de arranque de la app (como Program.cs en otros proyectos). No es una vista ni tiene XAML.
    /// En orden: registra los servicios, carga el tema de marca y abre la primera pantalla.
    /// El orden importa: las paginas buscan sus estilos y servicios al crearse.
    /// </summary>
    public class App : Application
    {
        /// <summary>Tiempo maximo de espera para cualquier llamada a Firebase.</summary>
        private static readonly TimeSpan TiempoMaximoFirebase = TimeSpan.FromSeconds(30);

        public App()
        {
            RegistrarServicios();
            Resources.MergedDictionaries.Add(new Tema());
            MainPage = new StartPage();
        }

        /// <summary>
        /// Crea una sola instancia de cada servicio y la registra en el DependencyService de Xamarin.Forms.
        /// Los ViewModels los piden por su interfaz; asi nadie depende de variables estaticas sueltas
        /// y las pruebas pueden pasar servicios falsos por el constructor.
        /// </summary>
        private static void RegistrarServicios()
        {
            var http = new HttpClient { Timeout = TiempoMaximoFirebase };
            var opciones = new FirebaseOpciones(Secrets.ApiKey, Secrets.DatabaseUrl, Nodos.Raiz);
            var sesion = new SesionService();
            var auth = new FirebaseAuthService(http, opciones);
            var baseDatos = new FirebaseDbService(http, opciones, sesion, auth);

            DependencyService.RegisterSingleton<ISesionService>(sesion);
            DependencyService.RegisterSingleton<IAuthService>(auth);
            DependencyService.RegisterSingleton<IBaseDatosService>(baseDatos);
            DependencyService.RegisterSingleton<IAccesoService>(new AccesoService(auth, baseDatos, sesion));
            DependencyService.RegisterSingleton<IPreferenciasService>(new PreferenciasService());
            DependencyService.RegisterSingleton<INavegacionService>(new NavegacionService());
            DependencyService.RegisterSingleton<IDialogoService>(new DialogoService());
            DependencyService.RegisterSingleton<IArchivoService>(new ArchivoService());
        }
    }
}
