namespace AurumPalace.Services
{
    /// <summary>Saludo segun la hora del dia, para la pantalla de Inicio.</summary>
    public static class Saludo
    {
        /// <summary>De 5:00 a 11:59 "Buenos días"; de 12:00 a 18:59 "Buenas tardes"; el resto "Buenas noches".</summary>
        public static string SegunHora(int hora)
        {
            if (hora >= 5 && hora < 12)
            {
                return "Buenos días";
            }

            return hora >= 12 && hora < 19 ? "Buenas tardes" : "Buenas noches";
        }
    }
}
