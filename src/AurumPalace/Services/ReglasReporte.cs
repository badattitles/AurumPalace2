using System;
using System.Collections.Generic;
using System.Linq;
using AurumPalace.Models;
using AurumPalace.ViewModels;

namespace AurumPalace.Services
{
    /// <summary>
    /// Filtros elegidos en la pantalla Reportes. Lo que queda en null (o vacio) no filtra.
    /// </summary>
    public class FiltroReporte
    {
        /// <summary>Solo las reservas de este hotel (null = todos los hoteles).</summary>
        public long? HotelId { get; set; }

        /// <summary>Primer dia del rango (null = sin rango de fechas).</summary>
        public DateTime? Desde { get; set; }

        /// <summary>Ultimo dia del rango, incluido.</summary>
        public DateTime? Hasta { get; set; }

        /// <summary>Texto que se busca en el nombre del tomador o en el usuario cliente.</summary>
        public string Cliente { get; set; }
    }

    /// <summary>Totales que se muestran al pie del reporte.</summary>
    public class TotalesReporte
    {
        public int Reservas { get; set; }
        public int Noches { get; set; }
        public decimal Monto { get; set; }
    }

    /// <summary>
    /// Reglas del reporte de reservas (especificacion 3.5): filtrar por hotel, rango de fechas y cliente,
    /// ordenar como historial y sumar los totales. No toca Firebase: recibe las listas ya leidas, asi se prueba solo.
    /// </summary>
    public static class ReglasReporte
    {
        /// <summary>
        /// Devuelve las reservas que cumplen el filtro, de la entrada mas reciente a la mas antigua.
        /// "usuarios" sirve para buscar el texto del cliente tambien en su nombre y en su usuario.
        /// </summary>
        public static List<Reserva> Filtrar(IEnumerable<Reserva> reservas, FiltroReporte filtro, IEnumerable<Usuario> usuarios)
        {
            filtro = filtro ?? new FiltroReporte();
            var porId = (usuarios ?? Enumerable.Empty<Usuario>())
                .GroupBy(u => u.idusuario)
                .ToDictionary(g => g.Key, g => g.First());
            var texto = Formato.ParaBuscar(filtro.Cliente);

            return (reservas ?? Enumerable.Empty<Reserva>())
                .Where(r => filtro.HotelId == null || r.hotel_id == filtro.HotelId)
                .Where(r => EnRango(r, filtro.Desde, filtro.Hasta))
                .Where(r => texto.Length == 0 || CoincideCliente(r, texto, porId))
                .OrderByDescending(r => r.fechainicio)
                .ThenByDescending(r => r.idreserva)
                .ToList();
        }

        /// <summary>
        /// La estadia se cruza con el rango de dias [desde, hasta] (los dos incluidos). Se usa la misma regla
        /// que la disponibilidad: la estadia ocupa las noches desde la entrada hasta el dia antes de la salida,
        /// asi una reserva que sale el dia "desde" ya no cuenta.
        /// </summary>
        public static bool EnRango(Reserva r, DateTime? desde, DateTime? hasta)
        {
            if (desde == null && hasta == null)
            {
                return true;
            }

            var inicio = (desde ?? DateTime.MinValue).Date;
            var finExclusivo = hasta == null ? DateTime.MaxValue.Date : hasta.Value.Date.AddDays(1);
            return ReglasReserva.SeCruzan(r.fechainicio, r.fechafin, inicio, finExclusivo);
        }

        /// <summary>Mensaje de error si el rango esta al reves; null si esta bien.</summary>
        public static string ValidarRango(DateTime? desde, DateTime? hasta) =>
            desde != null && hasta != null && hasta.Value.Date < desde.Value.Date
                ? "La fecha final no puede ser anterior a la inicial."
                : null;

        /// <summary>Numero de reservas, noches (de cada reserva) y monto total.</summary>
        public static TotalesReporte Totales(IEnumerable<Reserva> reservas)
        {
            var lista = (reservas ?? Enumerable.Empty<Reserva>()).ToList();
            return new TotalesReporte
            {
                Reservas = lista.Count,
                Noches = lista.Sum(r => ReglasReserva.Noches(r.fechainicio, r.fechafin)),
                Monto = lista.Sum(r => r.precio),
            };
        }

        private static bool CoincideCliente(Reserva r, string texto, Dictionary<long, Usuario> usuarios)
        {
            if (Formato.ParaBuscar(r.nombretomador).Contains(texto))
            {
                return true;
            }

            return usuarios.TryGetValue(r.cliente_id, out var u)
                && (Formato.ParaBuscar(u.NombreCompleto).Contains(texto) || Formato.ParaBuscar(u.usuario).Contains(texto));
        }
    }
}
