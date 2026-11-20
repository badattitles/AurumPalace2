using System;
using System.Linq;
using System.Threading.Tasks;
using AurumPalace.Models;

namespace AurumPalace.Services
{
    /// <summary>
    /// Implementa el acceso a la app (login, registro, recuperacion y salida).
    /// Reglas importantes:
    /// - Registro en dos pasos: primero la cuenta en Firebase Auth, despues el registro en usuario/&lt;uid&gt;.
    ///   Si el segundo paso falla (usuario repetido, sin permiso, sin red), se borra la cuenta recien creada
    ///   para no dejar cuentas "huerfanas" sin datos.
    /// - El primer usuario de la base queda con is_admin = true (D21); las reglas de Firebase solo lo permiten
    ///   si el nodo usuario todavia no existe.
    /// - Un usuario con is_active = false no entra.
    /// </summary>
    public class AccesoService : IAccesoService
    {
        private readonly IAuthService _auth;
        private readonly IBaseDatosService _baseDatos;
        private readonly ISesionService _sesion;
        private readonly Func<DateTime> _ahora;

        public AccesoService(IAuthService auth, IBaseDatosService baseDatos, ISesionService sesion)
            : this(auth, baseDatos, sesion, () => DateTime.Now)
        {
        }

        /// <summary>Permite fijar la hora en las pruebas.</summary>
        public AccesoService(IAuthService auth, IBaseDatosService baseDatos, ISesionService sesion, Func<DateTime> ahora)
        {
            _auth = auth;
            _baseDatos = baseDatos;
            _sesion = sesion;
            _ahora = ahora;
        }

        public async Task<Usuario> IniciarSesionAsync(string correo, string contrasena)
        {
            var respuesta = await _auth.IniciarSesionAsync(correo.Trim(), contrasena).ConfigureAwait(false);
            _sesion.Iniciar(respuesta);
            try
            {
                var usuario = await _baseDatos.ObtenerAsync<Usuario>(Nodos.Usuario, respuesta.Uid).ConfigureAwait(false);
                if (usuario == null)
                {
                    throw new ErrorFirebaseException(TraductorErroresFirebase.SinPerfil);
                }

                if (!usuario.is_active)
                {
                    throw new ErrorFirebaseException(TraductorErroresFirebase.CuentaInactiva);
                }

                usuario.IdFirebase = respuesta.Uid;
                _sesion.AsignarUsuario(usuario);
                return usuario;
            }
            catch
            {
                _sesion.Cerrar();
                throw;
            }
        }

        public async Task<Usuario> RegistrarAsync(DatosRegistro datos)
        {
            var respuesta = await _auth.RegistrarAsync(datos.Correo.Trim(), datos.Contrasena).ConfigureAwait(false);
            _sesion.Iniciar(respuesta);
            try
            {
                var existentes = await _baseDatos.ObtenerTodosAsync<Usuario>(Nodos.Usuario).ConfigureAwait(false);
                var nombreUsuario = datos.Usuario.Trim();
                if (existentes.Values.Any(u => string.Equals(u.usuario, nombreUsuario, StringComparison.OrdinalIgnoreCase)))
                {
                    throw new ErrorFirebaseException(TraductorErroresFirebase.UsuarioRepetido);
                }

                var nuevo = new Usuario
                {
                    IdFirebase = respuesta.Uid,
                    idusuario = GeneradorId.Siguiente(existentes.Values.Select(u => u.idusuario)),
                    usuario = nombreUsuario,
                    nombres = datos.Nombres.Trim(),
                    apellidos = datos.Apellidos.Trim(),
                    correo = datos.Correo.Trim(),
                    clave = Usuario.MarcadorClave,
                    is_active = true,
                    is_admin = existentes.Count == 0,
                    fechacreacion = _ahora(),
                };

                await _baseDatos.GuardarAsync(Nodos.Usuario, respuesta.Uid, nuevo).ConfigureAwait(false);
                _sesion.AsignarUsuario(nuevo);
                return nuevo;
            }
            catch
            {
                await DeshacerCuentaAsync(_sesion.IdToken ?? respuesta.IdToken).ConfigureAwait(false);
                _sesion.Cerrar();
                throw;
            }
        }

        public Task EnviarRecuperacionAsync(string correo) => _auth.EnviarRecuperacionAsync(correo.Trim());

        public void CerrarSesion() => _sesion.Cerrar();

        /// <summary>
        /// Borra la cuenta de Auth de un registro que no se completo. Si tambien esto falla, se ignora:
        /// el error que importa mostrar es el original.
        /// </summary>
        private async Task DeshacerCuentaAsync(string idToken)
        {
            try
            {
                await _auth.EliminarCuentaAsync(idToken).ConfigureAwait(false);
            }
            catch (ErrorFirebaseException)
            {
            }
        }
    }
}
