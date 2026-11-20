using System;
using System.Threading.Tasks;
using AurumPalace.Models;
using AurumPalace.Services;
using AurumPalace.Tests.Apoyo;
using Xunit;

namespace AurumPalace.Tests
{
    /// <summary>
    /// Registro y login con Firebase SIMULADO (AuthFalso y BaseDatosFalsa): ninguna prueba crea cuentas
    /// reales ni escribe en ReservasHotel/usuario.
    /// </summary>
    public class AccesoServiceTests
    {
        private static readonly DateTime Ahora = new DateTime(2026, 11, 20, 10, 30, 0);

        private readonly AuthFalso _auth = new AuthFalso();
        private readonly BaseDatosFalsa _db = new BaseDatosFalsa();
        private readonly SesionService _sesion = new SesionService();
        private readonly AccesoService _acceso;

        public AccesoServiceTests()
        {
            _acceso = new AccesoService(_auth, _db, _sesion, () => Ahora);
        }

        private static DatosRegistro Datos(string usuario, string correo) => new DatosRegistro
        {
            Usuario = usuario,
            Nombres = "Ana María",
            Apellidos = "Pérez",
            Correo = correo,
            Contrasena = "secreta123",
            Confirmacion = "secreta123",
        };

        [Fact]
        public async Task PrimerRegistro_QuedaComoAdministrador()
        {
            var u = await _acceso.RegistrarAsync(Datos("anap", "ana@prueba.test"));

            Assert.True(u.is_admin);
            Assert.True(u.is_active);
            Assert.Equal(1, u.idusuario);
            Assert.Equal(Usuario.MarcadorClave, u.clave);
            Assert.Equal(Ahora, u.fechacreacion);
            Assert.True(_sesion.EsAdmin);
            Assert.Contains(u.IdFirebase, _db.Nodos[Nodos.Usuario].Keys);
        }

        [Fact]
        public async Task SegundoRegistro_EsClienteConIdSiguiente()
        {
            await _acceso.RegistrarAsync(Datos("anap", "ana@prueba.test"));
            _acceso.CerrarSesion();

            var u = await _acceso.RegistrarAsync(Datos("luis", "luis@prueba.test"));

            Assert.False(u.is_admin);
            Assert.Equal(2, u.idusuario);
            Assert.False(_sesion.EsAdmin);
        }

        [Fact]
        public async Task Registro_NuncaGuardaLaContrasena()
        {
            var u = await _acceso.RegistrarAsync(Datos("anap", "ana@prueba.test"));

            var json = _db.Nodos[Nodos.Usuario][u.IdFirebase];
            Assert.DoesNotContain("secreta123", json);
            Assert.Contains(Usuario.MarcadorClave, json);
        }

        [Fact]
        public async Task UsuarioRepetido_BorraLaCuentaRecienCreada()
        {
            await _acceso.RegistrarAsync(Datos("anap", "ana@prueba.test"));
            _acceso.CerrarSesion();

            var error = await Assert.ThrowsAsync<ErrorFirebaseException>(
                () => _acceso.RegistrarAsync(Datos("ANAP", "otra@prueba.test")));

            Assert.Equal(TraductorErroresFirebase.UsuarioRepetido, error.Codigo);
            Assert.False(_auth.Cuentas.ContainsKey("otra@prueba.test"));
            Assert.Single(_auth.CuentasEliminadas);
            Assert.False(_sesion.EstaIniciada);
        }

        [Fact]
        public async Task SiFallaGuardarElUsuario_BorraLaCuentaYCierraSesion()
        {
            _db.FallarAlGuardar = "Permission denied";

            var error = await Assert.ThrowsAsync<ErrorFirebaseException>(
                () => _acceso.RegistrarAsync(Datos("anap", "ana@prueba.test")));

            Assert.Equal("No tienes permiso para esta operación.", error.MensajeUsuario);
            Assert.Empty(_auth.Cuentas);
            Assert.False(_sesion.EstaIniciada);
        }

        [Fact]
        public async Task Login_CargaElUsuarioYSuRol()
        {
            await _acceso.RegistrarAsync(Datos("anap", "ana@prueba.test"));
            _acceso.CerrarSesion();

            var u = await _acceso.IniciarSesionAsync(" ana@prueba.test ", "secreta123");

            Assert.Equal("anap", u.usuario);
            Assert.True(_sesion.EstaIniciada);
            Assert.True(_sesion.EsAdmin);
        }

        [Fact]
        public async Task Login_UsuarioInactivo_NoEntra()
        {
            var u = await _acceso.RegistrarAsync(Datos("anap", "ana@prueba.test"));
            u.is_active = false;
            await _db.GuardarAsync(Nodos.Usuario, u.IdFirebase, u);
            _acceso.CerrarSesion();

            var error = await Assert.ThrowsAsync<ErrorFirebaseException>(
                () => _acceso.IniciarSesionAsync("ana@prueba.test", "secreta123"));

            Assert.Equal(TraductorErroresFirebase.CuentaInactiva, error.Codigo);
            Assert.False(_sesion.EstaIniciada);
        }

        [Fact]
        public async Task Login_CuentaSinDatosDeUsuario_NoEntra()
        {
            await _auth.RegistrarAsync("solo-auth@prueba.test", "secreta123");

            var error = await Assert.ThrowsAsync<ErrorFirebaseException>(
                () => _acceso.IniciarSesionAsync("solo-auth@prueba.test", "secreta123"));

            Assert.Equal(TraductorErroresFirebase.SinPerfil, error.Codigo);
            Assert.False(_sesion.EstaIniciada);
        }

        [Fact]
        public async Task Login_ContrasenaIncorrecta_MensajeEnEspanol()
        {
            await _acceso.RegistrarAsync(Datos("anap", "ana@prueba.test"));
            _acceso.CerrarSesion();

            var error = await Assert.ThrowsAsync<ErrorFirebaseException>(
                () => _acceso.IniciarSesionAsync("ana@prueba.test", "otra-clave"));

            Assert.Equal("Correo o contraseña incorrectos.", error.MensajeUsuario);
        }
    }
}
