using System.IO;
using System.Linq;
using AurumPalace.ViewModels;
using Xunit;

namespace AurumPalace.Tests
{
    /// <summary>
    /// Comprueba que la muestra de diseno ofrece 3 logos y los iconos pedidos, y que cada nombre
    /// corresponde a un dibujo real del proyecto Android (si falta uno, la imagen saldria en blanco).
    /// </summary>
    public class MuestraDisenoViewModelTests
    {
        [Fact]
        public void Ofrece3LogosY11IconosSinRepetir()
        {
            var vm = new MuestraDisenoViewModel();

            Assert.Equal(3, vm.Logos.Count);
            Assert.Equal(11, vm.Iconos.Count);
            var nombres = vm.Logos.Concat(vm.Iconos).Select(e => e.Recurso).ToList();
            Assert.Equal(nombres.Count, nombres.Distinct().Count());
            Assert.All(vm.Iconos, e => Assert.StartsWith("ic_", e.Recurso));
        }

        [Fact]
        public void CadaRecursoExisteEnElProyectoAndroid()
        {
            var carpeta = BuscarCarpetaDrawable();
            var vm = new MuestraDisenoViewModel();

            foreach (var e in vm.Logos.Concat(vm.Iconos))
                Assert.True(File.Exists(Path.Combine(carpeta, e.Recurso + ".xml")), "Falta el dibujo " + e.Recurso);
        }

        private static string BuscarCarpetaDrawable()
        {
            var dir = new DirectoryInfo(System.AppContext.BaseDirectory);
            while (dir != null && !File.Exists(Path.Combine(dir.FullName, "AurumPalace.sln")))
                dir = dir.Parent;
            Assert.NotNull(dir);
            return Path.Combine(dir.FullName, "src", "AurumPalace.Android", "Resources", "drawable");
        }
    }
}
