using System.Collections.Generic;
using System.Threading.Tasks;
using AurumPalace.Services;

namespace AurumPalace.ViewModels
{
    /// <summary>
    /// ViewModel del panel lateral del menu (FlyoutPage). Muestra quien entro, su rol y las opciones
    /// que le tocan. Al elegir una opcion pide a la navegacion que la muestre; "Cerrar sesión" pregunta antes.
    /// </summary>
    public class MenuPrincipalViewModel : VistaModeloBase
    {
        private ISesionService _sesion;
        private IAccesoService _acceso;
        private INavegacionService _navegacion;
        private IDialogoService _dialogo;
        private OpcionMenu _opcionSeleccionada;

        public MenuPrincipalViewModel() : this(null, null, null, null)
        {
        }

        public MenuPrincipalViewModel(ISesionService sesion, IAccesoService acceso, INavegacionService navegacion, IDialogoService dialogo)
        {
            _sesion = sesion;
            _acceso = acceso;
            _navegacion = navegacion;
            _dialogo = dialogo;
            Titulo = "Menú";

            var usuario = Servicio(ref _sesion).Usuario;
            NombreUsuario = usuario?.NombreCompleto;
            Rol = Servicio(ref _sesion).EsAdmin ? "Administrador" : "Cliente";
            Opciones = OpcionMenu.Crear(Servicio(ref _sesion).EsAdmin);
        }

        public string NombreUsuario { get; }
        public string Rol { get; }
        public IReadOnlyList<OpcionMenu> Opciones { get; }

        /// <summary>La vista enlaza aqui la opcion tocada; al asignarla se navega y la seleccion se limpia.</summary>
        public OpcionMenu OpcionSeleccionada
        {
            get => _opcionSeleccionada;
            set
            {
                if (EstablecerPropiedad(ref _opcionSeleccionada, value) && value != null)
                {
                    _ = ElegirAsync(value);
                }
            }
        }

        internal async Task ElegirAsync(OpcionMenu opcion)
        {
            if (opcion.Destino == Seccion.CerrarSesion)
            {
                var salir = await Servicio(ref _dialogo).ConfirmarAsync(
                    "Cerrar sesión", "¿Seguro que quieres salir?", "Salir", "Cancelar");
                if (salir)
                {
                    Servicio(ref _acceso).CerrarSesion();
                    Servicio(ref _navegacion).IrALogin();
                    return;
                }
            }
            else
            {
                Servicio(ref _navegacion).MostrarSeccion(opcion.Destino);
            }

            OpcionSeleccionada = null;
        }
    }
}
