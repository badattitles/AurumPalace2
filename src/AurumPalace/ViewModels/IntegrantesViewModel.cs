using System.Collections.Generic;

namespace AurumPalace.ViewModels
{
    /// <summary>Una persona del grupo, para la lista de Integrantes.</summary>
    public class Integrante
    {
        public Integrante(string nombre, string matricula)
        {
            Nombre = nombre;
            Matricula = matricula;
        }

        public string Nombre { get; }
        public string Matricula { get; }
    }

    /// <summary>
    /// Pantalla Integrantes (especificacion 3.3): universidad, asignatura, seccion, profesor, integrantes
    /// y tecnologias. Son datos fijos del proyecto. Universidad y asignatura aun no estan confirmadas:
    /// se muestra un texto provisional claro (Pendiente) hasta tenerlas.
    /// </summary>
    public class IntegrantesViewModel : VistaModeloBase
    {
        /// <summary>Texto provisional mientras falte un dato oficial.</summary>
        public const string Pendiente = "Pendiente de confirmar";

        public IntegrantesViewModel()
        {
            Titulo = "Integrantes";
        }

        public string Universidad => Pendiente;
        public string Asignatura => Pendiente;
        public string Seccion => "707";
        public string Profesor => "Daniel Germán C. Elvin";
        public string Proyecto => "Sistema de Reservación Hotelera (Aurum Palace 2.0)";

        public IReadOnlyList<Integrante> Integrantes { get; } = new[]
        {
            new Integrante("Oliver Tejeda", "24-SISN-1-042"),
            new Integrante("David Matos", "23-EIST-1-062"),
        };

        public IReadOnlyList<string> Tecnologias { get; } = new[]
        {
            "Xamarin.Forms 5 y Xamarin.Essentials (C# y XAML)",
            "Patrón MVVM con Data Binding",
            "Firebase Authentication y Realtime Database (API REST)",
            "Android (API 33)",
            "Pruebas automáticas con xUnit",
        };
    }
}
