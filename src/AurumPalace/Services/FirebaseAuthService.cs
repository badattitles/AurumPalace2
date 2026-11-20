using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace AurumPalace.Services
{
    /// <summary>
    /// Firebase Authentication por API REST con HttpClient (sin SDK), como en la v1.
    /// La contrasena solo viaja a Firebase por HTTPS; la app nunca la guarda.
    /// </summary>
    public class FirebaseAuthService : IAuthService
    {
        private const string UrlCuentas = "https://identitytoolkit.googleapis.com/v1/accounts:";
        private const string UrlToken = "https://securetoken.googleapis.com/v1/token";

        private readonly HttpClient _http;
        private readonly FirebaseOpciones _opciones;

        public FirebaseAuthService(HttpClient http, FirebaseOpciones opciones)
        {
            _http = http;
            _opciones = opciones;
        }

        public Task<RespuestaAuth> IniciarSesionAsync(string correo, string contrasena) =>
            EnviarAsync<RespuestaAuth>("signInWithPassword",
                new { email = correo, password = contrasena, returnSecureToken = true });

        public Task<RespuestaAuth> RegistrarAsync(string correo, string contrasena) =>
            EnviarAsync<RespuestaAuth>("signUp",
                new { email = correo, password = contrasena, returnSecureToken = true });

        public Task EnviarRecuperacionAsync(string correo) =>
            EnviarAsync<object>("sendOobCode", new { requestType = "PASSWORD_RESET", email = correo });

        public Task EliminarCuentaAsync(string idToken) =>
            EnviarAsync<object>("delete", new { idToken });

        public Task<RespuestaAuth> RenovarTokenAsync(string refreshToken)
        {
            var formulario = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["grant_type"] = "refresh_token",
                ["refresh_token"] = refreshToken,
            });
            return ProcesarAsync<RespuestaAuth>(() => _http.PostAsync($"{UrlToken}?key={_opciones.ApiKey}", formulario));
        }

        private Task<T> EnviarAsync<T>(string accion, object cuerpo)
        {
            var contenido = new StringContent(JsonFirebase.Escribir(cuerpo), Encoding.UTF8, "application/json");
            return ProcesarAsync<T>(() => _http.PostAsync($"{UrlCuentas}{accion}?key={_opciones.ApiKey}", contenido));
        }

        /// <summary>Ejecuta la llamada y convierte cualquier falla en ErrorFirebaseException.</summary>
        private static async Task<T> ProcesarAsync<T>(Func<Task<HttpResponseMessage>> llamada)
        {
            HttpResponseMessage respuesta;
            try
            {
                respuesta = await llamada().ConfigureAwait(false);
            }
            catch (TaskCanceledException ex)
            {
                throw new ErrorFirebaseException(TraductorErroresFirebase.TiempoAgotado, ex);
            }
            catch (Exception ex) when (!(ex is ErrorFirebaseException))
            {
                // Sin red, Android no lanza HttpRequestException sino sus propias excepciones
                // (por ejemplo Java.Net.UnknownHostException). Sin este catch la app se cerraba.
                throw new ErrorFirebaseException(TraductorErroresFirebase.SinConexion, ex);
            }

            var json = await respuesta.Content.ReadAsStringAsync().ConfigureAwait(false);
            if (!respuesta.IsSuccessStatusCode)
            {
                throw new ErrorFirebaseException(JsonFirebase.LeerCodigoError(json));
            }

            return JsonFirebase.Leer<T>(json);
        }
    }
}
