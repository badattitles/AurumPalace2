using AurumPalace.App.ViewModels;

namespace AurumPalace.App.Views;

/// <summary>Pantalla de inicio. El ViewModel llega por inyección de dependencias.</summary>
public partial class InicioPage : ContentPage
{
    public InicioPage(InicioViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
