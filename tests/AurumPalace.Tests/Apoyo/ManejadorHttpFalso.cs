using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace AurumPalace.Tests.Apoyo
{
    /// <summary>
    /// Imita a Firebase en las pruebas: devuelve respuestas preparadas en orden y anota cada peticion
    /// (metodo, direccion y cuerpo) para poder revisarlas. Asi se prueban los servicios sin internet.
    /// </summary>
    public class ManejadorHttpFalso : HttpMessageHandler
    {
        private readonly Queue<(HttpStatusCode Codigo, string Json)> _respuestas = new Queue<(HttpStatusCode, string)>();

        public List<(HttpMethod Metodo, string Url, string Cuerpo)> Peticiones { get; } =
            new List<(HttpMethod, string, string)>();

        /// <summary>Si tiene valor, cada peticion lanza esta excepcion (imita una falla de red).</summary>
        public System.Exception Falla { get; set; }

        public ManejadorHttpFalso Responder(HttpStatusCode codigo, string json)
        {
            _respuestas.Enqueue((codigo, json));
            return this;
        }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage peticion, CancellationToken cancelacion)
        {
            var cuerpo = peticion.Content == null ? null : await peticion.Content.ReadAsStringAsync();
            Peticiones.Add((peticion.Method, peticion.RequestUri.ToString(), cuerpo));

            if (Falla != null)
            {
                throw Falla;
            }

            var (codigo, json) = _respuestas.Dequeue();
            return new HttpResponseMessage(codigo) { Content = new StringContent(json, Encoding.UTF8, "application/json") };
        }
    }
}
