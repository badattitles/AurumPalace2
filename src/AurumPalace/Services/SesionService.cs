using System;
using AurumPalace.Models;

namespace AurumPalace.Services
{
    /// <summary>
    /// Implementacion en memoria de la sesion. Recibe un "reloj" para que las pruebas puedan simular
    /// el paso del tiempo y comprobar el vencimiento del token.
    /// </summary>
    public class SesionService : ISesionService
    {
        private static readonly TimeSpan MargenRenovacion = TimeSpan.FromMinutes(1);
        private readonly Func<DateTime> _ahoraUtc;
        private DateTime _venceUtc;

        public SesionService() : this(() => DateTime.UtcNow)
        {
        }

        public SesionService(Func<DateTime> ahoraUtc)
        {
            _ahoraUtc = ahoraUtc;
        }

        public event EventHandler SesionCambiada;

        public bool EstaIniciada => !string.IsNullOrEmpty(IdToken);
        public string Uid { get; private set; }
        public string IdToken { get; private set; }
        public string RefreshToken { get; private set; }
        public Usuario Usuario { get; private set; }
        public bool EsAdmin => Usuario != null && Usuario.is_admin;
        public bool TokenPorVencer => !EstaIniciada || _ahoraUtc() >= _venceUtc - MargenRenovacion;

        public void Iniciar(RespuestaAuth respuesta)
        {
            Uid = respuesta.Uid;
            Usuario = null;
            ActualizarTokens(respuesta);
        }

        public void ActualizarTokens(RespuestaAuth respuesta)
        {
            IdToken = respuesta.IdToken;
            if (!string.IsNullOrEmpty(respuesta.RefreshToken))
            {
                RefreshToken = respuesta.RefreshToken;
            }

            var segundos = respuesta.SegundosDeVida > 0 ? respuesta.SegundosDeVida : 3600;
            _venceUtc = _ahoraUtc().AddSeconds(segundos);
            SesionCambiada?.Invoke(this, EventArgs.Empty);
        }

        public void AsignarUsuario(Usuario usuario)
        {
            Usuario = usuario;
            SesionCambiada?.Invoke(this, EventArgs.Empty);
        }

        public void Cerrar()
        {
            Uid = null;
            IdToken = null;
            RefreshToken = null;
            Usuario = null;
            _venceUtc = DateTime.MinValue;
            SesionCambiada?.Invoke(this, EventArgs.Empty);
        }
    }
}
