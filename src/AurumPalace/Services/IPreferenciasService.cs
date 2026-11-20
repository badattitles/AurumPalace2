namespace AurumPalace.Services
{
    /// <summary>Datos pequenos que se recuerdan entre usos de la app (nunca contrasenas ni tokens).</summary>
    public interface IPreferenciasService
    {
        /// <summary>Correo que se recuerda para el login; vacio si la persona no lo pidio.</summary>
        string CorreoRecordado { get; set; }
    }
}
