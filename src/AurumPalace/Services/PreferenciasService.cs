using Xamarin.Essentials;

namespace AurumPalace.Services
{
    /// <summary>Guarda las preferencias con Xamarin.Essentials.Preferences (almacenamiento local del telefono).</summary>
    public class PreferenciasService : IPreferenciasService
    {
        private const string ClaveCorreo = "correo_recordado";

        public string CorreoRecordado
        {
            get => Preferences.Get(ClaveCorreo, string.Empty);
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    Preferences.Remove(ClaveCorreo);
                }
                else
                {
                    Preferences.Set(ClaveCorreo, value);
                }
            }
        }
    }
}
