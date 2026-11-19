using AurumPalace.Core.Modelos;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AurumPalace.App.ViewModels;

/// <summary>
/// ViewModel de la pantalla de inicio. Por ahora solo entrega el título;
/// en la Fase 2 esta pantalla se convierte en la Entrada animada.
/// </summary>
public partial class InicioViewModel : ObservableObject
{
    /// <summary>Título grande de la pantalla ("Aurum Palace 2.0").</summary>
    public string Titulo => InfoApp.Titulo;

    /// <summary>Subtítulo descriptivo.</summary>
    public string Subtitulo => "Gestión hotelera de lujo";
}
