using System;

namespace AurumPalace.Services
{
    /// <summary>
    /// Error de Firebase ya traducido. Los ViewModels muestran MensajeUsuario tal cual, sin conocer
    /// los codigos en ingles de Firebase.
    /// </summary>
    public class ErrorFirebaseException : Exception
    {
        public ErrorFirebaseException(string codigo, Exception interna = null)
            : base(TraductorErroresFirebase.Traducir(codigo), interna)
        {
            Codigo = codigo;
        }

        /// <summary>Codigo original de Firebase (por ejemplo EMAIL_EXISTS), util para depurar.</summary>
        public string Codigo { get; }

        /// <summary>Mensaje claro en espanol para mostrar al usuario.</summary>
        public string MensajeUsuario => Message;
    }
}
