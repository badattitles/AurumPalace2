using Xamarin.Forms;
using Xamarin.Forms.Xaml;

// Compila el XAML al construir: los errores de las vistas aparecen al compilar y la app arranca mas rapido.
[assembly: XamlCompilation(XamlCompilationOptions.Compile)]

// Fuentes de marca embebidas. El alias es el nombre que usan los estilos (FontFamily).
[assembly: ExportFont("CinzelBold.ttf", Alias = "CinzelBold")]
[assembly: ExportFont("CinzelRegular.ttf", Alias = "CinzelRegular")]
[assembly: ExportFont("PlayfairItalic.ttf", Alias = "PlayfairItalic")]
