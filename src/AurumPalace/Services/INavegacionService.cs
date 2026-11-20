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
    }
}
