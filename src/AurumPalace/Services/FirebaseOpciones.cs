namespace AurumPalace.Services
{
    /// <summary>
    /// Datos para conectarse a Firebase. App.cs los llena con Secrets.cs; las pruebas usan valores falsos.
    /// Pasarlos por constructor (en vez de leer Secrets dentro de cada servicio) permite probar sin internet.
    /// </summary>
    public class FirebaseOpciones
    {
        public FirebaseOpciones(string apiKey, string databaseUrl, string nodoRaiz)
        {
            ApiKey = apiKey;
            DatabaseUrl = (databaseUrl ?? string.Empty).TrimEnd('/');
            NodoRaiz = nodoRaiz;
        }

        /// <summary>Clave de API web del proyecto (identifica el proyecto; no es una contrasena).</summary>
        public string ApiKey { get; }

        /// <summary>Direccion de Realtime Database, sin "/" al final.</summary>
        public string DatabaseUrl { get; }

        /// <summary>Nodo raiz donde viven los 6 nodos (ReservasHotel).</summary>
        public string NodoRaiz { get; }
    }
}
