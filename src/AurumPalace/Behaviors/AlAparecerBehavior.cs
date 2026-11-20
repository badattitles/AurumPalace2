using System;
using System.Windows.Input;
using Xamarin.Forms;

namespace AurumPalace.Behaviors
{
    /// <summary>
    /// Ejecuta un comando del ViewModel cada vez que la pagina aparece (al abrirla y al volver a ella).
    /// Lo usan las listas de mantenimiento para refrescarse despues de guardar o eliminar, sin escribir
    /// codigo en el code-behind (regla MVVM del proyecto).
    /// </summary>
    public class AlAparecerBehavior : Behavior<Page>
    {
        public static readonly BindableProperty ComandoProperty =
            BindableProperty.Create(nameof(Comando), typeof(ICommand), typeof(AlAparecerBehavior));

        private Page _pagina;

        /// <summary>Comando que se ejecuta en cada aparicion.</summary>
        public ICommand Comando
        {
            get => (ICommand)GetValue(ComandoProperty);
            set => SetValue(ComandoProperty, value);
        }

        protected override void OnAttachedTo(Page pagina)
        {
            base.OnAttachedTo(pagina);
            _pagina = pagina;

            // Los Behaviors no heredan el BindingContext: se copia el de la pagina para poder enlazar Comando.
            BindingContext = pagina.BindingContext;
            pagina.BindingContextChanged += AlCambiarContexto;
            pagina.Appearing += AlAparecer;
        }

        protected override void OnDetachingFrom(Page pagina)
        {
            pagina.BindingContextChanged -= AlCambiarContexto;
            pagina.Appearing -= AlAparecer;
            _pagina = null;
            base.OnDetachingFrom(pagina);
        }

        private void AlCambiarContexto(object sender, EventArgs e) => BindingContext = _pagina?.BindingContext;

        private void AlAparecer(object sender, EventArgs e)
        {
            if (Comando?.CanExecute(null) == true)
            {
                Comando.Execute(null);
            }
        }
    }
}
