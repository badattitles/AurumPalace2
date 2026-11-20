using System;
using System.Collections.Generic;
using System.Linq;
using AurumPalace.Models;

namespace AurumPalace.Services
{
    /// <summary>
    /// Reglas de negocio de las reservas (especificacion 5, puntos 1 a 4): noches, fechas, cruce de fechas,
    /// disponibilidad, ocupacion y la calculadora de precio. Son funciones puras (sin Firebase ni pantallas)
    /// para probarlas con xUnit y explicarlas facil en la exposicion.
    /// </summary>
    public static class ReglasReserva
    {
        public const string CampoTipo = "tipo";
        public const string CampoFechaInicio = "fechainicio";
        public const string CampoFechaFin = "fechafin";
        public const string CampoOcupacion = "ocupacion";
        public const string CampoCantidad = "cantidad";
        public const string CampoNombreTomador = "nombretomador";
        public const string CampoCliente = "cliente_id";

        /// <summary>Noches entre la entrada y la salida (solo cuentan los dias, no la hora).</summary>
        public static int Noches(DateTime inicio, DateTime fin) => (fin.Date - inicio.Date).Days;

        /// <summary>
        /// Dos estadias se cruzan si una empieza antes de que termine la otra, y al reves.
        /// El dia de salida queda libre: quien sale el 5 no choca con quien entra el 5.
        /// </summary>
        public static bool SeCruzan(DateTime inicioA, DateTime finA, DateTime inicioB, DateTime finB) =>
            inicioA.Date < finB.Date && inicioB.Date < finA.Date;

        /// <summary>
        /// Habitaciones libres de un TipoHabitacion en esas fechas: numhabitaciones menos la cantidad de las
        /// reservas del mismo hotel y habitacion que se cruzan. idIgnorado excluye la reserva que se esta editando.
        /// </summary>
        public static int Disponibles(TipoHabitacion tipo, IEnumerable<Reserva> reservas, DateTime inicio, DateTime fin, long idIgnorado = 0)
        {
            var ocupadas = reservas
                .Where(r => r.idreserva != idIgnorado
                    && r.hotel_id == tipo.hotel_id
                    && r.habitacion_id == tipo.habitacion_id
                    && SeCruzan(r.fechainicio, r.fechafin, inicio, fin))
                .Sum(r => r.cantidad);
            return Math.Max(0, tipo.numhabitaciones - ocupadas);
        }

        /// <summary>Calculadora: noches x precio por noche x habitaciones, redondeado a 2 decimales.</summary>
        public static decimal CalcularPrecio(int noches, decimal precioPorNoche, int cantidad) =>
            noches <= 0 || cantidad <= 0
                ? 0m
                : Math.Round(noches * precioPorNoche * cantidad, 2, MidpointRounding.AwayFromZero);

        /// <summary>
        /// Revisa una reserva antes de guardarla. tipo y habitacion pueden ser null si aun no se eligieron.
        /// La fecha de entrada no puede quedar en el pasado al crear la reserva o al cambiar esa fecha
        /// (una reserva vieja se puede seguir editando sin tocar su entrada).
        /// </summary>
        public static Dictionary<string, string> Validar(
            Reserva r, TipoHabitacion tipo, Habitacion habitacion, IEnumerable<Reserva> otras, DateTime hoy, DateTime? inicioOriginal)
        {
            var errores = new Dictionary<string, string>();

            if (tipo == null)
            {
                errores[CampoTipo] = "Elige el hotel y el tipo de habitación.";
            }

            var noches = Noches(r.fechainicio, r.fechafin);
            if (noches < 1)
            {
                errores[CampoFechaFin] = "La salida debe ser al menos un día después de la entrada.";
            }

            var cambioLaEntrada = inicioOriginal == null || inicioOriginal.Value.Date != r.fechainicio.Date;
            if (cambioLaEntrada && r.fechainicio.Date < hoy.Date)
            {
                errores[CampoFechaInicio] = "La entrada no puede ser en el pasado.";
            }

            if (habitacion != null && (r.ocupacion < 1 || r.ocupacion > habitacion.capacidad))
            {
                errores[CampoOcupacion] = $"La ocupación va de 1 a {habitacion.capacidad} personas por habitación.";
            }

            if (r.cantidad < 1)
            {
                errores[CampoCantidad] = "Reserva al menos 1 habitación.";
            }
            else if (tipo != null && noches >= 1)
            {
                var libres = Disponibles(tipo, otras, r.fechainicio, r.fechafin, r.idreserva);
                if (r.cantidad > libres)
                {
                    errores[CampoCantidad] = libres == 0
                        ? "No quedan habitaciones de ese tipo en esas fechas."
                        : libres == 1
                            ? "Solo queda 1 habitación de ese tipo en esas fechas."
                            : $"Solo quedan {libres} habitaciones de ese tipo en esas fechas.";
                }
            }

            if ((r.nombretomador ?? "").Count(char.IsLetter) < 2)
            {
                errores[CampoNombreTomador] = "Escribe el nombre de quien reserva (al menos 2 letras).";
            }

            if (r.cliente_id <= 0)
            {
                errores[CampoCliente] = "Elige el cliente.";
            }

            return errores;
        }
    }
}
