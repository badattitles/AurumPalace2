using System.Collections.Generic;
using AurumPalace.Services;

namespace AurumPalace.ViewModels
{
    /// <summary>Una opcion del menu principal: texto, icono de Android y destino.</summary>
    public class OpcionMenu
    {
        public OpcionMenu(string texto, string icono, Seccion destino)
        {
            Texto = texto;
            Icono = icono;
            Destino = destino;
        }

        public string Texto { get; }
        public string Icono { get; }
        public Seccion Destino { get; }

        /// <summary>
        /// Arma el menu segun el rol (especificacion 3.3): Mantenimiento, Reportes y Respaldo solo para
        /// administradores; "Mis reservas" solo para clientes (D29; el administrador las ve en Mantenimiento).
        /// </summary>
        public static IReadOnlyList<OpcionMenu> Crear(bool esAdmin)
        {
            var opciones = new List<OpcionMenu> { new OpcionMenu("Inicio", "ic_home", Seccion.Inicio) };
            if (esAdmin)
            {
                opciones.Add(new OpcionMenu("Mantenimiento", "ic_settings", Seccion.Mantenimiento));
                opciones.Add(new OpcionMenu("Reportes", "ic_report", Seccion.Reportes));
                opciones.Add(new OpcionMenu("Respaldo", "ic_backup", Seccion.Respaldo));
            }
            else
            {
                opciones.Add(new OpcionMenu("Mis reservas", "ic_calendar", Seccion.MisReservas));
            }

            opciones.Add(new OpcionMenu("Integrantes", "ic_group", Seccion.Integrantes));
            opciones.Add(new OpcionMenu("Cerrar sesión", "ic_logout", Seccion.CerrarSesion));
            return opciones;
        }
    }
}
