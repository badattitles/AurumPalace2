using System;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Essentials;

namespace AurumPalace.Services
{
    /// <summary>
    /// Implementa IArchivoService con Xamarin.Essentials. Los archivos van a la carpeta PRIVADA de la app
    /// (FileSystem.AppDataDirectory; en Android: /data/user/0/com.aurumpalace.reservas/files/). Otras apps no
    /// la pueden leer y se borra al desinstalar la app. Para sacar un archivo del telefono se usa "Compartir".
    /// </summary>
    public class ArchivoService : IArchivoService
    {
        public Task<string> GuardarAsync(string carpeta, string nombre, string contenido, bool conBom)
        {
            try
            {
                var directorio = Path.Combine(FileSystem.AppDataDirectory, carpeta);
                Directory.CreateDirectory(directorio);
                var ruta = Path.Combine(directorio, nombre);
                File.WriteAllText(ruta, contenido ?? string.Empty, new UTF8Encoding(conBom));
                return Task.FromResult(ruta);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                throw new ErrorFirebaseException(TraductorErroresFirebase.ErrorArchivo, ex);
            }
        }

        public async Task CompartirAsync(string ruta, string titulo)
        {
            try
            {
                await Share.RequestAsync(new ShareFileRequest { Title = titulo, File = new ShareFile(ruta) });
            }
            catch (Exception ex)
            {
                throw new ErrorFirebaseException(TraductorErroresFirebase.ErrorCompartir, ex);
            }
        }
    }
}
