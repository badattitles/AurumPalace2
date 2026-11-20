using System.IO;
using Xunit;

namespace AurumPalace.Tests
{
    /// <summary>
    /// Comprueba que existen los dibujos que la app usa por nombre (logo, icono de la app e iconos del menu).
    /// Si falta uno, Xamarin no avisa al compilar: la imagen simplemente sale en blanco.
    /// </summary>
    public class RecursosAndroidTests
    {
        [Theory]
        [InlineData("drawable", "logo_aurum")]
        [InlineData("drawable", "ic_launcher")]
        [InlineData("drawable", "ic_launcher_frente")]
        [InlineData("drawable-anydpi-v26", "ic_launcher")]
        [InlineData("drawable", "ic_home")]
        [InlineData("drawable", "ic_settings")]
        [InlineData("drawable", "ic_user")]
        [InlineData("drawable", "ic_admin")]
        [InlineData("drawable", "ic_hotel")]
        [InlineData("drawable", "ic_bed")]
        [InlineData("drawable", "ic_door")]
        [InlineData("drawable", "ic_calendar")]
        [InlineData("drawable", "ic_report")]
        [InlineData("drawable", "ic_backup")]
        [InlineData("drawable", "ic_group")]
        [InlineData("drawable", "ic_logout")]
        public void ElDibujoExisteEnElProyectoAndroid(string carpeta, string nombre)
        {
            var ruta = Path.Combine(BuscarRecursos(), carpeta, nombre + ".xml");

            Assert.True(File.Exists(ruta), "Falta el dibujo " + carpeta + "/" + nombre);
        }

        /// <summary>Sube desde la carpeta de las pruebas hasta la raiz de la solucion.</summary>
        private static string BuscarRecursos()
        {
            var dir = new DirectoryInfo(System.AppContext.BaseDirectory);
            while (dir != null && !File.Exists(Path.Combine(dir.FullName, "AurumPalace.sln")))
                dir = dir.Parent;
            Assert.NotNull(dir);
            return Path.Combine(dir.FullName, "src", "AurumPalace.Android", "Resources");
        }
    }
}
