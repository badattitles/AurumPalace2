using System.Threading.Tasks;
using AurumPalace.Services;
using Xamarin.Forms;

namespace AurumPalace.Views
{
    /// <summary>Implementa IDialogoService con los cuadros de dialogo de Xamarin.Forms (DisplayAlert).</summary>
    public class DialogoService : IDialogoService
    {
        public Task<bool> ConfirmarAsync(string titulo, string mensaje, string aceptar, string cancelar) =>
            Application.Current.MainPage.DisplayAlert(titulo, mensaje, aceptar, cancelar);

        public Task AvisarAsync(string titulo, string mensaje) =>
            Application.Current.MainPage.DisplayAlert(titulo, mensaje, "Aceptar");
    }
}
