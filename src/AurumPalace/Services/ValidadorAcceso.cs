using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace AurumPalace.Services
{
    /// <summary>
    /// Reglas de los formularios de login y registro (especificacion 3.2). Devuelve un diccionario
    /// campo -> mensaje; si esta vacio, el formulario es valido. Esta fuera del ViewModel para probarlo solo.
    /// </summary>
    public static class ValidadorAcceso
    {
        public const string CampoUsuario = "Usuario";
        public const string CampoNombres = "Nombres";
        public const string CampoApellidos = "Apellidos";
        public const string CampoCorreo = "Correo";
        public const string CampoContrasena = "Contrasena";
        public const string CampoConfirmacion = "Confirmacion";

        public const int LargoMinimoContrasena = 8;

        private static readonly Regex FormatoCorreo = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");

        /// <summary>Login: correo con formato valido y contrasena escrita.</summary>
        public static Dictionary<string, string> ValidarLogin(string correo, string contrasena)
        {
            var errores = new Dictionary<string, string>();
            ValidarCorreo(correo, errores);
            if (string.IsNullOrEmpty(contrasena))
            {
                errores[CampoContrasena] = "Escribe la contraseña.";
            }

            return errores;
        }

        /// <summary>Registro: todas las reglas de la especificacion, salvo la unicidad (esa la revisa Firebase).</summary>
        public static Dictionary<string, string> ValidarRegistro(DatosRegistro d)
        {
            var errores = new Dictionary<string, string>();

            var usuario = (d.Usuario ?? "").Trim();
            if (usuario.Length < 3 || usuario.Length > 20 || usuario.Any(char.IsWhiteSpace))
            {
                errores[CampoUsuario] = "El usuario debe tener de 3 a 20 caracteres, sin espacios.";
            }

            if (CuentaLetras(d.Nombres) < 2)
            {
                errores[CampoNombres] = "Escribe tus nombres (al menos 2 letras).";
            }

            if (CuentaLetras(d.Apellidos) < 2)
            {
                errores[CampoApellidos] = "Escribe tus apellidos (al menos 2 letras).";
            }

            ValidarCorreo(d.Correo, errores);

            if ((d.Contrasena ?? "").Length < LargoMinimoContrasena)
            {
                errores[CampoContrasena] = $"La contraseña debe tener al menos {LargoMinimoContrasena} caracteres.";
            }

            if (d.Confirmacion != d.Contrasena)
            {
                errores[CampoConfirmacion] = "Las contraseñas no coinciden.";
            }

            return errores;
        }

        private static void ValidarCorreo(string correo, Dictionary<string, string> errores)
        {
            if (!FormatoCorreo.IsMatch((correo ?? "").Trim()))
            {
                errores[CampoCorreo] = "Escribe un correo válido (ejemplo: nombre@dominio.com).";
            }
        }

        private static int CuentaLetras(string texto) => (texto ?? "").Count(char.IsLetter);
    }
}
