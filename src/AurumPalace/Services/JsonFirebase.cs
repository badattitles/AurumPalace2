using System.Collections.Generic;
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
        /// Lee un nodo completo como diccionario clave -> registro. Firebase devuelve un ARREGLO (no un objeto)
        /// cuando las claves son numeros seguidos (1, 2, 3...), con null en las posiciones vacias: por ejemplo
        /// [null, {hotel 1}, {hotel 2}]. Aqui se aceptan las dos formas y se saltan los null.
        /// </summary>
        public static Dictionary<string, T> LeerNodo<T>(string json)
        {
            var resultado = new Dictionary<string, T>();
            var token = string.IsNullOrWhiteSpace(json) ? null : JToken.Parse(json);
            var serializador = JsonSerializer.Create(Opciones);

            if (token is JArray arreglo)
            {
                for (var i = 0; i < arreglo.Count; i++)
                {
                    if (arreglo[i].Type != JTokenType.Null)
                    {
                        resultado[i.ToString()] = arreglo[i].ToObject<T>(serializador);
                    }
                }
            }
            else if (token is JObject objeto)
            {
                foreach (var propiedad in objeto.Properties())
                {
                    if (propiedad.Value.Type != JTokenType.Null)
                    {
                        resultado[propiedad.Name] = propiedad.Value.ToObject<T>(serializador);
                    }
                }
            }

            return resultado;
        }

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
