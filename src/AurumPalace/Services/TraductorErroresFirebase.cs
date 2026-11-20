using System;
using System.Collections.Generic;

namespace AurumPalace.Services
{
    /// <summary>
    /// Convierte los codigos de error de Firebase (en ingles) en mensajes claros en espanol.
    /// Esta separado para poder probarlo y para que todos los mensajes esten en un solo lugar.
    /// </summary>
    public static class TraductorErroresFirebase
    {
        /// <summary>Codigo propio cuando no hay internet.</summary>
        public const string SinConexion = "SIN_CONEXION";

        /// <summary>Codigo propio cuando Firebase tarda mas de 30 segundos.</summary>
        public const string TiempoAgotado = "TIEMPO_AGOTADO";

        /// <summary>Codigo propio cuando se pide algo que exige sesion y no la hay.</summary>
        public const string SinSesion = "SIN_SESION";

        /// <summary>Codigo propio: la cuenta existe en Auth pero no tiene registro en el nodo usuario.</summary>
        public const string SinPerfil = "SIN_PERFIL";

        /// <summary>Codigo propio: el usuario tiene is_active = false.</summary>
        public const string CuentaInactiva = "CUENTA_INACTIVA";

        /// <summary>Codigo propio: ya existe ese nombre de usuario.</summary>
        public const string UsuarioRepetido = "USUARIO_REPETIDO";

        /// <summary>Codigo propio: la base esta vacia y no hay nada que respaldar.</summary>
        public const string RespaldoVacio = "RESPALDO_VACIO";

        /// <summary>Codigo propio: Firebase devolvio algo que no es JSON valido.</summary>
        public const string RespaldoInvalido = "RESPALDO_INVALIDO";

        /// <summary>Codigo propio: no se pudo guardar o compartir un archivo en el telefono.</summary>
        public const string ErrorArchivo = "ERROR_ARCHIVO";

        /// <summary>Codigo propio: Android no pudo abrir la hoja de Compartir.</summary>
        public const string ErrorCompartir = "ERROR_COMPARTIR";

        public const string MensajeGenerico = "Ocurrió un error inesperado. Inténtalo de nuevo.";

        private static readonly Dictionary<string, string> Mensajes = new Dictionary<string, string>
        {
            // Autenticacion
            ["EMAIL_EXISTS"] = "Ya existe una cuenta con ese correo.",
            ["EMAIL_NOT_FOUND"] = "Correo o contraseña incorrectos.",
            ["INVALID_PASSWORD"] = "Correo o contraseña incorrectos.",
            ["INVALID_LOGIN_CREDENTIALS"] = "Correo o contraseña incorrectos.",
            ["INVALID_EMAIL"] = "El correo no tiene un formato válido.",
            ["MISSING_PASSWORD"] = "Escribe la contraseña.",
            ["MISSING_EMAIL"] = "Escribe el correo.",
            ["WEAK_PASSWORD"] = "La contraseña es muy débil: usa al menos 8 caracteres.",
            ["USER_DISABLED"] = "Esta cuenta está desactivada. Habla con un administrador.",
            ["TOO_MANY_ATTEMPTS_TRY_LATER"] = "Demasiados intentos. Espera unos minutos y vuelve a probar.",
            ["OPERATION_NOT_ALLOWED"] = "El acceso con correo y contraseña no está activado en Firebase.",
            ["TOKEN_EXPIRED"] = "Tu sesión expiró. Inicia sesión de nuevo.",
            ["INVALID_REFRESH_TOKEN"] = "Tu sesión expiró. Inicia sesión de nuevo.",
            ["INVALID_ID_TOKEN"] = "Tu sesión expiró. Inicia sesión de nuevo.",
            ["USER_NOT_FOUND"] = "La cuenta ya no existe.",
            ["API_KEY_INVALID"] = "La configuración de Firebase no es válida (clave de API).",
            // Base de datos
            ["Permission denied"] = "No tienes permiso para esta operación.",
            ["Auth token is expired"] = "Tu sesión expiró. Inicia sesión de nuevo.",
            // Propios de la app
            [SinConexion] = "No hay conexión a internet. Revisa la red e inténtalo de nuevo.",
            [TiempoAgotado] = "Firebase tardó demasiado en responder. Inténtalo de nuevo.",
            [SinSesion] = "Debes iniciar sesión para continuar.",
            [SinPerfil] = "Tu cuenta no tiene datos de usuario. Habla con un administrador.",
            [CuentaInactiva] = "Tu cuenta está desactivada. Habla con un administrador.",
            [UsuarioRepetido] = "Ese nombre de usuario ya está en uso. Elige otro.",
            [RespaldoVacio] = "La base de datos está vacía: no hay nada que respaldar.",
            [RespaldoInvalido] = "Firebase devolvió datos que no se pueden leer. Inténtalo de nuevo.",
            [ErrorArchivo] = "No se pudo guardar el archivo en el teléfono. Revisa el espacio libre e inténtalo de nuevo.",
            [ErrorCompartir] = "No se pudo abrir Compartir. El archivo quedó guardado en el teléfono; inténtalo de nuevo.",
        };

        /// <summary>
        /// Devuelve el mensaje en espanol. Firebase a veces agrega detalles despues de " : "
        /// (por ejemplo "WEAK_PASSWORD : Password should be..."); solo se usa la parte del codigo.
        /// </summary>
        public static string Traducir(string codigo)
        {
            if (string.IsNullOrWhiteSpace(codigo))
            {
                return MensajeGenerico;
            }

            var limpio = codigo.Split(new[] { " : " }, StringSplitOptions.None)[0].Trim();
            return Mensajes.TryGetValue(limpio, out var mensaje) ? mensaje : MensajeGenerico;
        }
    }
}
