using System;
using AurumPalace.Services;
using Xunit;

namespace AurumPalace.Tests
{
    /// <summary>
    /// Pruebas de las piezas pequenas de los servicios: traduccion de errores, generador de ids y sesion.
    /// </summary>
    public class ServiciosBasicosTests
    {
        [Theory]
        [InlineData("EMAIL_EXISTS", "Ya existe una cuenta con ese correo.")]
        [InlineData("INVALID_LOGIN_CREDENTIALS", "Correo o contraseña incorrectos.")]
        [InlineData("WEAK_PASSWORD : Password should be at least 6 characters", "La contraseña es muy débil: usa al menos 8 caracteres.")]
        [InlineData("Permission denied", "No tienes permiso para esta operación.")]
        [InlineData("CODIGO_DESCONOCIDO", TraductorErroresFirebase.MensajeGenerico)]
        [InlineData(null, TraductorErroresFirebase.MensajeGenerico)]
        public void Traductor_DevuelveMensajesEnEspanol(string codigo, string esperado)
        {
            Assert.Equal(esperado, TraductorErroresFirebase.Traducir(codigo));
        }

        [Fact]
        public void LeerCodigoError_EntiendeAuthYBaseDeDatos()
        {
            Assert.Equal("EMAIL_EXISTS", JsonFirebase.LeerCodigoError("{\"error\":{\"code\":400,\"message\":\"EMAIL_EXISTS\"}}"));
            Assert.Equal("Permission denied", JsonFirebase.LeerCodigoError("{\"error\":\"Permission denied\"}"));
            Assert.Null(JsonFirebase.LeerCodigoError("esto no es json"));
        }

        [Fact]
        public void GeneradorId_EmpiezaEnUnoYLuegoSumaUnoAlMayor()
        {
            Assert.Equal(1, GeneradorId.Siguiente(new long[0]));
            Assert.Equal(1, GeneradorId.Siguiente(null));
            Assert.Equal(8, GeneradorId.Siguiente(new long[] { 3, 7, 5 }));
        }

        [Fact]
        public void Sesion_IniciarYCerrar()
        {
            var sesion = new SesionService();
            var avisos = 0;
            sesion.SesionCambiada += (s, e) => avisos++;

            sesion.Iniciar(new RespuestaAuth { Uid = "u1", IdToken = "t1", RefreshToken = "r1", SegundosDeVida = 3600 });
            Assert.True(sesion.EstaIniciada);
            Assert.Equal("u1", sesion.Uid);
            Assert.False(sesion.EsAdmin);

            sesion.AsignarUsuario(new AurumPalace.Models.Usuario { is_admin = true });
            Assert.True(sesion.EsAdmin);

            sesion.Cerrar();
            Assert.False(sesion.EstaIniciada);
            Assert.Null(sesion.Usuario);
            Assert.Equal(3, avisos);
        }

        [Fact]
        public void Sesion_DetectaTokenPorVencer()
        {
            var ahora = new DateTime(2026, 11, 20, 12, 0, 0, DateTimeKind.Utc);
            var sesion = new SesionService(() => ahora);
            sesion.Iniciar(new RespuestaAuth { Uid = "u1", IdToken = "t1", RefreshToken = "r1", SegundosDeVida = 3600 });

            Assert.False(sesion.TokenPorVencer);

            ahora = ahora.AddMinutes(59.5);
            Assert.True(sesion.TokenPorVencer);
        }
    }
}
