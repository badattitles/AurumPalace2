using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using AurumPalace.Models;

namespace AurumPalace.Services
{
    /// <summary>
    /// Convierte el reporte de reservas en texto CSV (valores separados por comas) para abrirlo en Excel.
    /// Los numeros van con punto decimal y las fechas como aaaa-mm-dd, asi no dependen del idioma del telefono.
    /// </summary>
    public static class ExportadorCsv
    {
        /// <summary>Columnas del archivo, en orden.</summary>
        public static readonly string[] Encabezados =
        {
            "idreserva", "hotel", "habitacion", "fechainicio", "fechafin", "noches",
            "ocupacion", "cantidad", "nombretomador", "cliente", "precio",
        };

        /// <summary>Nombre del archivo con fecha y hora: Reporte_aaaammdd_hhmm.csv.</summary>
        public static string NombreArchivo(DateTime momento) =>
            $"Reporte_{momento.ToString("yyyyMMdd_HHmm", CultureInfo.InvariantCulture)}.csv";

        /// <summary>
        /// Arma el CSV. Los diccionarios traducen los ids a nombres (hotel, habitacion y cliente);
        /// si un id no aparece, se escribe el numero.
        /// </summary>
        public static string Generar(IEnumerable<Reserva> reservas, IDictionary<long, string> hoteles,
            IDictionary<long, string> habitaciones, IDictionary<long, string> clientes)
        {
            var texto = new StringBuilder();
            texto.Append(Linea(Encabezados));
            foreach (var r in reservas ?? Enumerable.Empty<Reserva>())
            {
                texto.Append(Linea(new[]
                {
                    r.idreserva.ToString(CultureInfo.InvariantCulture),
                    Nombre(hoteles, r.hotel_id),
                    Nombre(habitaciones, r.habitacion_id),
                    r.fechainicio.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                    r.fechafin.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                    ReglasReserva.Noches(r.fechainicio, r.fechafin).ToString(CultureInfo.InvariantCulture),
                    r.ocupacion.ToString(CultureInfo.InvariantCulture),
                    r.cantidad.ToString(CultureInfo.InvariantCulture),
                    r.nombretomador,
                    Nombre(clientes, r.cliente_id),
                    r.precio.ToString("0.00", CultureInfo.InvariantCulture),
                }));
            }

            return texto.ToString();
        }

        /// <summary>
        /// Prepara un valor para el CSV: lo pone entre comillas si tiene coma, comillas o salto de linea,
        /// y anula las formulas (un texto que empieza con = + - @ se abriria como formula en Excel).
        /// </summary>
        public static string Campo(string valor)
        {
            var texto = valor ?? string.Empty;
            if (texto.Length > 0 && "=+-@".IndexOf(texto[0]) >= 0 && !EsNumero(texto))
            {
                texto = "'" + texto;
            }

            var necesitaComillas = texto.IndexOfAny(new[] { ',', '"', '\n', '\r' }) >= 0;
            return necesitaComillas ? "\"" + texto.Replace("\"", "\"\"") + "\"" : texto;
        }

        private static string Linea(IEnumerable<string> valores) => string.Join(",", valores.Select(Campo)) + "\r\n";

        private static string Nombre(IDictionary<long, string> nombres, long id) =>
            nombres != null && nombres.TryGetValue(id, out var nombre) ? nombre : id.ToString(CultureInfo.InvariantCulture);

        private static bool EsNumero(string texto) =>
            decimal.TryParse(texto, NumberStyles.Number, CultureInfo.InvariantCulture, out _);
    }
}
