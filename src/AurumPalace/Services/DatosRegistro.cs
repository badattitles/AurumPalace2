namespace AurumPalace.Services
{
    /// <summary>
    /// Lo que la persona escribe en el formulario de registro. No es un nodo de Firebase:
    /// con estos datos AccesoService crea la cuenta en Auth y el registro del nodo usuario.
    /// La contrasena solo viaja a Firebase Auth; nunca se guarda en la base.
    /// </summary>
    public class DatosRegistro
    {
        public string Usuario { get; set; }
        public string Nombres { get; set; }
        public string Apellidos { get; set; }
        public string Correo { get; set; }
        public string Contrasena { get; set; }
        public string Confirmacion { get; set; }
    }
}
