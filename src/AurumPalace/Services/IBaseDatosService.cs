using System.Collections.Generic;
using System.Threading.Tasks;

namespace AurumPalace.Services
{
    /// <summary>
    /// Operaciones CRUD sobre los nodos de Firebase Realtime Database (dentro de ReservasHotel).
    /// Es generico: el mismo codigo sirve para los 6 nodos. Lanza ErrorFirebaseException en espanol.
    /// </summary>
    public interface IBaseDatosService
    {
        /// <summary>Lee todo un nodo. La llave del diccionario es la clave de cada registro.</summary>
        Task<Dictionary<string, T>> ObtenerTodosAsync<T>(string nodo);

        /// <summary>Lee un registro; devuelve null si no existe.</summary>
        Task<T> ObtenerAsync<T>(string nodo, string clave) where T : class;

        /// <summary>Crea o reemplaza un registro (PUT).</summary>
        Task GuardarAsync<T>(string nodo, string clave, T entidad);

        /// <summary>Borra un registro.</summary>
        Task EliminarAsync(string nodo, string clave);

        /// <summary>Descarga toda la base ReservasHotel como JSON (para el respaldo).</summary>
        Task<string> ObtenerTodoJsonAsync();
    }
}
