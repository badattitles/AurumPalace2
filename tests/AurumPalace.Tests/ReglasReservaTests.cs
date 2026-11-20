using System;
using System.Collections.Generic;
using AurumPalace.Models;
using AurumPalace.Services;
using AurumPalace.ViewModels;
using Xunit;

namespace AurumPalace.Tests
{
    /// <summary>
    /// Reglas de reserva (especificacion 5, puntos 1 a 4) y del tipo de habitacion: noches, cruce de fechas,
    /// disponibilidad, ocupacion, calculadora de precio y lectura de precios escritos por la persona.
    /// </summary>
    public class ReglasReservaTests
    {
        private static readonly DateTime Hoy = new DateTime(2026, 11, 20);

        private static readonly TipoHabitacion Doble = new TipoHabitacion { hotel_id = 1, habitacion_id = 2, precio = 4500m, numhabitaciones = 3 };
        private static readonly Habitacion HabDoble = new Habitacion { idhabitacion = 2, nombre = "Doble", capacidad = 2 };

        private static Reserva R(long id, int diaInicio, int diaFin, int cantidad = 1) => new Reserva
        {
            idreserva = id,
            hotel_id = 1,
            habitacion_id = 2,
            fechainicio = new DateTime(2026, 12, diaInicio),
            fechafin = new DateTime(2026, 12, diaFin),
            cantidad = cantidad,
            ocupacion = 2,
            nombretomador = "Ana Pérez",
            cliente_id = 2,
        };

        [Fact]
        public void Noches_CuentaDiasSinImportarLaHora()
        {
            Assert.Equal(3, ReglasReserva.Noches(new DateTime(2026, 12, 1, 15, 0, 0), new DateTime(2026, 12, 4, 11, 0, 0)));
            Assert.Equal(0, ReglasReserva.Noches(new DateTime(2026, 12, 1), new DateTime(2026, 12, 1)));
        }

        [Theory]
        [InlineData(1, 5, 4, 8, true)]   // se solapan
        [InlineData(1, 5, 5, 8, false)]  // sale el 5, entra el 5: el dia de salida queda libre
        [InlineData(5, 8, 1, 5, false)]
        [InlineData(1, 10, 3, 4, true)]  // una dentro de la otra
        [InlineData(1, 3, 6, 8, false)]
        public void SeCruzan(int iA, int fA, int iB, int fB, bool esperado)
        {
            Assert.Equal(esperado, ReglasReserva.SeCruzan(
                new DateTime(2026, 12, iA), new DateTime(2026, 12, fA), new DateTime(2026, 12, iB), new DateTime(2026, 12, fB)));
        }

        [Fact]
        public void Disponibles_RestaSoloLasReservasQueSeCruzanDelMismoTipo()
        {
            var reservas = new List<Reserva>
            {
                R(1, 1, 5, cantidad: 2),            // se cruza
                R(2, 5, 7),                         // empieza el dia que sale la nueva: no cuenta
                new Reserva { idreserva = 3, hotel_id = 1, habitacion_id = 9, fechainicio = new DateTime(2026, 12, 2), fechafin = new DateTime(2026, 12, 4), cantidad = 3 },
            };

            Assert.Equal(1, ReglasReserva.Disponibles(Doble, reservas, new DateTime(2026, 12, 3), new DateTime(2026, 12, 5)));
            // Al editar la reserva 1, no se cuenta a si misma.
            Assert.Equal(3, ReglasReserva.Disponibles(Doble, reservas, new DateTime(2026, 12, 3), new DateTime(2026, 12, 5), idIgnorado: 1));
        }

        [Fact]
        public void Disponibles_NuncaEsNegativo()
        {
            Assert.Equal(0, ReglasReserva.Disponibles(Doble, new[] { R(1, 1, 5, cantidad: 5) }, new DateTime(2026, 12, 2), new DateTime(2026, 12, 3)));
        }

        [Theory]
        [InlineData(3, "4500", 2, "27000.00")]
        [InlineData(1, "1999.995", 1, "2000.00")]   // redondeo a 2 decimales
        [InlineData(2, "100.125", 1, "200.25")]
        [InlineData(0, "4500", 1, "0")]
        public void Calculadora_NochesPorPrecioPorCantidad(int noches, string precio, int cantidad, string esperado)
        {
            Assert.Equal(decimal.Parse(esperado, System.Globalization.CultureInfo.InvariantCulture),
                ReglasReserva.CalcularPrecio(noches, decimal.Parse(precio, System.Globalization.CultureInfo.InvariantCulture), cantidad));
        }

        [Fact]
        public void Validar_ReservaCorrecta_NoTieneErrores()
        {
            Assert.Empty(ReglasReserva.Validar(R(0, 1, 4), Doble, HabDoble, new List<Reserva>(), Hoy, null));
        }

        [Fact]
        public void Validar_EntradaEnElPasadoYSalidaAntesDeLaEntrada()
        {
            var r = R(0, 1, 4);
            r.fechainicio = new DateTime(2026, 11, 19);
            r.fechafin = new DateTime(2026, 11, 19);

            var errores = ReglasReserva.Validar(r, Doble, HabDoble, new List<Reserva>(), Hoy, null);

            Assert.Contains(ReglasReserva.CampoFechaInicio, errores.Keys);
            Assert.Contains(ReglasReserva.CampoFechaFin, errores.Keys);
        }

        [Fact]
        public void Validar_ReservaViejaSePuedeEditarSinCambiarLaEntrada()
        {
            var r = R(5, 1, 4);
            r.fechainicio = new DateTime(2026, 11, 10);
            r.fechafin = new DateTime(2026, 11, 12);

            var errores = ReglasReserva.Validar(r, Doble, HabDoble, new List<Reserva>(), Hoy, inicioOriginal: new DateTime(2026, 11, 10));

            Assert.DoesNotContain(ReglasReserva.CampoFechaInicio, errores.Keys);
        }

        [Fact]
        public void Validar_OcupacionMayorQueLaCapacidad()
        {
            var r = R(0, 1, 4);
            r.ocupacion = 3;

            Assert.Equal("La ocupación va de 1 a 2 personas por habitación.",
                ReglasReserva.Validar(r, Doble, HabDoble, new List<Reserva>(), Hoy, null)[ReglasReserva.CampoOcupacion]);
        }

        [Fact]
        public void Validar_NoSeVendeMasDeLoQueQueda()
        {
            var otras = new[] { R(1, 1, 5, cantidad: 2) };

            var errores = ReglasReserva.Validar(R(0, 2, 3, cantidad: 2), Doble, HabDoble, otras, Hoy, null);

            Assert.Equal("Solo queda 1 habitación de ese tipo en esas fechas.", errores[ReglasReserva.CampoCantidad]);
        }

        [Fact]
        public void Validar_SinTipoNiNombreNiCliente()
        {
            var r = R(0, 1, 4);
            r.nombretomador = " ";
            r.cliente_id = 0;

            var errores = ReglasReserva.Validar(r, null, null, new List<Reserva>(), Hoy, null);

            Assert.Contains(ReglasReserva.CampoTipo, errores.Keys);
            Assert.Contains(ReglasReserva.CampoNombreTomador, errores.Keys);
            Assert.Contains(ReglasReserva.CampoCliente, errores.Keys);
        }

        // ---------- Tipo de habitacion ----------

        private static readonly Hotel[] Hoteles = { new Hotel { idhotel = 1, nombre = "Uno" } };
        private static readonly Habitacion[] Habitaciones = { HabDoble };

        [Fact]
        public void TipoHabitacion_UnSoloRegistroPorParHotelHabitacion()
        {
            var nuevo = new TipoHabitacion { hotel_id = 1, habitacion_id = 2, precio = 10, numhabitaciones = 1 };

            var errores = ValidadorMantenimientos.ValidarTipoHabitacion(nuevo, new[] { Doble }, Hoteles, Habitaciones);

            Assert.Contains(ValidadorMantenimientos.CampoHabitacion, errores.Keys);
        }

        [Fact]
        public void TipoHabitacion_PrecioYCantidadValidos()
        {
            var t = new TipoHabitacion { hotel_id = 1, habitacion_id = 2, precio = 0, numhabitaciones = 0 };

            var errores = ValidadorMantenimientos.ValidarTipoHabitacion(t, new List<TipoHabitacion>(), Hoteles, Habitaciones);

            Assert.Contains(ValidadorMantenimientos.CampoPrecio, errores.Keys);
            Assert.Contains(ValidadorMantenimientos.CampoNumHabitaciones, errores.Keys);
            Assert.Empty(ValidadorMantenimientos.ValidarTipoHabitacion(Doble, new List<TipoHabitacion>(), Hoteles, Habitaciones));
        }

        [Fact]
        public void TipoHabitacion_ConReservas_NoSeElimina()
        {
            Assert.NotNull(ReglasEliminacion.TipoHabitacion(Doble, new[] { R(1, 1, 3) }));
            Assert.Null(ReglasEliminacion.TipoHabitacion(Doble, new List<Reserva>()));
        }

        [Theory]
        [InlineData("4500", "4500")]
        [InlineData("4500.50", "4500.50")]
        [InlineData("4500,5", "4500.5")]
        [InlineData("4,500.75", "4500.75")]
        [InlineData("RD$ 1,200", "1200")]
        [InlineData("abc", null)]
        [InlineData("", null)]
        public void LeerDecimal_AceptaPuntoOComa(string texto, string esperado)
        {
            var valor = Formato.LeerDecimal(texto);
            Assert.Equal(esperado == null ? (decimal?)null : decimal.Parse(esperado, System.Globalization.CultureInfo.InvariantCulture), valor);
        }

        [Fact]
        public void Moneda_ConSimboloYDosDecimales()
        {
            Assert.Equal("RD$ 27,000.00", Formato.Moneda(27000m));
        }
    }
}
