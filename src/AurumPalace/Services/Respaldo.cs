using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using AurumPalace.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace AurumPalace.Services
{
    /// <summary>Resultado de preparar un respaldo: el texto del archivo y cuantos registros trae cada nodo.</summary>
    public class ContenidoRespaldo
    {
        public string Json { get; set; }
        public Dictionary<string, int> Registros { get; set; }
        public int Total => Registros.Values.Sum();
    }

    /// <summary>
    /// Respaldo (backup) de la base: toma el JSON completo de ReservasHotel, lo deja legible (con sangria)
    /// y cuenta los registros de los 6 nodos. Solo LEE la base; restaurar no se hace aqui.
    /// </summary>
    public static class Respaldo
    {
        /// <summary>Los 6 nodos del documento, en el orden en que se muestran.</summary>
        public static readonly string[] NodosRespaldados =
        {
            Nodos.Usuario, Nodos.Administrador, Nodos.Hotel, Nodos.Habitacion, Nodos.TipoHabitacion, Nodos.Reserva,
        };

        /// <summary>Nombre del archivo pedido por la especificacion: ReservasHotel_aaaammdd_hhmm.json.</summary>
        public static string NombreArchivo(DateTime momento) =>
            $"ReservasHotel_{momento.ToString("yyyyMMdd_HHmm", CultureInfo.InvariantCulture)}.json";

        /// <summary>
        /// Revisa que el JSON descargado sea un objeto, lo formatea y cuenta los registros por nodo.
        /// Un nodo puede venir como objeto o como arreglo (Firebase usa arreglo si las claves son 1, 2, 3...);
        /// los huecos (null) no cuentan. Lanza ErrorFirebaseException si la base esta vacia o el JSON no sirve.
        /// </summary>
        public static ContenidoRespaldo Preparar(string json)
        {
            JToken raiz;
            try
            {
                raiz = string.IsNullOrWhiteSpace(json) ? null : JToken.Parse(json);
            }
            catch (JsonReaderException ex)
            {
                throw new ErrorFirebaseException(TraductorErroresFirebase.RespaldoInvalido, ex);
            }

            if (!(raiz is JObject objeto))
            {
                throw new ErrorFirebaseException(TraductorErroresFirebase.RespaldoVacio);
            }

            return new ContenidoRespaldo
            {
                Json = objeto.ToString(Formatting.Indented),
                Registros = NodosRespaldados.ToDictionary(n => n, n => Contar(objeto[n])),
            };
        }

        /// <summary>"3 usuarios · 1 administrador · ..." para mostrar en pantalla.</summary>
        public static string Resumen(ContenidoRespaldo contenido) => string.Join("\n", new[]
        {
            Linea(contenido, Nodos.Usuario, "usuario", "usuarios"),
            Linea(contenido, Nodos.Administrador, "administrador", "administradores"),
            Linea(contenido, Nodos.Hotel, "hotel", "hoteles"),
            Linea(contenido, Nodos.Habitacion, "habitación", "habitaciones"),
            Linea(contenido, Nodos.TipoHabitacion, "tipo de habitación", "tipos de habitación"),
            Linea(contenido, Nodos.Reserva, "reserva", "reservas"),
        });

        private static string Linea(ContenidoRespaldo c, string nodo, string singular, string plural) =>
            "• " + ViewModels.Formato.Cantidad(c.Registros[nodo], singular, plural);

        private static int Contar(JToken nodo)
        {
            switch (nodo)
            {
                case JObject obj:
                    return obj.Properties().Count(p => p.Value.Type != JTokenType.Null);
                case JArray arr:
                    return arr.Count(t => t.Type != JTokenType.Null);
                default:
                    return 0;
            }
        }
    }
}
