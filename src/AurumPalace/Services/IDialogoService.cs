using System.Threading.Tasks;

namespace AurumPalace.Services
{
    /// <summary>Mensajes y confirmaciones al usuario, sin que el ViewModel toque la pagina.</summary>
    public interface IDialogoService
    {
        /// <summary>Pregunta si/no. Devuelve true si la persona acepta.</summary>
        Task<bool> ConfirmarAsync(string titulo, string mensaje, string aceptar, string cancelar);
    }
}
