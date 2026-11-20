using System.Threading.Tasks;
using Xamarin.Forms;

namespace AurumPalace.Behaviors
{
    /// <summary>
    /// Transicion entre los formularios de login y registro (especificacion 3.2). La disparan los
    /// DataTriggers de LoginRegisterPage cuando cambia EsRegistro en el ViewModel:
    /// - Mostrar = false: el formulario gira en Y y se desvanece; luego se oculta.
    /// - Mostrar = true: espera a que salga el otro y aparece girando desde el lado contrario.
    /// </summary>
    public class TransicionFormularioAction : TriggerAction<VisualElement>
    {
        /// <summary>True para el formulario que entra; false para el que sale.</summary>
        public bool Mostrar { get; set; }

        /// <summary>Duracion de cada mitad de la transicion, en milisegundos.</summary>
        public uint Duracion { get; set; } = 260;

        protected override async void Invoke(VisualElement formulario)
        {
            if (Mostrar)
            {
                await Task.Delay((int)Duracion);
                formulario.RotationY = -90;
                formulario.Opacity = 0;
                formulario.IsVisible = true;
                await Task.WhenAll(
                    formulario.RotateYTo(0, Duracion, Easing.CubicOut),
                    formulario.FadeTo(1, Duracion, Easing.CubicOut));
            }
            else
            {
                await Task.WhenAll(
                    formulario.RotateYTo(90, Duracion, Easing.CubicIn),
                    formulario.FadeTo(0, Duracion, Easing.CubicIn));
                formulario.IsVisible = false;
                formulario.RotationY = 0;
            }
        }
    }
}
