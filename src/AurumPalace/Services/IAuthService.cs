using System.Threading.Tasks;

namespace AurumPalace.Services
{
    /// <summary>
    /// Acceso a Firebase Authentication: registro, inicio de sesion, recuperacion de contrasena y
    /// renovacion del token. Lanza ErrorFirebaseException con mensajes en espanol.
    /// </summary>
    public interface IAuthService
    {
        Task<RespuestaAuth> IniciarSesionAsync(string correo, string contrasena);
        Task<RespuestaAuth> RegistrarAsync(string correo, string contrasena);
        Task EnviarRecuperacionAsync(string correo);
        Task<RespuestaAuth> RenovarTokenAsync(string refreshToken);

        /// <summary>
        /// Borra la cuenta de quien tiene este token. Solo se usa para deshacer un registro a medias
        /// (la cuenta se creo en Auth pero no se pudo guardar su registro en el nodo usuario).
        /// </summary>
        Task EliminarCuentaAsync(string idToken);
    }
}
