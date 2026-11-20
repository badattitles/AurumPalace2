using System;
using System.Linq;
using System.Threading.Tasks;
using AurumPalace.Models;
using AurumPalace.Services;
using AurumPalace.Tests.Apoyo;
using AurumPalace.ViewModels;
using Xunit;

namespace AurumPalace.Tests
{
    /// <summary>
    /// Fase 4 con Firebase SIMULADO: tipos de habitacion, reservas del administrador y "Mis reservas" del cliente.
    /// Ninguna prueba escribe en la base real.
    /// </summary>
    public class ReservasViewModelsTests
    {
        private static readonly DateTime Hoy = new DateTime(2026, 11, 20, 9, 0, 0);

        private readonly BaseDatosFalsa _db = new BaseDatosFalsa();
        private readonly NavegacionFalsa _navegacion = new NavegacionFalsa();
        private readonly DialogoFalso _dialogo = new DialogoFalso();
        private readonly SesionService _sesion = new SesionService();

        private Task Poner<T>(string nodo, string clave, T registro) => _db.GuardarAsync(nodo, clave, registro);

        private T Leer<T>(string nodo, string clave) where T : class => _db.ObtenerAsync<T>(nodo, clave).Result;

        private int Cuantos(string nodo) => _db.Nodos.TryGetValue(nodo, out var registros) ? registros.Count : 0;

        /// <summary>Un hotel con 2 tipos (Doble: 3 habitaciones a 4500; Suite: 1 a 9000) y 2 usuarios.</summary>
        private async Task CrearDatos()
        {
            await Poner(Nodos.Hotel, "1", new Hotel { idhotel = 1, nombre = "Aurum Punta Cana", categoria = 5, administrador_id = 1 });
            await Poner(Nodos.Hotel, "2", new Hotel { idhotel = 2, nombre = "Sin tipos", categoria = 3, administrador_id = 1 });
            await Poner(Nodos.Habitacion, "1", new Habitacion { idhabitacion = 1, nombre = "Doble", capacidad = 2 });
            await Poner(Nodos.Habitacion, "2", new Habitacion { idhabitacion = 2, nombre = "Suite", capacidad = 4 });
            await Poner(Nodos.TipoHabitacion, "1_1", new TipoHabitacion { hotel_id = 1, habitacion_id = 1, precio = 4500m, numhabitaciones = 3 });
            await Poner(Nodos.TipoHabitacion, "1_2", new TipoHabitacion { hotel_id = 1, habitacion_id = 2, precio = 9000m, numhabitaciones = 1 });
            await Poner(Nodos.Usuario, "uid-admin", new Usuario { idusuario = 1, usuario = "admin", nombres = "Oliver", apellidos = "Tejeda", is_admin = true, is_active = true });
            await Poner(Nodos.Usuario, "uid-cli", new Usuario { idusuario = 2, usuario = "cliente", nombres = "Daniel", apellidos = "Germán", is_active = true });
        }

        private void IniciarComo(string uid, long idusuario, string nombres, bool esAdmin)
        {
            _sesion.Iniciar(new RespuestaAuth { Uid = uid, IdToken = "t", RefreshToken = "r", SegundosDeVida = 3600 });
            _sesion.AsignarUsuario(new Usuario { IdFirebase = uid, idusuario = idusuario, nombres = nombres, apellidos = "Prueba", is_admin = esAdmin, is_active = true });
        }

        private ReservaFormularioViewModel Formulario(Reserva original = null, bool cliente = false) =>
            new ReservaFormularioViewModel(original, _db, _navegacion, _dialogo, _sesion, cliente, () => Hoy);

        // ---------- Tipo de habitacion ----------

        [Fact]
        public async Task TipoHabitacion_Nuevo_SeGuardaConClaveCompuesta()
        {
            await CrearDatos();
            var vm = new TipoHabitacionFormularioViewModel(null, _db, _navegacion, _dialogo);
            await vm.CargarAsync();
            vm.IndiceHotel = vm.NombresHoteles.IndexOf("Sin tipos");
            vm.IndiceHabitacion = 0;
            vm.Precio = "3500,50";
            vm.NumHabitaciones = "12";

            await vm.GuardarAsync();

            var tipo = Leer<TipoHabitacion>(Nodos.TipoHabitacion, "2_1");
            Assert.Equal(3500.50m, tipo.precio);
            Assert.Equal(12, tipo.numhabitaciones);
            Assert.Equal(new[] { "Volver" }, _navegacion.Destinos);
        }

        [Fact]
        public async Task TipoHabitacion_ParRepetido_NoPisaElExistente()
        {
            await CrearDatos();
            var vm = new TipoHabitacionFormularioViewModel(null, _db, _navegacion, _dialogo);
            await vm.CargarAsync();
            vm.IndiceHotel = vm.NombresHoteles.IndexOf("Aurum Punta Cana");
            vm.IndiceHabitacion = 0; // Doble (ya existe 1_1)
            vm.Precio = "1";
            vm.NumHabitaciones = "1";

            await vm.GuardarAsync();

            Assert.NotNull(vm.ErrorHabitacion);
            Assert.Equal(4500m, Leer<TipoHabitacion>(Nodos.TipoHabitacion, "1_1").precio);
        }

        [Fact]
        public async Task TipoHabitacion_PrecioYCantidadMalEscritos()
        {
            await CrearDatos();
            var vm = new TipoHabitacionFormularioViewModel(null, _db, _navegacion, _dialogo);
            await vm.CargarAsync();
            vm.IndiceHotel = 0;
            vm.IndiceHabitacion = 1;
            vm.Precio = "abc";
            vm.NumHabitaciones = "300";

            await vm.GuardarAsync();

            Assert.NotNull(vm.ErrorPrecio);
            Assert.NotNull(vm.ErrorNumHabitaciones);
        }

        [Fact]
        public async Task ListaTipos_MuestraHotelHabitacionYPrecio()
        {
            await CrearDatos();
            var vm = new TiposHabitacionViewModel(_db, _navegacion, _dialogo);

            await vm.CargarAsync();

            Assert.Equal("Aurum Punta Cana · Doble", vm.Filas[0].Titulo);
            Assert.Equal("RD$ 4,500.00 por noche · 3 habitaciones", vm.Filas[0].Detalle);
        }

        // ---------- Reservas del administrador ----------

        [Fact]
        public async Task Reserva_SoloOfreceHotelesConTiposYCalculaElPrecioEnVivo()
        {
            await CrearDatos();
            IniciarComo("uid-admin", 1, "Oliver", true);
            var vm = Formulario();
            await vm.CargarAsync();

            Assert.Single(vm.NombresHoteles);
            vm.IndiceHotel = 0;
            Assert.Equal(2, vm.NombresTipos.Count);
            vm.IndiceTipo = 0; // Doble, el mas barato
            vm.FechaInicio = new DateTime(2026, 12, 1);
            vm.FechaFin = new DateTime(2026, 12, 4);
            vm.IndiceCantidad = 1; // 2 habitaciones

            Assert.Equal(2, vm.OpcionesOcupacion.Count); // capacidad de la Doble
            Assert.Equal("3 noches", vm.TextoNoches);
            Assert.Equal(27000m, vm.PrecioCalculado);
            Assert.Equal("RD$ 27,000.00", vm.TextoPrecio);
            Assert.Equal("Quedan 3 de 3 habitaciones libres en esas fechas.", vm.TextoDisponibles);
        }

        [Fact]
        public async Task Reserva_Administrador_GrabaConElClienteElegido()
        {
            await CrearDatos();
            IniciarComo("uid-admin", 1, "Oliver", true);
            var vm = Formulario();
            await vm.CargarAsync();
            vm.IndiceHotel = 0;
            vm.IndiceTipo = 1; // Suite
            vm.FechaInicio = new DateTime(2026, 12, 10);
            vm.FechaFin = new DateTime(2026, 12, 12);
            vm.IndiceOcupacion = 3; // 4 personas
            vm.IndiceCliente = vm.NombresClientes.FindIndex(n => n.Contains("Daniel"));

            Assert.Equal("Daniel Germán", vm.NombreTomador); // se propone solo
            await vm.GuardarAsync();

            var r = Leer<Reserva>(Nodos.Reserva, "1");
            Assert.Equal(2, r.cliente_id);
            Assert.Equal(18000m, r.precio);
            Assert.Equal(4, r.ocupacion);
            Assert.Equal(1, r.cantidad);
            Assert.Equal(new[] { "Reserva guardada." }, _dialogo.Avisos);
        }

        [Fact]
        public async Task Reserva_SinDisponibilidad_NoSeGraba()
        {
            await CrearDatos();
            await Poner(Nodos.Reserva, "1", new Reserva
            {
                idreserva = 1, hotel_id = 1, habitacion_id = 2, cantidad = 1, ocupacion = 2, cliente_id = 2, nombretomador = "Otro",
                fechainicio = new DateTime(2026, 12, 9), fechafin = new DateTime(2026, 12, 11),
            });
            IniciarComo("uid-admin", 1, "Oliver", true);
            var vm = Formulario();
            await vm.CargarAsync();
            vm.IndiceHotel = 0;
            vm.IndiceTipo = 1; // Suite: solo hay 1 y ya esta ocupada
            vm.FechaInicio = new DateTime(2026, 12, 10);
            vm.FechaFin = new DateTime(2026, 12, 12);
            vm.IndiceCliente = 0;

            Assert.StartsWith("No quedan habitaciones libres", vm.TextoDisponibles);
            await vm.GuardarAsync();

            Assert.Equal("No quedan habitaciones de ese tipo en esas fechas.", vm.ErrorCantidad);
            Assert.Equal(1, Cuantos(Nodos.Reserva));
        }

        [Fact]
        public async Task Reserva_Editar_NoChocaConsigoMismaYConservaElId()
        {
            await CrearDatos();
            var original = new Reserva
            {
                idreserva = 7, hotel_id = 1, habitacion_id = 2, cantidad = 1, ocupacion = 2, cliente_id = 2, nombretomador = "Daniel",
                fechainicio = new DateTime(2026, 12, 9), fechafin = new DateTime(2026, 12, 11), precio = 18000m,
            };
            await Poner(Nodos.Reserva, "7", original);
            IniciarComo("uid-admin", 1, "Oliver", true);
            var vm = Formulario(original);
            await vm.CargarAsync();

            Assert.Equal(1, vm.IndiceTipo);
            Assert.Equal(1, vm.IndiceOcupacion);
            vm.FechaFin = new DateTime(2026, 12, 12);
            await vm.GuardarAsync();

            var r = Leer<Reserva>(Nodos.Reserva, "7");
            Assert.Equal(27000m, r.precio);
            Assert.Equal(1, Cuantos(Nodos.Reserva));
        }

        [Fact]
        public async Task Reserva_Administrador_PuedeEliminar()
        {
            await CrearDatos();
            var r = new Reserva { idreserva = 3, hotel_id = 1, habitacion_id = 1, cantidad = 1, fechainicio = Hoy.AddDays(5), fechafin = Hoy.AddDays(6) };
            await Poner(Nodos.Reserva, "3", r);
            var vm = Formulario(r);

            Assert.True(vm.PuedeEliminar);
            await vm.EliminarAsync();

            Assert.Equal(0, Cuantos(Nodos.Reserva));
        }

        [Fact]
        public async Task ListaReservas_MasRecientePrimeroConEstado()
        {
            await CrearDatos();
            await Poner(Nodos.Reserva, "1", new Reserva { idreserva = 1, hotel_id = 1, habitacion_id = 1, cantidad = 1, ocupacion = 1, nombretomador = "Vieja", fechainicio = new DateTime(2026, 11, 1), fechafin = new DateTime(2026, 11, 3) });
            await Poner(Nodos.Reserva, "2", new Reserva { idreserva = 2, hotel_id = 1, habitacion_id = 1, cantidad = 1, ocupacion = 1, nombretomador = "Hoy", fechainicio = new DateTime(2026, 11, 19), fechafin = new DateTime(2026, 11, 22) });
            await Poner(Nodos.Reserva, "3", new Reserva { idreserva = 3, hotel_id = 1, habitacion_id = 2, cantidad = 2, ocupacion = 3, nombretomador = "Futura", fechainicio = new DateTime(2026, 12, 1), fechafin = new DateTime(2026, 12, 4), precio = 54000m });
            var vm = new ReservasViewModel(_db, _navegacion, _dialogo, _sesion, soloMias: false, () => Hoy);

            await vm.CargarAsync();

            Assert.Equal(new[] { "Próxima", "En curso", "Terminada" }, vm.Filas.Select(f => f.Etiqueta));
            Assert.Equal("#3 · Futura", vm.Filas[0].Titulo);
            Assert.Equal("Aurum Punta Cana · Suite · 2 habitaciones · 3 personas c/u\n01/12/2026 → 04/12/2026 · 3 noches · RD$ 54,000.00",
                vm.Filas[0].Detalle);
        }

        // ---------- Mis reservas (cliente, D29) ----------

        [Fact]
        public async Task MisReservas_SoloLasDelClienteYNoSeAbrenParaEditar()
        {
            await CrearDatos();
            await Poner(Nodos.Reserva, "1", new Reserva { idreserva = 1, hotel_id = 1, habitacion_id = 1, cantidad = 1, cliente_id = 2, nombretomador = "Mía", fechainicio = new DateTime(2026, 12, 1), fechafin = new DateTime(2026, 12, 2) });
            await Poner(Nodos.Reserva, "2", new Reserva { idreserva = 2, hotel_id = 1, habitacion_id = 1, cantidad = 1, cliente_id = 1, nombretomador = "De otro", fechainicio = new DateTime(2026, 12, 1), fechafin = new DateTime(2026, 12, 2) });
            IniciarComo("uid-cli", 2, "Daniel", false);
            var vm = new ReservasViewModel(_db, _navegacion, _dialogo, _sesion, soloMias: true, () => Hoy);

            await vm.CargarAsync();
            await vm.EditarAsync(vm.Filas[0]);

            Assert.Equal("Mis reservas", vm.Titulo);
            Assert.Single(vm.Filas);
            Assert.Equal("#1 · Mía", vm.Filas[0].Titulo);
            Assert.True(vm.PuedeAgregar);
            Assert.Empty(_navegacion.Destinos); // no abre el formulario
        }

        [Fact]
        public async Task MisReservas_ElClienteReservaASuNombreSinElegirCliente()
        {
            await CrearDatos();
            IniciarComo("uid-cli", 2, "Daniel", false);
            var vm = Formulario(cliente: true);
            await vm.CargarAsync();

            Assert.False(vm.EligeCliente);
            Assert.False(vm.PuedeEliminar);
            Assert.Equal("Daniel Prueba", vm.NombreTomador);
            vm.IndiceHotel = 0;
            vm.IndiceTipo = 0;
            vm.FechaInicio = new DateTime(2026, 12, 20);
            vm.FechaFin = new DateTime(2026, 12, 22);
            await vm.GuardarAsync();

            var r = Leer<Reserva>(Nodos.Reserva, "1");
            Assert.Equal(2, r.cliente_id);
            Assert.Equal(9000m, r.precio);
            Assert.Equal(new[] { "¡Reserva hecha! La verás en «Mis reservas»." }, _dialogo.Avisos);
        }

        [Fact]
        public async Task MisReservas_NoDejaReservarEnElPasado()
        {
            await CrearDatos();
            IniciarComo("uid-cli", 2, "Daniel", false);
            var vm = Formulario(cliente: true);
            await vm.CargarAsync();
            vm.IndiceHotel = 0;
            vm.IndiceTipo = 0;
            vm.FechaInicio = new DateTime(2026, 11, 18);
            vm.FechaFin = new DateTime(2026, 11, 19);

            await vm.GuardarAsync();

            Assert.Equal("La entrada no puede ser en el pasado.", vm.ErrorFechaInicio);
            Assert.Equal(0, Cuantos(Nodos.Reserva));
        }

        [Fact]
        public async Task MisReservas_SinPermisoEnFirebase_MuestraMensajeClaro()
        {
            // Asi se ve hoy: las reglas publicadas solo dejan escribir reservas al administrador (hasta la Fase 6).
            await CrearDatos();
            IniciarComo("uid-cli", 2, "Daniel", false);
            var vm = Formulario(cliente: true);
            await vm.CargarAsync();
            vm.IndiceHotel = 0;
            vm.IndiceTipo = 0;
            vm.FechaInicio = new DateTime(2026, 12, 20);
            vm.FechaFin = new DateTime(2026, 12, 22);
            _db.FallarAlGuardar = "Permission denied";

            await vm.GuardarAsync();

            Assert.Equal("No tienes permiso para esta operación.", vm.MensajeError);
        }
    }
}
