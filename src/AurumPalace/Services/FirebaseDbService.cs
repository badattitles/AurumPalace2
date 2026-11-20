using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace AurumPalace.Services
{
    /// <summary>
    /// Firebase Realtime Database por API REST: GET, PUT y DELETE sobre
    /// &lt;url&gt;/ReservasHotel/&lt;nodo&gt;/&lt;clave&gt;.json?auth=&lt;token&gt;.
    /// Antes de cada llamada renueva el token si esta por vencer, y si Firebase responde 401
    /// lo renueva y reintenta una sola vez (igual que la v1).
    /// </summary>
    public class FirebaseDbService : IBaseDatosService
    {
        private readonly HttpClient _http;
        private readonly FirebaseOpciones _opciones;
        private readonly ISesionService _sesion;
        private readonly IAuthService _auth;

        public FirebaseDbService(HttpClient http, FirebaseOpciones opciones, ISesionService sesion, IAuthService auth)
        {
            _http = http;
            _opciones = opciones;
            _sesion = sesion;
            _auth = auth;
        }

        public async Task<Dictionary<string, T>> ObtenerTodosAsync<T>(string nodo)
        {
            var json = await EjecutarAsync(HttpMethod.Get, Ruta(nodo), null).ConfigureAwait(false);
            return JsonFirebase.LeerNodo<T>(json);
        }

        public async Task<T> ObtenerAsync<T>(string nodo, string clave) where T : class
        {
            var json = await EjecutarAsync(HttpMethod.Get, Ruta(nodo, clave), null).ConfigureAwait(false);
            return JsonFirebase.Leer<T>(json);
        }

        public Task GuardarAsync<T>(string nodo, string clave, T entidad) =>
            EjecutarAsync(HttpMethod.Put, Ruta(nodo, clave), JsonFirebase.Escribir(entidad));

        public Task EliminarAsync(string nodo, string clave) =>
            EjecutarAsync(HttpMethod.Delete, Ruta(nodo, clave), null);

        public Task<string> ObtenerTodoJsonAsync() =>
            EjecutarAsync(HttpMethod.Get, _opciones.NodoRaiz, null);

        private string Ruta(string nodo, string clave = null)
        {
            var ruta = $"{_opciones.NodoRaiz}/{nodo}";
            return clave == null ? ruta : $"{ruta}/{Uri.EscapeDataString(clave)}";
        }

        private async Task<string> EjecutarAsync(HttpMethod metodo, string ruta, string cuerpo)
        {
            if (!_sesion.EstaIniciada)
            {
                throw new ErrorFirebaseException(TraductorErroresFirebase.SinSesion);
            }

            if (_sesion.TokenPorVencer)
            {
                await RenovarTokenAsync().ConfigureAwait(false);
            }

            var respuesta = await EnviarAsync(metodo, ruta, cuerpo).ConfigureAwait(false);
            if (respuesta.StatusCode == HttpStatusCode.Unauthorized)
            {
                await RenovarTokenAsync().ConfigureAwait(false);
                respuesta = await EnviarAsync(metodo, ruta, cuerpo).ConfigureAwait(false);
            }

            var json = await respuesta.Content.ReadAsStringAsync().ConfigureAwait(false);
            if (!respuesta.IsSuccessStatusCode)
            {
                throw new ErrorFirebaseException(JsonFirebase.LeerCodigoError(json));
            }

            return json;
        }

        private async Task RenovarTokenAsync()
        {
            var nuevos = await _auth.RenovarTokenAsync(_sesion.RefreshToken).ConfigureAwait(false);
            _sesion.ActualizarTokens(nuevos);
        }

        private async Task<HttpResponseMessage> EnviarAsync(HttpMethod metodo, string ruta, string cuerpo)
        {
            var url = $"{_opciones.DatabaseUrl}/{ruta}.json?auth={_sesion.IdToken}";
            var mensaje = new HttpRequestMessage(metodo, url);
            if (cuerpo != null)
            {
                mensaje.Content = new StringContent(cuerpo, Encoding.UTF8, "application/json");
            }

            try
            {
                return await _http.SendAsync(mensaje).ConfigureAwait(false);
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
        }
    }
}
