using Xamarin.Forms;

namespace AurumPalace.Resources
{
    /// <summary>
    /// Diccionario con todo el tema de marca. Tiene clase propia para que App.cs pueda cargarlo
    /// con "new Tema()"; aqui solo se carga el XAML.
    /// </summary>
    public partial class Tema : ResourceDictionary
    {
        public Tema()
        {
            InitializeComponent();
        }
    }
}
