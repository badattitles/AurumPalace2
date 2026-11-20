using AurumPalace.Services;
using AurumPalace.ViewModels;
using Xamarin.Forms;

namespace AurumPalace.Views
{
    /// <summary>
    /// Implementa INavegacionService. Vive junto a las vistas porque es la unica clase que crea paginas:
    /// los ViewModels solo dicen a donde ir. Cambia Application.MainPage (bienvenida, acceso, menu) y,
    /// dentro del menu, el panel de detalle del FlyoutPage.
    /// </summary>
    public class NavegacionService : INavegacionService
    {
        public void IrALogin() => Application.Current.MainPage = new LoginRegisterPage();

        public void IrAlMenu() => Application.Current.MainPage = new MenuPrincipalPage();

        public void MostrarSeccion(Seccion seccion)
        {
            if (!(Application.Current.MainPage is FlyoutPage menu))
            {
                return;
            }

            menu.Detail = new NavigationPage(CrearPagina(seccion));
            menu.IsPresented = false;
        }

        /// <summary>Pagina de cada seccion. Las de fases futuras usan PendientePage por ahora.</summary>
        private static Page CrearPagina(Seccion seccion)
        {
            switch (seccion)
            {
                case Seccion.Mantenimiento:
                    return Pendiente("Mantenimiento", "ic_settings", 3);
                case Seccion.MisReservas:
                    return Pendiente("Mis reservas", "ic_calendar", 4);
                case Seccion.Reportes:
                    return Pendiente("Reportes", "ic_report", 5);
                case Seccion.Respaldo:
                    return Pendiente("Respaldo", "ic_backup", 5);
                case Seccion.Integrantes:
                    return Pendiente("Integrantes", "ic_group", 5);
                default:
                    return new InicioPage();
            }
        }

        private static Page Pendiente(string titulo, string icono, int fase) =>
            new PendientePage { BindingContext = new PendienteViewModel(titulo, icono, fase) };
    }
}
