using System.Globalization;
using System.Linq;
using System.Text;

namespace AurumPalace.ViewModels
{
    /// <summary>Textos que se repiten en varias pantallas (estrellas, conteos, busqueda sin acentos).</summary>
    public static class Formato
    {
        /// <summary>Categoria en estrellas: 3 de 5 = "★★★☆☆".</summary>
        public static string Estrellas(int categoria, int maximo = 5)
        {
            var llenas = categoria < 0 ? 0 : categoria > maximo ? maximo : categoria;
            return new string('★', llenas) + new string('☆', maximo - llenas);
        }

        /// <summary>"1 hotel", "3 hoteles": elige singular o plural.</summary>
        public static string Cantidad(int cantidad, string singular, string plural) =>
            $"{cantidad} {(cantidad == 1 ? singular : plural)}";

        /// <summary>Simbolo de moneda que se muestra junto a los precios (pesos dominicanos, D35).</summary>
        public const string SimboloMoneda = "RD$";

        /// <summary>Precio para mostrar: 4500.5 = "RD$ 4,500.50".</summary>
        public static string Moneda(decimal valor) =>
            $"{SimboloMoneda} {valor.ToString("N2", CultureInfo.InvariantCulture)}";

        /// <summary>Fecha corta: 01/12/2026.</summary>
        public static string Fecha(System.DateTime fecha) => fecha.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);

        /// <summary>
        /// Lee un precio escrito por la persona. Acepta punto o coma decimal ("4500.50" o "4500,50") y
        /// separador de miles con coma ("4,500.50"). Devuelve null si no es un numero.
        /// </summary>
        public static decimal? LeerDecimal(string texto)
        {
            var limpio = (texto ?? "").Trim().Replace(SimboloMoneda, "").Replace(" ", "");
            if (limpio.Contains(",") && !limpio.Contains("."))
            {
                // Una sola coma con 1 o 2 decimales despues = coma decimal ("4500,5").
                var partes = limpio.Split(',');
                if (partes.Length == 2 && partes[1].Length <= 2)
                {
                    limpio = partes[0] + "." + partes[1];
                }
            }

            return decimal.TryParse(limpio, NumberStyles.Number, CultureInfo.InvariantCulture, out var valor)
                ? valor
                : (decimal?)null;
        }

        /// <summary>Lee un numero entero escrito por la persona; null si no lo es.</summary>
        public static int? LeerEntero(string texto) =>
            int.TryParse((texto ?? "").Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var valor)
                ? valor
                : (int?)null;

        /// <summary>
        /// Prepara un texto para buscar: sin acentos, en mayusculas y sin espacios de sobra.
        /// Asi "medico" encuentra "Médico".
        /// </summary>
        public static string ParaBuscar(string texto)
        {
            var descompuesto = (texto ?? "").Trim().Normalize(NormalizationForm.FormD);
            var sinAcentos = new string(descompuesto
                .Where(c => CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                .ToArray());
            return sinAcentos.Normalize(NormalizationForm.FormC).ToUpperInvariant();
        }
    }
}
