using System.Collections.Generic;
using System.Linq;

namespace AurumPalace.Services
{
    /// <summary>
    /// Genera los ids numericos (bigint) del documento: el mayor id existente + 1 (decision D21).
    /// Es simple y facil de explicar; con pocos usuarios a la vez no hay riesgo practico de choques.
    /// </summary>
    public static class GeneradorId
    {
        public static long Siguiente(IEnumerable<long> idsExistentes)
        {
            var ids = idsExistentes?.ToList() ?? new List<long>();
            return ids.Count == 0 ? 1 : ids.Max() + 1;
        }
    }
}
