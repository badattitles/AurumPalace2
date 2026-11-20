using System.Threading.Tasks;

namespace AurumPalace.Services
{
    /// <summary>
    /// Cambia de pantalla. Los ViewModels lo usan por comandos y nunca crean paginas: asi no dependen
    /// de las vistas y se pueden probar con una navegacion falsa.
    /// </summary>
    public interface INavegacionService
    {
        /// <summary>Abre LoginRegisterPage como pantalla principal.</summary>
        void IrALogin();

        /// <summary>Abre el menu principal (FlyoutPage) despues de iniciar sesion.</summary>
        void IrAlMenu();

        /// <summary>Muestra una seccion del menu en el panel de detalle.</summary>
        void MostrarSeccion(Seccion seccion);

        /// <summary>Abre la lista de un mantenimiento, encima del menu de Mantenimiento.</summary>
        Task AbrirMantenimientoAsync(Mantenimiento mantenimiento);

        /// <summary>
        /// Abre el formulario que corresponde al ViewModel recibido (nuevo o edicion). Recibe el ViewModel
        /// ya preparado; la navegacion solo elige la pagina que lo muestra.
        /// </summary>
        Task AbrirFormularioAsync(object formulario);

        /// <summary>Vuelve a la pantalla anterior (por ejemplo, del formulario a la lista).</summary>
        Task VolverAsync();
    }
}
