using AurumPalace.Core.Modelos;

namespace AurumPalace.Core.Tests;

/// <summary>Pruebas de los datos fijos de la aplicación.</summary>
public class InfoAppTests
{
    [Fact]
    public void Titulo_UneNombreYVersion()
    {
        Assert.Equal("Aurum Palace 2.0", InfoApp.Titulo);
    }
}
