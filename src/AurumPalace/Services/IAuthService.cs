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
    }
}
