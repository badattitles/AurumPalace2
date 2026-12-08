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
    /// y tecnologias. Son datos fijos del proyecto, confirmados por el usuario el 8 de diciembre de 2026.
    /// </summary>
    public class IntegrantesViewModel : VistaModeloBase
    {
        public IntegrantesViewModel()
        {
            Titulo = "Integrantes";
        }

        public string Universidad => "Universidad Organización & Método (O&M)";
        public string Asignatura => "Programación de Dispositivos Móviles [506146]";
        public string Seccion => "0707";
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
