using AurumPalace.Services;
using Xunit;

namespace AurumPalace.Tests
{
    /// <summary>Reglas de los formularios de login y registro (especificacion 3.2).</summary>
    public class ValidadorAccesoTests
    {
        private static DatosRegistro Validos() => new DatosRegistro
        {
            Usuario = "anap",
            Nombres = "Ana",
            Apellidos = "Pérez",
            Correo = "ana@prueba.test",
            Contrasena = "secreta123",
            Confirmacion = "secreta123",
        };

        [Fact]
        public void RegistroValido_NoTieneErrores()
        {
            Assert.Empty(ValidadorAcceso.ValidarRegistro(Validos()));
        }

        [Theory]
        [InlineData("ab")]
        [InlineData("ana perez")]
        [InlineData("usuario-demasiado-largo-21")]
        [InlineData("")]
        public void UsuarioInvalido(string usuario)
        {
            var d = Validos();
            d.Usuario = usuario;

            Assert.Contains(ValidadorAcceso.CampoUsuario, ValidadorAcceso.ValidarRegistro(d).Keys);
        }

        [Fact]
        public void NombresYApellidosNecesitanDosLetras()
        {
            var d = Validos();
            d.Nombres = "A";
            d.Apellidos = " 1 ";

            var errores = ValidadorAcceso.ValidarRegistro(d);

            Assert.Contains(ValidadorAcceso.CampoNombres, errores.Keys);
            Assert.Contains(ValidadorAcceso.CampoApellidos, errores.Keys);
        }

        [Theory]
        [InlineData("sin-arroba.com")]
        [InlineData("a@b")]
        [InlineData("a b@c.com")]
        [InlineData(null)]
        public void CorreoInvalido(string correo)
        {
            var d = Validos();
            d.Correo = correo;

            Assert.Contains(ValidadorAcceso.CampoCorreo, ValidadorAcceso.ValidarRegistro(d).Keys);
        }

        [Fact]
        public void ContrasenaCortaYConfirmacionDistinta()
        {
            var d = Validos();
            d.Contrasena = "1234567";
            d.Confirmacion = "otra";

            var errores = ValidadorAcceso.ValidarRegistro(d);

            Assert.Contains(ValidadorAcceso.CampoContrasena, errores.Keys);
            Assert.Contains(ValidadorAcceso.CampoConfirmacion, errores.Keys);
        }

        [Fact]
        public void Login_PideCorreoValidoYContrasena()
        {
            Assert.Empty(ValidadorAcceso.ValidarLogin("ana@prueba.test", "x"));

            var errores = ValidadorAcceso.ValidarLogin("ana", "");
            Assert.Contains(ValidadorAcceso.CampoCorreo, errores.Keys);
            Assert.Contains(ValidadorAcceso.CampoContrasena, errores.Keys);
        }
    }
}
