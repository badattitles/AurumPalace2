using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AurumPalace.Services;
using Newtonsoft.Json;

namespace AurumPalace.Tests.Apoyo
{
    /// <summary>
    /// Firebase Auth simulado en memoria. NUNCA llama a internet: las pruebas de registro y login
    /// no crean cuentas reales (regla del usuario para la Fase 2).
    /// </summary>
    public class AuthFalso : IAuthService
    {
        private int _siguienteUid = 1;

        /// <summary>Cuentas "creadas": correo -> (uid, contrasena).</summary>
        public Dictionary<string, (string Uid, string Contrasena)> Cuentas { get; } =
            new Dictionary<string, (string, string)>();

        public List<string> CuentasEliminadas { get; } = new List<string>();
        public List<string> CorreosRecuperacion { get; } = new List<string>();

        public Task<RespuestaAuth> IniciarSesionAsync(string correo, string contrasena)
        {
            if (!Cuentas.TryGetValue(correo, out var cuenta) || cuenta.Contrasena != contrasena)
            {
                throw new ErrorFirebaseException("INVALID_LOGIN_CREDENTIALS");
            }

            return Task.FromResult(Respuesta(cuenta.Uid));
        }

        public Task<RespuestaAuth> RegistrarAsync(string correo, string contrasena)
        {
            if (Cuentas.ContainsKey(correo))
            {
                throw new ErrorFirebaseException("EMAIL_EXISTS");
            }

            var uid = "uid-" + _siguienteUid++;
            Cuentas[correo] = (uid, contrasena);
            return Task.FromResult(Respuesta(uid));
        }

        public Task EnviarRecuperacionAsync(string correo)
        {
            CorreosRecuperacion.Add(correo);
            return Task.CompletedTask;
        }

        public Task<RespuestaAuth> RenovarTokenAsync(string refreshToken) => throw new System.NotSupportedException();

        public Task EliminarCuentaAsync(string idToken)
        {
            var uid = idToken.Replace("token-", "");
            var correo = Cuentas.First(c => c.Value.Uid == uid).Key;
            Cuentas.Remove(correo);
            CuentasEliminadas.Add(uid);
            return Task.CompletedTask;
        }

        private static RespuestaAuth Respuesta(string uid) => new RespuestaAuth
        {
            Uid = uid,
            IdToken = "token-" + uid,
            RefreshToken = "refresh-" + uid,
            SegundosDeVida = 3600,
        };
    }

    /// <summary>
    /// Base de datos simulada en memoria: guarda JSON por nodo y clave, igual que Firebase.
    /// FallarAlGuardar permite imitar un "Permission denied".
    /// </summary>
    public class BaseDatosFalsa : IBaseDatosService
    {
        public Dictionary<string, Dictionary<string, string>> Nodos { get; } =
            new Dictionary<string, Dictionary<string, string>>();

        public string FallarAlGuardar { get; set; }

        public Task<Dictionary<string, T>> ObtenerTodosAsync<T>(string nodo)
        {
            var datos = Nodos.TryGetValue(nodo, out var registros)
                ? registros.ToDictionary(r => r.Key, r => JsonConvert.DeserializeObject<T>(r.Value))
                : new Dictionary<string, T>();
            return Task.FromResult(datos);
        }

        public Task<T> ObtenerAsync<T>(string nodo, string clave) where T : class
        {
            var json = Nodos.TryGetValue(nodo, out var registros) && registros.TryGetValue(clave, out var valor) ? valor : null;
            return Task.FromResult(json == null ? null : JsonConvert.DeserializeObject<T>(json));
        }

        public Task GuardarAsync<T>(string nodo, string clave, T entidad)
        {
            if (FallarAlGuardar != null)
            {
                throw new ErrorFirebaseException(FallarAlGuardar);
            }

            if (!Nodos.ContainsKey(nodo))
            {
                Nodos[nodo] = new Dictionary<string, string>();
            }

            Nodos[nodo][clave] = JsonFirebase.Escribir(entidad);
            return Task.CompletedTask;
        }

        public Task EliminarAsync(string nodo, string clave)
        {
            Nodos[nodo].Remove(clave);
            return Task.CompletedTask;
        }

        /// <summary>Toda la base como un solo JSON, igual que GET /ReservasHotel.json ("null" si esta vacia).</summary>
        public Task<string> ObtenerTodoJsonAsync()
        {
            if (Nodos.Count == 0)
            {
                return Task.FromResult("null");
            }

            var raiz = new Newtonsoft.Json.Linq.JObject();
            foreach (var nodo in Nodos)
            {
                var registros = new Newtonsoft.Json.Linq.JObject();
                foreach (var r in nodo.Value)
                {
                    registros[r.Key] = Newtonsoft.Json.Linq.JToken.Parse(r.Value);
                }

                raiz[nodo.Key] = registros;
            }

            return Task.FromResult(raiz.ToString());
        }
    }

    public class NavegacionFalsa : INavegacionService
    {
        public List<string> Destinos { get; } = new List<string>();

        public void IrALogin() => Destinos.Add("Login");

        public void IrAlMenu() => Destinos.Add("Menu");

        public void MostrarSeccion(Seccion seccion) => Destinos.Add(seccion.ToString());

        /// <summary>Ultimo formulario abierto (el ViewModel que recibio la navegacion).</summary>
        public object UltimoFormulario { get; private set; }

        public Task AbrirMantenimientoAsync(Mantenimiento mantenimiento)
        {
            Destinos.Add("Lista:" + mantenimiento);
            return Task.CompletedTask;
        }

        public Task AbrirFormularioAsync(object formulario)
        {
            UltimoFormulario = formulario;
            Destinos.Add("Formulario");
            return Task.CompletedTask;
        }

        public Task VolverAsync()
        {
            Destinos.Add("Volver");
            return Task.CompletedTask;
        }
    }

    /// <summary>Archivos simulados: guarda el texto en memoria y anota lo compartido. No toca el disco.</summary>
    public class ArchivosFalsos : IArchivoService
    {
        public Dictionary<string, (string Contenido, bool ConBom)> Guardados { get; } =
            new Dictionary<string, (string, bool)>();

        public List<string> Compartidos { get; } = new List<string>();

        public Task<string> GuardarAsync(string carpeta, string nombre, string contenido, bool conBom)
        {
            var ruta = "/app/files/" + carpeta + "/" + nombre;
            Guardados[ruta] = (contenido, conBom);
            return Task.FromResult(ruta);
        }

        public Task CompartirAsync(string ruta, string titulo)
        {
            Compartidos.Add(ruta);
            return Task.CompletedTask;
        }
    }

    public class PreferenciasFalsas : IPreferenciasService
    {
        public string CorreoRecordado { get; set; } = string.Empty;
    }

    public class DialogoFalso : IDialogoService
    {
        public bool Respuesta { get; set; } = true;
        public int Preguntas { get; private set; }

        public Task<bool> ConfirmarAsync(string titulo, string mensaje, string aceptar, string cancelar)
        {
            Preguntas++;
            return Task.FromResult(Respuesta);
        }

        public List<string> Avisos { get; } = new List<string>();

        public Task AvisarAsync(string titulo, string mensaje)
        {
            Avisos.Add(mensaje);
            return Task.CompletedTask;
        }
    }
}
