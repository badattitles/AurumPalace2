using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace AurumPalace.ViewModels
{
    /// <summary>
    /// Base de todos los ViewModels. Implementa INotifyPropertyChanged a mano para que la vista
    /// se actualice sola por Data Binding cada vez que cambia una propiedad. Se escribe sin librerias
    /// externas porque el documento del profesor evalua esta interfaz de forma explicita.
    /// </summary>
    public abstract class VistaModeloBase : INotifyPropertyChanged
    {
        private bool _estaOcupado;
        private string _titulo;

        /// <summary>Se dispara cuando cambia una propiedad; la vista lo escucha para refrescarse.</summary>
        public event PropertyChangedEventHandler PropertyChanged;

        /// <summary>Indica que hay una operacion en curso (por ejemplo, una llamada a Firebase).</summary>
        public bool EstaOcupado
        {
            get => _estaOcupado;
            set => EstablecerPropiedad(ref _estaOcupado, value);
        }

        /// <summary>Titulo de la pantalla que muestra este ViewModel.</summary>
        public string Titulo
        {
            get => _titulo;
            set => EstablecerPropiedad(ref _titulo, value);
        }

        /// <summary>
        /// Guarda el valor nuevo y avisa a la vista solo si de verdad cambio.
        /// Devuelve true si hubo cambio, para que el llamador pueda reaccionar.
        /// </summary>
        protected bool EstablecerPropiedad<T>(ref T campo, T valor, [CallerMemberName] string nombrePropiedad = null)
        {
            if (EqualityComparer<T>.Default.Equals(campo, valor))
            {
                return false;
            }

            campo = valor;
            NotificarCambio(nombrePropiedad);
            return true;
        }

        /// <summary>
        /// Devuelve el servicio recibido por el constructor (pruebas) o, si no hay, el registrado en
        /// el DependencyService de la app. Se pide al usarlo, no al crear el ViewModel, porque las
        /// vistas crean sus ViewModels en XAML con el constructor sin parametros.
        /// </summary>
        protected static T Servicio<T>(ref T campo) where T : class
        {
            return campo ?? (campo = Xamarin.Forms.DependencyService.Get<T>());
        }

        /// <summary>Avisa a la vista que una propiedad cambio (util para propiedades calculadas).</summary>
        protected void NotificarCambio([CallerMemberName] string nombrePropiedad = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nombrePropiedad));
        }
    }
}
