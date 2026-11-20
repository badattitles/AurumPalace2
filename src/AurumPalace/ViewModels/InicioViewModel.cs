using System;
using AurumPalace.Services;

namespace AurumPalace.ViewModels
{
    /// <summary>
    /// ViewModel de la pantalla Inicio: saludo segun la hora y el rol. Los indicadores
    /// (hoteles activos, reservas vigentes, llegadas de hoy) se agregan en la Fase 5.
    /// </summary>
    public class InicioViewModel : VistaModeloBase
    {
        private ISesionService _sesion;

        public InicioViewModel() : this(null, () => DateTime.Now)
        {
        }

        public InicioViewModel(ISesionService sesion, Func<DateTime> ahora)
        {
            _sesion = sesion;
            Titulo = "Inicio";
            var usuario = Servicio(ref _sesion).Usuario;
            var nombre = usuario?.nombres?.Split(' ')[0];
            SaludoTexto = string.IsNullOrEmpty(nombre)
                ? Saludo.SegunHora(ahora().Hour)
                : $"{Saludo.SegunHora(ahora().Hour)}, {nombre}";
            Rol = Servicio(ref _sesion).EsAdmin ? "Entraste como administrador." : "Entraste como cliente.";
        }

        public string SaludoTexto { get; }
        public string Rol { get; }
    }
}
