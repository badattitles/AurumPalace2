using System.Threading.Tasks;
using AurumPalace.Models;

namespace AurumPalace.Services
{
    /// <summary>
    /// Casos de uso de acceso: iniciar sesion, registrarse, recuperar la contrasena y salir.
    /// Une Firebase Auth (la cuenta) con el nodo usuario (los datos y el rol) y deja lista la sesion.
    /// </summary>
    public interface IAccesoService
    {
        /// <summary>Entra con correo y contrasena. Falla si la cuenta esta inactiva o no tiene datos de usuario.</summary>
        Task<Usuario> IniciarSesionAsync(string correo, string contrasena);

        /// <summary>Crea la cuenta y su registro en el nodo usuario. El primer usuario de la base queda como administrador.</summary>
        Task<Usuario> RegistrarAsync(DatosRegistro datos);

        /// <summary>Pide a Firebase que envie el correo para cambiar la contrasena.</summary>
        Task EnviarRecuperacionAsync(string correo);

        /// <summary>Olvida la sesion actual.</summary>
        void CerrarSesion();
    }
}
