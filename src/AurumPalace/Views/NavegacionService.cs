using System.Threading.Tasks;
using AurumPalace.Services;
using AurumPalace.ViewModels;
using Xamarin.Forms;

namespace AurumPalace.Views
{
    /// <summary>
    /// Implementa INavegacionService. Vive junto a las vistas porque es la unica clase que crea paginas:
    /// los ViewModels solo dicen a donde ir. Cambia Application.MainPage (bienvenida, acceso, menu) y,
    /// dentro del menu, el panel de detalle del FlyoutPage. Las listas y formularios de mantenimiento
    /// se apilan dentro de ese panel (PushAsync), asi la flecha de "atras" vuelve a la pantalla anterior.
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

        public Task AbrirMantenimientoAsync(Mantenimiento mantenimiento) => Apilar(CrearLista(mantenimiento));

        public Task AbrirFormularioAsync(object formulario) => Apilar(CrearFormulario(formulario));

        public Task VolverAsync()
        {
            var navegacion = Detalle;
            return navegacion != null && navegacion.NavigationStack.Count > 1 ? navegacion.PopAsync() : Task.CompletedTask;
        }

        /// <summary>Navegacion del panel de detalle del menu (null si el menu no esta abierto).</summary>
        private static INavigation Detalle => (Application.Current.MainPage as FlyoutPage)?.Detail?.Navigation;

        private static Task Apilar(Page pagina) =>
            pagina == null ? Task.CompletedTask : Detalle?.PushAsync(pagina) ?? Task.CompletedTask;

        /// <summary>Pagina de cada seccion. Las de fases futuras usan PendientePage por ahora.</summary>
        private static Page CrearPagina(Seccion seccion)
        {
            switch (seccion)
            {
                case Seccion.Mantenimiento:
                    return new MantenimientoPage();
                case Seccion.MisReservas:
                    return Lista(new ReservasViewModel(soloMias: true));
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

        /// <summary>Una sola pagina de lista sirve para todos: cambia solo su ViewModel.</summary>
        private static Page CrearLista(Mantenimiento mantenimiento)
        {
            switch (mantenimiento)
            {
                case Mantenimiento.Usuarios:
                    return Lista(new UsuariosViewModel());
                case Mantenimiento.Administradores:
                    return Lista(new AdministradoresViewModel());
                case Mantenimiento.Hoteles:
                    return Lista(new HotelesViewModel());
                case Mantenimiento.Habitaciones:
                    return Lista(new HabitacionesViewModel());
                case Mantenimiento.TiposHabitacion:
                    return Lista(new TiposHabitacionViewModel());
                default:
                    return Lista(new ReservasViewModel(soloMias: false));
            }
        }

        /// <summary>Cada formulario tiene su pagina (sus campos son distintos); recibe el ViewModel ya armado.</summary>
        private static Page CrearFormulario(object formulario)
        {
            switch (formulario)
            {
                case UsuarioFormularioViewModel usuario:
                    return new UsuarioFormularioPage { BindingContext = usuario };
                case AdministradorFormularioViewModel administrador:
                    return new AdministradorFormularioPage { BindingContext = administrador };
                case HotelFormularioViewModel hotel:
                    return new HotelFormularioPage { BindingContext = hotel };
                case TipoHabitacionFormularioViewModel tipo:
                    return new TipoHabitacionFormularioPage { BindingContext = tipo };
                case ReservaFormularioViewModel reserva:
                    return new ReservaFormularioPage { BindingContext = reserva };
                case HabitacionFormularioViewModel habitacion:
                    return new HabitacionFormularioPage { BindingContext = habitacion };
                default:
                    return null;
            }
        }

        private static Page Lista(ListaMantenimientoViewModel lista) => new ListaMantenimientoPage { BindingContext = lista };

        private static Page Pendiente(string titulo, string icono, int fase) =>
            new PendientePage { BindingContext = new PendienteViewModel(titulo, icono, fase) };
    }
}
