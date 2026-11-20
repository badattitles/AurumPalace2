using System.Threading.Tasks;

namespace AurumPalace.Services
{
    /// <summary>
    /// Guarda archivos en el telefono y los comparte (correo, Drive, WhatsApp...). Los ViewModels de Reportes
    /// y Respaldo lo usan por esta interfaz, asi las pruebas no escriben archivos de verdad.
    /// </summary>
    public interface IArchivoService
    {
        /// <summary>
        /// Guarda el texto en la carpeta privada de la app, dentro de la subcarpeta indicada, y devuelve la ruta
        /// completa. conBom = true agrega la marca UTF-8 que Excel necesita para leer bien los acentos del CSV.
        /// </summary>
        Task<string> GuardarAsync(string carpeta, string nombre, string contenido, bool conBom);

        /// <summary>Abre la hoja de "Compartir" de Android con el archivo.</summary>
        Task CompartirAsync(string ruta, string titulo);
    }
}
