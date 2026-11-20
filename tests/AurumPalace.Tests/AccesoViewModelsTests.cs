using System;
using System.Linq;
using System.Threading.Tasks;
using AurumPalace.Models;
using AurumPalace.Services;
using AurumPalace.Tests.Apoyo;
using AurumPalace.ViewModels;
using Xunit;

namespace AurumPalace.Tests
{
    /// <summary>
    /// ViewModels de la Fase 2 (bienvenida, acceso, menu e inicio) con servicios simulados:
    /// se prueba que muestran los errores, navegan y respetan el rol, sin pantallas ni Firebase real.
    /// </summary>
    public class AccesoViewModelsTests
    {
        private readonly AuthFalso _auth = new AuthFalso();
        private readonly BaseDatosFalsa _db = new BaseDatosFalsa();
        private readonly SesionService _sesion = new SesionService();
        private readonly NavegacionFalsa _navegacion = new NavegacionFalsa();
        private readonly PreferenciasFalsas _preferencias = new PreferenciasFalsas();

        private LoginRegisterViewModel CrearLogin() =>
            new LoginRegisterViewModel(new AccesoService(_auth, _db, _sesion), _navegacion, _preferencias);

        [Fact]
        public void Bienvenida_ComenzarSeHabilitaAlTerminarLaAnimacion()
        {
            var vm = new StartViewModel(_navegacion);

            Assert.False(vm.ComenzarCommand.CanExecute(null));
            vm.AnimacionTerminadaCommand.Execute(null);
            Assert.True(vm.ComenzarCommand.CanExecute(null));

            vm.ComenzarCommand.Execute(null);
            Assert.Equal(new[] { "Login" }, _navegacion.Destinos);
        }

        [Fact]
        public void CambiarModo_AlternaLoginYRegistro()
        {
            var vm = CrearLogin();

            vm.CambiarModoCommand.Execute(null);
            Assert.True(vm.EsRegistro);
            Assert.Equal("Crear cuenta", vm.Titulo);

            vm.CambiarModoCommand.Execute(null);
            Assert.False(vm.EsRegistro);
        }

        [Fact]
        public async Task Registro_ConCamposMal_MuestraErroresYNoLlamaAFirebase()
        {
            var vm = CrearLogin();
            vm.Usuario = "a b";
            vm.Correo = "malo";
            vm.Contrasena = "123";
            vm.Confirmacion = "456";

            await vm.RegistrarAsync();

            Assert.NotNull(vm.ErrorUsuario);
            Assert.NotNull(vm.ErrorNombres);
            Assert.NotNull(vm.ErrorCorreo);
            Assert.NotNull(vm.ErrorContrasena);
            Assert.NotNull(vm.ErrorConfirmacion);
            Assert.Empty(_auth.Cuentas);
            Assert.Empty(_navegacion.Destinos);
        }

        [Fact]
        public async Task Registro_Correcto_AbreElMenuComoAdministrador()
        {
            var vm = CrearLogin();
            vm.Usuario = "anap";
            vm.Nombres = "Ana";
            vm.Apellidos = "Pérez";
            vm.Correo = "ana@prueba.test";
            vm.Contrasena = "secreta123";
            vm.Confirmacion = "secreta123";

            await vm.RegistrarAsync();

            Assert.Null(vm.MensajeError);
            Assert.Equal(new[] { "Menu" }, _navegacion.Destinos);
            Assert.True(_sesion.EsAdmin);
            Assert.Null(vm.Contrasena);
        }

        [Fact]
        public async Task Login_ConError_MuestraMensajeEnEspanolYNoNavega()
        {
            var vm = CrearLogin();
            vm.Correo = "nadie@prueba.test";
            vm.Contrasena = "secreta123";

            await vm.IniciarSesionAsync();

            Assert.Equal("Correo o contraseña incorrectos.", vm.MensajeError);
            Assert.Empty(_navegacion.Destinos);
            Assert.False(vm.EstaOcupado);
        }

        [Fact]
        public async Task Login_Correcto_RecuerdaElCorreoSiSePidio()
        {
            var acceso = new AccesoService(_auth, _db, _sesion);
            await acceso.RegistrarAsync(new DatosRegistro
            {
                Usuario = "anap", Nombres = "Ana", Apellidos = "Pérez",
                Correo = "ana@prueba.test", Contrasena = "secreta123", Confirmacion = "secreta123",
            });
            acceso.CerrarSesion();
            var vm = CrearLogin();
            vm.Correo = "ana@prueba.test";
            vm.Contrasena = "secreta123";
            vm.RecordarCorreo = true;

            await vm.IniciarSesionAsync();

            Assert.Equal(new[] { "Menu" }, _navegacion.Destinos);
            Assert.Equal("ana@prueba.test", _preferencias.CorreoRecordado);
        }

        [Fact]
        public async Task Recuperar_EnviaElCorreoYAvisa()
        {
            var vm = CrearLogin();
            vm.Correo = "ana@prueba.test";

            await vm.RecuperarAsync();

            Assert.Equal(new[] { "ana@prueba.test" }, _auth.CorreosRecuperacion);
            Assert.NotNull(vm.MensajeExito);
        }

        [Fact]
        public void MostrarContrasena_CambiaOcultarContrasena()
        {
            var vm = CrearLogin();
            Assert.True(vm.OcultarContrasena);

            vm.MostrarContrasena = true;

            Assert.False(vm.OcultarContrasena);
        }

        [Fact]
        public void Menu_Administrador_TieneMantenimientoReportesYRespaldo()
        {
            var destinos = OpcionMenu.Crear(esAdmin: true).Select(o => o.Destino).ToList();

            Assert.Equal(new[] { Seccion.Inicio, Seccion.Mantenimiento, Seccion.Reportes, Seccion.Respaldo,
                                 Seccion.Integrantes, Seccion.CerrarSesion }, destinos);
        }

        [Fact]
        public void Menu_Cliente_TieneMisReservasYNoMantenimiento()
        {
            var destinos = OpcionMenu.Crear(esAdmin: false).Select(o => o.Destino).ToList();

            Assert.Equal(new[] { Seccion.Inicio, Seccion.MisReservas, Seccion.Integrantes, Seccion.CerrarSesion }, destinos);
        }

        [Fact]
        public async Task Menu_CerrarSesion_PreguntaYVuelveAlLogin()
        {
            IniciarComo(esAdmin: false);
            var dialogo = new DialogoFalso { Respuesta = true };
            var vm = new MenuPrincipalViewModel(_sesion, new AccesoService(_auth, _db, _sesion), _navegacion, dialogo);

            await vm.ElegirAsync(vm.Opciones.Last());

            Assert.Equal(1, dialogo.Preguntas);
            Assert.False(_sesion.EstaIniciada);
            Assert.Equal(new[] { "Login" }, _navegacion.Destinos);
        }

        [Fact]
        public async Task Menu_CerrarSesionCancelado_SigueDentro()
        {
            IniciarComo(esAdmin: true);
            var vm = new MenuPrincipalViewModel(_sesion, new AccesoService(_auth, _db, _sesion), _navegacion,
                new DialogoFalso { Respuesta = false });

            await vm.ElegirAsync(vm.Opciones.Last());

            Assert.True(_sesion.EstaIniciada);
            Assert.Empty(_navegacion.Destinos);
            Assert.Equal("Administrador", vm.Rol);
        }

        [Fact]
        public void Menu_ElegirOpcion_MuestraLaSeccion()
        {
            IniciarComo(esAdmin: true);
            var vm = new MenuPrincipalViewModel(_sesion, null, _navegacion, null);

            vm.OpcionSeleccionada = vm.Opciones.First(o => o.Destino == Seccion.Reportes);

            Assert.Equal(new[] { "Reportes" }, _navegacion.Destinos);
            Assert.Null(vm.OpcionSeleccionada);
        }

        [Theory]
        [InlineData(8, "Buenos días")]
        [InlineData(12, "Buenas tardes")]
        [InlineData(18, "Buenas tardes")]
        [InlineData(19, "Buenas noches")]
        [InlineData(3, "Buenas noches")]
        public void Saludo_SegunLaHora(int hora, string esperado)
        {
            Assert.Equal(esperado, Saludo.SegunHora(hora));
        }

        [Fact]
        public void Inicio_SaludaConElPrimerNombre()
        {
            IniciarComo(esAdmin: false);
            var vm = new InicioViewModel(_sesion, () => new DateTime(2026, 11, 20, 9, 0, 0));

            Assert.Equal("Buenos días, Ana", vm.SaludoTexto);
            Assert.Equal("Entraste como cliente.", vm.Rol);
        }

        private void IniciarComo(bool esAdmin)
        {
            _sesion.Iniciar(new RespuestaAuth { Uid = "u1", IdToken = "t1", RefreshToken = "r1", SegundosDeVida = 3600 });
            _sesion.AsignarUsuario(new Usuario { nombres = "Ana María", apellidos = "Pérez", is_admin = esAdmin });
        }
    }
}
