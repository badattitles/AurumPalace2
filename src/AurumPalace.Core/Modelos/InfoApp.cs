namespace AurumPalace.Core.Modelos;

/// <summary>
/// Datos fijos de la aplicación (nombre y versión).
/// Viven en Core para que cualquier pantalla y las pruebas usen el mismo texto.
/// </summary>
public static class InfoApp
{
    /// <summary>Nombre comercial del hotel.</summary>
    public const string NombreHotel = "Aurum Palace";

    /// <summary>Versión de esta app (la v1 fue Xamarin.Forms; esta es la 2.0 en .NET MAUI).</summary>
    public const string Version = "2.0";

    /// <summary>Título que se muestra en la pantalla de inicio: "Aurum Palace 2.0".</summary>
    public static string Titulo => $"{NombreHotel} {Version}";
}
