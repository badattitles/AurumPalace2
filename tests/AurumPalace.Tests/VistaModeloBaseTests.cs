using System.Collections.Generic;
using AurumPalace.ViewModels;
using Xunit;

namespace AurumPalace.Tests
{
    /// <summary>
    /// Comprueba que la base MVVM avisa a la vista cuando cambia una propiedad (INotifyPropertyChanged),
    /// que es lo que hace funcionar el Data Binding en todas las pantallas.
    /// </summary>
    public class VistaModeloBaseTests
    {
        [Fact]
        public void CambiarPropiedad_AvisaConElNombreCorrecto()
        {
            var vm = new StartViewModel();
            var avisos = new List<string>();
            vm.PropertyChanged += (s, e) => avisos.Add(e.PropertyName);

            vm.Estado = "Otro estado";

            Assert.Equal(new[] { nameof(StartViewModel.Estado) }, avisos);
        }

        [Fact]
        public void AsignarElMismoValor_NoAvisa()
        {
            var vm = new StartViewModel();
            vm.EstaOcupado = true;
            var avisos = 0;
            vm.PropertyChanged += (s, e) => avisos++;

            vm.EstaOcupado = true;

            Assert.Equal(0, avisos);
        }

        [Fact]
        public void StartViewModel_TieneTituloYEstadoIniciales()
        {
            var vm = new StartViewModel();

            Assert.False(string.IsNullOrWhiteSpace(vm.Titulo));
            Assert.False(string.IsNullOrWhiteSpace(vm.Estado));
            Assert.False(vm.EstaOcupado);
        }
    }
}
