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
