using System.Windows.Input;
using AurumPalace.Services;
using Xamarin.Forms;

namespace AurumPalace.ViewModels
{
    /// <summary>
    /// ViewModel de la bienvenida (StartPage). La animacion de entrada la hace un Behavior en la vista;
    /// cuando termina, el Behavior ejecuta AnimacionTerminadaCommand y se habilita el boton COMENZAR,
    /// que lleva a LoginRegisterPage. El ViewModel no sabe nada de animaciones ni de paginas.
    /// </summary>
    public class StartViewModel : VistaModeloBase
    {
        private INavegacionService _navegacion;
        private string _estado;
        private bool _puedeComenzar;

        public StartViewModel() : this(null)
        {
        }

        public StartViewModel(INavegacionService navegacion)
        {
            _navegacion = navegacion;
            Titulo = "Bienvenida";
            Estado = "Toca COMENZAR para entrar";
            AnimacionTerminadaCommand = new Command(() => PuedeComenzar = true);
            ComenzarCommand = new Command(Comenzar, () => PuedeComenzar);
        }

        /// <summary>Texto bajo la marca.</summary>
        public string Estado
        {
            get => _estado;
            set => EstablecerPropiedad(ref _estado, value);
        }

        /// <summary>True cuando termino la animacion de entrada.</summary>
        public bool PuedeComenzar
        {
            get => _puedeComenzar;
            set
            {
                if (EstablecerPropiedad(ref _puedeComenzar, value))
                {
                    ((Command)ComenzarCommand).ChangeCanExecute();
                }
            }
        }

        /// <summary>Lo ejecuta el Behavior de animacion al terminar.</summary>
        public ICommand AnimacionTerminadaCommand { get; }

        /// <summary>Boton COMENZAR: abre el login.</summary>
        public ICommand ComenzarCommand { get; }

        private void Comenzar() => Servicio(ref _navegacion).IrALogin();
    }
}
