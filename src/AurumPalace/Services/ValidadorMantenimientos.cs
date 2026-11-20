using System;
using System.Collections.Generic;
using System.Linq;
using AurumPalace.Models;

namespace AurumPalace.Services
{
    /// <summary>
    /// Reglas de los formularios de mantenimiento (especificacion 3.4 y 5, puntos 7 y 8).
    /// Cada metodo recibe el registro que se quiere guardar y los OTROS registros del nodo (para revisar
    /// que no se repita el nombre) y devuelve campo -> mensaje. Vacio = se puede guardar.
    /// Esta fuera de los ViewModels para probar cada regla sola con xUnit.
    /// </summary>
    public static class ValidadorMantenimientos
    {
        public const string CampoNombre = "nombre";
        public const string CampoDescripcion = "descripcion";
        public const string CampoCategoria = "categoria";
        public const string CampoDomicilio = "domicilio";
        public const string CampoLocalidad = "localidad";
        public const string CampoProvincia = "provincia";
        public const string CampoCodPostal = "codpostal";
        public const string CampoTelefono = "telefono";
        public const string CampoAdministrador = "administrador_id";
        public const string CampoCapacidad = "capacidad";
        public const string CampoUsuario = "usuario";
        public const string CampoNombres = "nombres";
        public const string CampoApellidos = "apellidos";
        public const string CampoActivo = "is_active";
        public const string CampoEsAdmin = "is_admin";

        public const int CategoriaMinima = 1;
        public const int CategoriaMaxima = 5;
        public const int CapacidadMinima = 1;
        public const int CapacidadMaxima = 10;
        public const int LargoMaximoNombre = 60;
        public const int LargoMaximoDescripcion = 250;
        public const int DigitosTelefonoMinimo = 7;
        public const int DigitosTelefonoMaximo = 15;
        public const int DigitosCodPostal = 5;

        /// <summary>Administrador: nombre obligatorio.</summary>
        public static Dictionary<string, string> ValidarAdministrador(Administrador a)
        {
            var errores = new Dictionary<string, string>();
            ValidarNombre(a.nombre, "el nombre", errores);
            return errores;
        }

        /// <summary>
        /// Hotel: nombre unico, categoria 1-5, direccion completa, telefono de 7 a 15 digitos,
        /// codigo postal opcional (5 digitos) y un administrador que exista y este activo.
        /// </summary>
        public static Dictionary<string, string> ValidarHotel(Hotel h, IEnumerable<Hotel> otros, IEnumerable<Administrador> administradores)
        {
            var errores = new Dictionary<string, string>();

            if (ValidarNombre(h.nombre, "el nombre del hotel", errores) && Repetido(h.nombre, otros.Select(o => o.nombre)))
            {
                errores[CampoNombre] = "Ya existe un hotel con ese nombre.";
            }

            if ((h.descripcion ?? "").Trim().Length > LargoMaximoDescripcion)
            {
                errores[CampoDescripcion] = $"La descripción admite hasta {LargoMaximoDescripcion} caracteres.";
            }

            if (h.categoria < CategoriaMinima || h.categoria > CategoriaMaxima)
            {
                errores[CampoCategoria] = $"La categoría va de {CategoriaMinima} a {CategoriaMaxima} estrellas.";
            }

            Obligatorio(h.domicilio, CampoDomicilio, "Escribe el domicilio.", errores);
            Obligatorio(h.localidad, CampoLocalidad, "Escribe la localidad.", errores);
            Obligatorio(h.provincia, CampoProvincia, "Escribe la provincia.", errores);

            var codigo = (h.codpostal ?? "").Trim();
            if (codigo.Length > 0 && (codigo.Length != DigitosCodPostal || !codigo.All(char.IsDigit)))
            {
                errores[CampoCodPostal] = $"El código postal tiene {DigitosCodPostal} dígitos (o déjalo vacío).";
            }

            if (!TelefonoValido(h.telefono))
            {
                errores[CampoTelefono] = $"El teléfono debe tener de {DigitosTelefonoMinimo} a {DigitosTelefonoMaximo} dígitos.";
            }

            var administrador = administradores.FirstOrDefault(a => a.administrador_id == h.administrador_id);
            if (administrador == null || !administrador.is_active)
            {
                errores[CampoAdministrador] = "Elige un administrador activo.";
            }

            return errores;
        }

        /// <summary>Habitacion (tipo generico): nombre unico y capacidad de 1 a 10 personas.</summary>
        public static Dictionary<string, string> ValidarHabitacion(Habitacion h, IEnumerable<Habitacion> otras)
        {
            var errores = new Dictionary<string, string>();

            if (ValidarNombre(h.nombre, "el nombre de la habitación", errores) && Repetido(h.nombre, otras.Select(o => o.nombre)))
            {
                errores[CampoNombre] = "Ya existe una habitación con ese nombre.";
            }

            if (h.capacidad < CapacidadMinima || h.capacidad > CapacidadMaxima)
            {
                errores[CampoCapacidad] = $"La capacidad va de {CapacidadMinima} a {CapacidadMaxima} personas.";
            }

            return errores;
        }

        public const string CampoHotel = "hotel_id";
        public const string CampoHabitacion = "habitacion_id";
        public const string CampoPrecio = "precio";
        public const string CampoNumHabitaciones = "numhabitaciones";
        public const int NumHabitacionesMinimo = 1;
        public const int NumHabitacionesMaximo = 255;

        /// <summary>
        /// TipoHabitacion: hotel y habitacion existentes, un solo registro por par hotel + habitacion (es la
        /// clave compuesta), precio mayor que 0 y de 1 a 255 habitaciones (tinyint del documento).
        /// </summary>
        public static Dictionary<string, string> ValidarTipoHabitacion(
            TipoHabitacion t, IEnumerable<TipoHabitacion> otros, IEnumerable<Hotel> hoteles, IEnumerable<Habitacion> habitaciones)
        {
            var errores = new Dictionary<string, string>();

            if (!hoteles.Any(h => h.idhotel == t.hotel_id))
            {
                errores[CampoHotel] = "Elige el hotel.";
            }

            if (!habitaciones.Any(h => h.idhabitacion == t.habitacion_id))
            {
                errores[CampoHabitacion] = "Elige la habitación.";
            }
            else if (otros.Any(o => o.hotel_id == t.hotel_id && o.habitacion_id == t.habitacion_id))
            {
                errores[CampoHabitacion] = "Ese hotel ya tiene ese tipo de habitación. Edita el existente.";
            }

            if ((t.descripcion ?? "").Trim().Length > LargoMaximoDescripcion)
            {
                errores[CampoDescripcion] = $"La descripción admite hasta {LargoMaximoDescripcion} caracteres.";
            }

            if (t.precio <= 0)
            {
                errores[CampoPrecio] = "El precio por noche debe ser mayor que 0.";
            }

            if (t.numhabitaciones < NumHabitacionesMinimo || t.numhabitaciones > NumHabitacionesMaximo)
            {
                errores[CampoNumHabitaciones] = $"La cantidad de habitaciones va de {NumHabitacionesMinimo} a {NumHabitacionesMaximo}.";
            }

            return errores;
        }

        /// <summary>
        /// Usuario: las mismas reglas del registro (usuario de 3 a 20 sin espacios y unico; nombres y
        /// apellidos de al menos 2 letras). Ademas, quien edita su propio registro no puede desactivarse
        /// ni quitarse el permiso de administrador (se quedaria fuera de la app).
        /// </summary>
        public static Dictionary<string, string> ValidarUsuario(Usuario u, IEnumerable<Usuario> otros, string uidActual)
        {
            var errores = ValidadorAcceso.ValidarRegistro(new DatosRegistro
            {
                Usuario = u.usuario,
                Nombres = u.nombres,
                Apellidos = u.apellidos,
                Correo = u.correo,
                Contrasena = new string('x', ValidadorAcceso.LargoMinimoContrasena),
                Confirmacion = new string('x', ValidadorAcceso.LargoMinimoContrasena),
            });

            // Se renombran las claves al nombre del campo del modelo y se descarta el correo (no se edita aqui).
            var resultado = new Dictionary<string, string>();
            Copiar(errores, ValidadorAcceso.CampoUsuario, resultado, CampoUsuario);
            Copiar(errores, ValidadorAcceso.CampoNombres, resultado, CampoNombres);
            Copiar(errores, ValidadorAcceso.CampoApellidos, resultado, CampoApellidos);

            if (!resultado.ContainsKey(CampoUsuario) && Repetido(u.usuario, otros.Select(o => o.usuario)))
            {
                resultado[CampoUsuario] = "Ese nombre de usuario ya está en uso.";
            }

            if (u.IdFirebase != null && u.IdFirebase == uidActual)
            {
                if (!u.is_active)
                {
                    resultado[CampoActivo] = "No puedes desactivar tu propia cuenta.";
                }

                if (!u.is_admin)
                {
                    resultado[CampoEsAdmin] = "No puedes quitarte el permiso de administrador.";
                }
            }

            return resultado;
        }

        /// <summary>Cuenta solo los digitos; se permiten espacios, guiones, parentesis y un "+" al inicio.</summary>
        public static bool TelefonoValido(string telefono)
        {
            var texto = (telefono ?? "").Trim();
            var permitidos = texto.All(c => char.IsDigit(c) || c == ' ' || c == '-' || c == '(' || c == ')' || c == '+');
            var mas = texto.Count(c => c == '+');
            var digitos = texto.Count(char.IsDigit);
            return permitidos && (mas == 0 || (mas == 1 && texto[0] == '+'))
                && digitos >= DigitosTelefonoMinimo && digitos <= DigitosTelefonoMaximo;
        }

        /// <summary>Compara nombres sin importar mayusculas ni espacios de sobra.</summary>
        public static bool Repetido(string nombre, IEnumerable<string> existentes)
        {
            var limpio = Normalizar(nombre);
            return existentes.Any(e => Normalizar(e) == limpio);
        }

        private static string Normalizar(string texto) =>
            string.Join(" ", (texto ?? "").Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries)).ToUpperInvariant();

        /// <summary>Nombre con al menos 2 letras y hasta 60 caracteres. Devuelve true si es valido.</summary>
        private static bool ValidarNombre(string nombre, string queEs, Dictionary<string, string> errores)
        {
            var texto = (nombre ?? "").Trim();
            if (texto.Count(char.IsLetter) < 2)
            {
                errores[CampoNombre] = $"Escribe {queEs} (al menos 2 letras).";
                return false;
            }

            if (texto.Length > LargoMaximoNombre)
            {
                errores[CampoNombre] = $"El nombre admite hasta {LargoMaximoNombre} caracteres.";
                return false;
            }

            return true;
        }

        private static void Obligatorio(string valor, string campo, string mensaje, Dictionary<string, string> errores)
        {
            if (string.IsNullOrWhiteSpace(valor))
            {
                errores[campo] = mensaje;
            }
        }

        private static void Copiar(Dictionary<string, string> origen, string claveOrigen, Dictionary<string, string> destino, string claveDestino)
        {
            if (origen.TryGetValue(claveOrigen, out var mensaje))
            {
                destino[claveDestino] = mensaje;
            }
        }
    }
}
