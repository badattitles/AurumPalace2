using System.Collections.Generic;

namespace AurumPalace.ViewModels
{
    /// <summary>
    /// Datos de la pantalla de muestra de diseno (punto de control PC3): las opciones de logo y los
    /// iconos de la app. La vista solo los pinta con Data Binding; la lista vive aqui para poder probarla.
    /// </summary>
    public class MuestraDisenoViewModel : VistaModeloBase
    {
        public MuestraDisenoViewModel()
        {
            Titulo = "Muestra de diseño";
        }

        /// <summary>Las tres opciones de logo para que el usuario elija una.</summary>
        public IReadOnlyList<ElementoMuestra> Logos { get; } = new[]
        {
            new ElementoMuestra("logo_opcion_a", "A · Corona"),
            new ElementoMuestra("logo_opcion_b", "B · Escudo AP"),
            new ElementoMuestra("logo_opcion_c", "C · Palacio"),
        };

        /// <summary>Iconos del menu y de los mantenimientos.</summary>
        public IReadOnlyList<ElementoMuestra> Iconos { get; } = new[]
        {
            new ElementoMuestra("ic_home", "Inicio"),
            new ElementoMuestra("ic_hotel", "Hoteles"),
            new ElementoMuestra("ic_door", "Habitaciones"),
            new ElementoMuestra("ic_bed", "Tipo habitación"),
            new ElementoMuestra("ic_calendar", "Reservas"),
            new ElementoMuestra("ic_user", "Usuarios"),
            new ElementoMuestra("ic_admin", "Administradores"),
            new ElementoMuestra("ic_report", "Reportes"),
            new ElementoMuestra("ic_backup", "Respaldo"),
            new ElementoMuestra("ic_settings", "Ajustes"),
            new ElementoMuestra("ic_logout", "Salir"),
        };
    }
}
