using System;
using AurumPalace.Models;

namespace AurumPalace.Services
{
    /// <summary>
    /// Guarda quien inicio sesion y sus tokens mientras la app esta abierta. Es un servicio unico
    /// (no variables estaticas sueltas, uno de los errores de la v1), y las pantallas lo reciben.
    /// </summary>
    public interface ISesionService
    {
        /// <summary>Se dispara al iniciar o cerrar sesion, o cuando cambia el usuario.</summary>
        event EventHandler SesionCambiada;

        bool EstaIniciada { get; }
        string Uid { get; }
        string IdToken { get; }
        string RefreshToken { get; }

        /// <summary>Registro del nodo usuario de quien inicio sesion (null mientras se carga).</summary>
        Usuario Usuario { get; }

        /// <summary>True si el usuario tiene permiso de administrador (is_admin).</summary>
        bool EsAdmin { get; }

        /// <summary>True si el token ya vencio o vence en menos de un minuto.</summary>
        bool TokenPorVencer { get; }

        void Iniciar(RespuestaAuth respuesta);
        void ActualizarTokens(RespuestaAuth respuesta);
        void AsignarUsuario(Usuario usuario);
        void Cerrar();
    }
}
