using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using AurumPalace.Models;
using AurumPalace.Services;
using AurumPalace.Tests.Apoyo;
using Xunit;

namespace AurumPalace.Tests
{
    /// <summary>
    /// Prueba los servicios de Firebase contra un Firebase falso: direcciones correctas, lectura de
    /// respuestas, errores traducidos y renovacion del token cuando vence.
    /// </summary>
    public class FirebaseServiciosTests
    {
        private static readonly FirebaseOpciones Opciones =
            new FirebaseOpciones("CLAVE", "https://prueba.firebaseio.com/", Nodos.Raiz);

        private const string RespuestaLogin =
            "{\"localId\":\"uid-1\",\"email\":\"a@b.com\",\"idToken\":\"token-1\",\"refreshToken\":\"refresh-1\",\"expiresIn\":\"3600\"}";

        private const string RespuestaRenovacion =
            "{\"user_id\":\"uid-1\",\"id_token\":\"token-2\",\"refresh_token\":\"refresh-2\",\"expires_in\":\"3600\"}";

        [Fact]
        public async Task Login_LeeUidYTokens()
        {
            var falso = new ManejadorHttpFalso().Responder(HttpStatusCode.OK, RespuestaLogin);
            var auth = new FirebaseAuthService(new HttpClient(falso), Opciones);

            var r = await auth.IniciarSesionAsync("a@b.com", "secreta123");

            Assert.Equal("uid-1", r.Uid);
            Assert.Equal("token-1", r.IdToken);
            Assert.Equal("refresh-1", r.RefreshToken);
            Assert.Equal(3600, r.SegundosDeVida);
            Assert.Contains("accounts:signInWithPassword?key=CLAVE", falso.Peticiones[0].Url);
        }

        [Fact]
        public async Task Renovacion_LeeLosNombresSnakeCase()
        {
            var falso = new ManejadorHttpFalso().Responder(HttpStatusCode.OK, RespuestaRenovacion);
            var auth = new FirebaseAuthService(new HttpClient(falso), Opciones);

            var r = await auth.RenovarTokenAsync("refresh-1");

            Assert.Equal("uid-1", r.Uid);
            Assert.Equal("token-2", r.IdToken);
            Assert.Equal("refresh-2", r.RefreshToken);
            Assert.Contains("grant_type=refresh_token", falso.Peticiones[0].Cuerpo);
        }

        [Fact]
        public async Task Registro_ConCorreoRepetido_DaMensajeEnEspanol()
        {
            var falso = new ManejadorHttpFalso()
                .Responder(HttpStatusCode.BadRequest, "{\"error\":{\"code\":400,\"message\":\"EMAIL_EXISTS\"}}");
            var auth = new FirebaseAuthService(new HttpClient(falso), Opciones);

            var error = await Assert.ThrowsAsync<ErrorFirebaseException>(() => auth.RegistrarAsync("a@b.com", "secreta123"));

            Assert.Equal("EMAIL_EXISTS", error.Codigo);
            Assert.Equal("Ya existe una cuenta con ese correo.", error.MensajeUsuario);
        }

        [Fact]
        public async Task Guardar_UsaPutEnLaRutaDelNodoConElToken()
        {
            var falso = new ManejadorHttpFalso().Responder(HttpStatusCode.OK, "{}");
            var db = CrearBaseDatos(falso, out _);

            await db.GuardarAsync(Nodos.Hotel, "4", new Hotel { idhotel = 4, nombre = "Aurum" });

            var p = falso.Peticiones[0];
            Assert.Equal(HttpMethod.Put, p.Metodo);
            Assert.Equal("https://prueba.firebaseio.com/ReservasHotel/hotel/4.json?auth=token-1", p.Url);
            Assert.Contains("\"idhotel\":4", p.Cuerpo);
        }

        [Fact]
        public async Task ObtenerTodos_NodoVacio_DevuelveDiccionarioVacio()
        {
            var falso = new ManejadorHttpFalso().Responder(HttpStatusCode.OK, "null");
            var db = CrearBaseDatos(falso, out _);

            var hoteles = await db.ObtenerTodosAsync<Hotel>(Nodos.Hotel);

            Assert.Empty(hoteles);
        }

        [Fact]
        public async Task Respuesta401_RenuevaTokenYReintentaUnaVez()
        {
            var falso = new ManejadorHttpFalso()
                .Responder(HttpStatusCode.Unauthorized, "{\"error\":\"Auth token is expired\"}")
                .Responder(HttpStatusCode.OK, RespuestaRenovacion)
                .Responder(HttpStatusCode.OK, "{\"1\":{\"idhabitacion\":1,\"nombre\":\"Suite\",\"capacidad\":4}}");
            var db = CrearBaseDatos(falso, out var sesion);

            var habitaciones = await db.ObtenerTodosAsync<Habitacion>(Nodos.Habitacion);

            Assert.Equal("Suite", habitaciones["1"].nombre);
            Assert.Equal(3, falso.Peticiones.Count);
            Assert.EndsWith("auth=token-2", falso.Peticiones[2].Url);
            Assert.Equal("token-2", sesion.IdToken);
        }

        [Fact]
        public async Task PermisoDenegado_DaMensajeEnEspanol()
        {
            var falso = new ManejadorHttpFalso()
                .Responder(HttpStatusCode.Unauthorized, "{\"error\":\"Permission denied\"}")
                .Responder(HttpStatusCode.OK, RespuestaRenovacion)
                .Responder(HttpStatusCode.Unauthorized, "{\"error\":\"Permission denied\"}");
            var db = CrearBaseDatos(falso, out _);

            var error = await Assert.ThrowsAsync<ErrorFirebaseException>(() => db.EliminarAsync(Nodos.Hotel, "1"));

            Assert.Equal("No tienes permiso para esta operación.", error.MensajeUsuario);
        }

        [Fact]
        public async Task SinSesion_NoLlamaAFirebase()
        {
            var falso = new ManejadorHttpFalso();
            var http = new HttpClient(falso);
            var db = new FirebaseDbService(http, Opciones, new SesionService(), new FirebaseAuthService(http, Opciones));

            var error = await Assert.ThrowsAsync<ErrorFirebaseException>(() => db.ObtenerTodosAsync<Hotel>(Nodos.Hotel));

            Assert.Equal(TraductorErroresFirebase.SinSesion, error.Codigo);
            Assert.Empty(falso.Peticiones);
        }

        /// <summary>Arma el servicio de base de datos con una sesion ya iniciada (token-1).</summary>
        /// <summary>Imita Java.Net.UnknownHostException: Android la lanza sin red y no es HttpRequestException.</summary>
        private class ExcepcionDeRedAndroid : System.Exception
        {
            public ExcepcionDeRedAndroid() : base("Unable to resolve host") { }
        }

        [Fact]
        public async Task SinRed_ExcepcionDeAndroid_DaMensajeDeConexionYNoCierraLaApp()
        {
            var falso = new ManejadorHttpFalso { Falla = new ExcepcionDeRedAndroid() };
            var db = CrearBaseDatos(falso, out _);
            var auth = new FirebaseAuthService(new HttpClient(falso), Opciones);

            var errorDb = await Assert.ThrowsAsync<ErrorFirebaseException>(() => db.ObtenerTodosAsync<Hotel>(Nodos.Hotel));
            var errorAuth = await Assert.ThrowsAsync<ErrorFirebaseException>(() => auth.IniciarSesionAsync("a@b.com", "secreta123"));

            Assert.Equal(TraductorErroresFirebase.SinConexion, errorDb.Codigo);
            Assert.Equal(TraductorErroresFirebase.SinConexion, errorAuth.Codigo);
            Assert.Equal("No hay conexión a internet. Revisa la red e inténtalo de nuevo.", errorDb.MensajeUsuario);
        }

        [Fact]
        public async Task SinRed_TiempoAgotado_SigueSiendoTiempoAgotado()
        {
            var falso = new ManejadorHttpFalso { Falla = new TaskCanceledException() };
            var db = CrearBaseDatos(falso, out _);

            var error = await Assert.ThrowsAsync<ErrorFirebaseException>(() => db.ObtenerTodosAsync<Hotel>(Nodos.Hotel));

            Assert.Equal(TraductorErroresFirebase.TiempoAgotado, error.Codigo);
        }

        private static FirebaseDbService CrearBaseDatos(ManejadorHttpFalso falso, out SesionService sesion)
        {
            var http = new HttpClient(falso);
            sesion = new SesionService();
            sesion.Iniciar(new RespuestaAuth { Uid = "uid-1", IdToken = "token-1", RefreshToken = "refresh-1", SegundosDeVida = 3600 });
            return new FirebaseDbService(http, Opciones, sesion, new FirebaseAuthService(http, Opciones));
        }
    }
}
