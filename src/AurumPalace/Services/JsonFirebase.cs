using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace AurumPalace.Services
{
    /// <summary>
    /// Formato JSON comun para hablar con Firebase: fechas como "2026-12-01T00:00:00" (hora local de
    /// Republica Dominicana, sin zona) y sin campos nulos. Tambien lee los mensajes de error de Firebase.
    /// </summary>
    public static class JsonFirebase
    {
        public static readonly JsonSerializerSettings Opciones = new JsonSerializerSettings
        {
            DateFormatString = "yyyy-MM-ddTHH:mm:ss",
            DateTimeZoneHandling = DateTimeZoneHandling.Unspecified,
            NullValueHandling = NullValueHandling.Ignore,
        };

        public static string Escribir(object valor) => JsonConvert.SerializeObject(valor, Opciones);

        public static T Leer<T>(string json) => JsonConvert.DeserializeObject<T>(json, Opciones);

        /// <summary>
        /// Saca el codigo de error de una respuesta de Firebase. Auth responde {"error":{"message":"CODIGO"}};
        /// la base responde {"error":"texto"}. Si no se entiende, devuelve null.
        /// </summary>
        public static string LeerCodigoError(string json)
        {
            try
            {
                var error = JObject.Parse(json)["error"];
                if (error == null)
                {
                    return null;
                }

                return error.Type == JTokenType.Object ? (string)error["message"] : (string)error;
            }
            catch (JsonException)
            {
                return null;
            }
        }
    }
}
