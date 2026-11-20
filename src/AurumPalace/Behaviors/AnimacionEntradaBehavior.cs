using System;
using System.Threading.Tasks;
using System.Windows.Input;
using Xamarin.Forms;

namespace AurumPalace.Behaviors
{
    /// <summary>
    /// Animacion de entrada reutilizable: el elemento aparece (opacidad 0 a 1), crece desde EscalaInicial
    /// y sube desde Desplazamiento, despues de esperar Retraso milisegundos. Al terminar ejecuta AlTerminar.
    /// Va en un Behavior para que el code-behind de la pagina quede vacio (regla MVVM del proyecto).
    /// </summary>
    public class AnimacionEntradaBehavior : Behavior<VisualElement>
    {
        public static readonly BindableProperty AlTerminarProperty =
            BindableProperty.Create(nameof(AlTerminar), typeof(ICommand), typeof(AnimacionEntradaBehavior));

        /// <summary>Espera antes de empezar, en milisegundos.</summary>
        public int Retraso { get; set; }

        /// <summary>Duracion de la animacion, en milisegundos.</summary>
        public uint Duracion { get; set; } = 700;

        /// <summary>Escala de partida (1 = sin crecer).</summary>
        public double EscalaInicial { get; set; } = 1;

        /// <summary>Distancia desde la que sube el elemento (0 = sin desplazamiento).</summary>
        public double Desplazamiento { get; set; }

        /// <summary>Comando del ViewModel que se ejecuta al terminar (opcional).</summary>
        public ICommand AlTerminar
        {
            get => (ICommand)GetValue(AlTerminarProperty);
            set => SetValue(AlTerminarProperty, value);
        }

        private VisualElement _elemento;

        protected override void OnAttachedTo(VisualElement elemento)
        {
            base.OnAttachedTo(elemento);
            _elemento = elemento;

            // Los Behaviors no heredan el BindingContext: se copia el de la vista para poder enlazar AlTerminar.
            BindingContext = elemento.BindingContext;
            elemento.BindingContextChanged += AlCambiarContexto;

            elemento.Opacity = 0;
            elemento.Scale = EscalaInicial;
            elemento.TranslationY = Desplazamiento;
            Device.BeginInvokeOnMainThread(async () => await AnimarAsync(elemento));
        }

        protected override void OnDetachingFrom(VisualElement elemento)
        {
            elemento.BindingContextChanged -= AlCambiarContexto;
            _elemento = null;
            base.OnDetachingFrom(elemento);
        }

        private void AlCambiarContexto(object sender, EventArgs e) => BindingContext = _elemento?.BindingContext;

        private async Task AnimarAsync(VisualElement elemento)
        {
            await Task.Delay(Retraso);
            await Task.WhenAll(
                elemento.FadeTo(1, Duracion, Easing.CubicOut),
                elemento.ScaleTo(1, Duracion, Easing.CubicOut),
                elemento.TranslateTo(0, 0, Duracion, Easing.CubicOut));

            if (AlTerminar?.CanExecute(null) == true)
            {
                AlTerminar.Execute(null);
            }
        }
    }
}
