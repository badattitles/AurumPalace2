using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AurumPalace.Models;
using AurumPalace.Services;
using AurumPalace.Tests.Apoyo;
using AurumPalace.ViewModels;
using Newtonsoft.Json.Linq;
using Xunit;

namespace AurumPalace.Tests
{
    /// <summary>
    /// Fase 5 con Firebase y archivos SIMULADOS: reporte con filtros y totales, CSV, respaldo JSON,
    /// indicadores de Inicio e Integrantes. Ninguna prueba escribe en la base real ni en el disco.
    /// </summary>
    public class ReportesRespaldoTests
    {
        private static readonly DateTime Hoy = new DateTime(2026, 12, 3, 9, 30, 0);

        private readonly BaseDatosFalsa _db = new BaseDatosFalsa();
        private readonly DialogoFalso _dialogo = new DialogoFalso();
        private readonly ArchivosFalsos _archivos = new ArchivosFalsos();
        private readonly SesionService _sesion = new SesionService();

        private static Reserva R(long id, int diaInicio, int diaFin, long hotel = 1, long cliente = 2, string tomador = "Ana Pérez",
            decimal precio = 1000m, int cantidad = 1) => new Reserva
        {
            idreserva = id,
            hotel_id = hotel,
            habitacion_id = 1,
            fechainicio = new DateTime(2026, 12, diaInicio),
            fechafin = new DateTime(2026, 12, diaFin),
            cantidad = cantidad,
            ocupacion = 2,
            nombretomador = tomador,
            cliente_id = cliente,
            precio = precio,
        };

        private static readonly Usuario[] Usuarios =
        {
            new Usuario { idusuario = 1, usuario = "admin", nombres = "Oliver", apellidos = "Tejeda" },
            new Usuario { idusuario = 2, usuario = "dgerman", nombres = "Daniel", apellidos = "Germán" },
        };

        // ---------- Reglas del reporte ----------

        [Fact]
        public void Filtrar_SinFiltros_TodasDeLaMasRecienteALaMasAntigua()
        {
            var lista = ReglasReporte.Filtrar(new[] { R(1, 1, 3), R(2, 10, 12), R(3, 5, 6) }, new FiltroReporte(), Usuarios);

            Assert.Equal(new long[] { 2, 3, 1 }, lista.Select(r => r.idreserva));
        }

        [Fact]
        public void Filtrar_PorHotel()
        {
            var lista = ReglasReporte.Filtrar(new[] { R(1, 1, 3, hotel: 1), R(2, 1, 3, hotel: 2) }, new FiltroReporte { HotelId = 2 }, Usuarios);

            Assert.Equal(2, Assert.Single(lista).idreserva);
        }

        [Theory]
        [InlineData(1, 5, 5, 8, false)]   // sale el dia "desde": no tiene noches en el rango
        [InlineData(1, 6, 5, 8, true)]    // duerme la noche del 5
        [InlineData(8, 10, 5, 8, true)]   // entra el dia "hasta" (incluido)
        [InlineData(9, 10, 5, 8, false)]
        [InlineData(1, 20, 5, 8, true)]   // la estadia cubre todo el rango
        public void EnRango_SeCruzaConLaEstadia(int ini, int fin, int desde, int hasta, bool esperado)
        {
            Assert.Equal(esperado, ReglasReporte.EnRango(R(1, ini, fin), new DateTime(2026, 12, desde), new DateTime(2026, 12, hasta)));
        }

        [Theory]
        [InlineData("ana")]        // nombre del tomador
        [InlineData("GERMAN")]     // nombre del usuario cliente, sin acento
        [InlineData("dgerm")]      // usuario
        public void Filtrar_PorCliente(string texto)
        {
            var lista = ReglasReporte.Filtrar(new[] { R(1, 1, 3, cliente: 2), R(2, 1, 3, cliente: 1, tomador: "Luis") },
                new FiltroReporte { Cliente = texto }, Usuarios);

            Assert.Equal(1, Assert.Single(lista).idreserva);
        }

        [Fact]
        public void ValidarRango_HastaAntesDeDesde_DaError()
        {
            Assert.NotNull(ReglasReporte.ValidarRango(new DateTime(2026, 12, 5), new DateTime(2026, 12, 4)));
            Assert.Null(ReglasReporte.ValidarRango(new DateTime(2026, 12, 5), new DateTime(2026, 12, 5)));
            Assert.Null(ReglasReporte.ValidarRango(null, null));
        }

        [Fact]
        public void Totales_SumaReservasNochesYMonto()
        {
            var t = ReglasReporte.Totales(new[] { R(1, 1, 4, precio: 13500m), R(2, 10, 11, precio: 4500.50m) });

            Assert.Equal(2, t.Reservas);
            Assert.Equal(4, t.Noches);
            Assert.Equal(18000.50m, t.Monto);
        }

        // ---------- CSV ----------

        [Fact]
        public void Csv_EncabezadoYFilaConNombresYNumerosConPunto()
        {
            var csv = ExportadorCsv.Generar(new[] { R(7, 1, 4, precio: 13500.5m, cantidad: 2) },
                new Dictionary<long, string> { [1] = "Aurum Punta Cana" },
                new Dictionary<long, string> { [1] = "Doble" },
                new Dictionary<long, string> { [2] = "Daniel Germán" });

            var lineas = csv.Split(new[] { "\r\n" }, StringSplitOptions.RemoveEmptyEntries);
            Assert.Equal(2, lineas.Length);
            Assert.Equal(string.Join(",", ExportadorCsv.Encabezados), lineas[0]);
            Assert.Equal("7,Aurum Punta Cana,Doble,2026-12-01,2026-12-04,3,2,2,Ana Pérez,Daniel Germán,13500.50", lineas[1]);
        }

        [Theory]
        [InlineData("Pérez, Ana", "\"Pérez, Ana\"")]
        [InlineData("Ana \"la jefa\"", "\"Ana \"\"la jefa\"\"\"")]
        [InlineData("=1+1", "'=1+1")]          // no se abre como formula en Excel
        [InlineData("@SUMA", "'@SUMA")]
        [InlineData("-5", "-5")]               // un numero negativo no se toca
        [InlineData(null, "")]
        public void Csv_CampoSeguro(string valor, string esperado)
        {
            Assert.Equal(esperado, ExportadorCsv.Campo(valor));
        }

        [Fact]
        public void Csv_IdSinNombre_SeEscribeElNumero()
        {
            var csv = ExportadorCsv.Generar(new[] { R(1, 1, 2, hotel: 9) }, null, null, null);

            Assert.Contains("\r\n1,9,1,", csv);
        }

        [Fact]
        public void NombresDeArchivo_ConFechaYHora()
        {
            var momento = new DateTime(2026, 12, 3, 14, 5, 0);
            Assert.Equal("ReservasHotel_20261203_1405.json", Respaldo.NombreArchivo(momento));
            Assert.Equal("Reporte_20261203_1405.csv", ExportadorCsv.NombreArchivo(momento));
        }

        // ---------- Respaldo ----------

        [Fact]
        public void Respaldo_CuentaRegistrosDeObjetosYArreglos()
        {
            // "hotel" llega como arreglo con un hueco (asi responde Firebase si las claves son 1, 2, 3).
            var json = "{\"usuario\":{\"uid-a\":{\"idusuario\":1},\"uid-b\":{\"idusuario\":2}}," +
                       "\"hotel\":[null,{\"idhotel\":1},null,{\"idhotel\":3}]," +
                       "\"reserva\":{\"1\":{\"idreserva\":1}}}";

            var contenido = Respaldo.Preparar(json);

            Assert.Equal(2, contenido.Registros[Nodos.Usuario]);
            Assert.Equal(2, contenido.Registros[Nodos.Hotel]);
            Assert.Equal(0, contenido.Registros[Nodos.TipoHabitacion]);
            Assert.Equal(5, contenido.Total);
            Assert.Equal(6, contenido.Registros.Count);
            Assert.Contains("\n", contenido.Json);                    // con sangria, legible
            Assert.True(JToken.DeepEquals(JToken.Parse(json), JToken.Parse(contenido.Json)));   // sin perder datos
        }

        [Theory]
        [InlineData("null")]
        [InlineData("")]
        [InlineData("[]")]
        [InlineData("{esto no es json")]
        public void Respaldo_BaseVaciaOJsonMalo_DaErrorEnEspanol(string json)
        {
            var ex = Assert.Throws<ErrorFirebaseException>(() => Respaldo.Preparar(json));
            Assert.DoesNotContain("RESPALDO", ex.MensajeUsuario);
        }

        // ---------- Indicadores de Inicio ----------

        private static readonly Hotel[] Hoteles = { new Hotel { idhotel = 1 }, new Hotel { idhotel = 2 } };
        private static readonly TipoHabitacion[] Tipos = { new TipoHabitacion { hotel_id = 1, habitacion_id = 1 } };

        [Fact]
        public void Indicadores_Administrador()
        {
            var reservas = new[]
            {
                R(1, 3, 5),             // llega hoy (3 dic) y esta vigente
                R(2, 1, 3),             // sale hoy: ya no esta vigente
                R(3, 10, 12),           // proxima: vigente
                R(4, 1, 2, cliente: 1), // terminada
            };

            var i = Indicadores.Calcular(Hoteles, Tipos, reservas, Hoy);

            Assert.Equal(1, i.HotelesActivos);    // el hotel 2 no tiene tipos de habitacion
            Assert.Equal(2, i.ReservasVigentes);
            Assert.Equal(1, i.LlegadasHoy);
        }

        [Fact]
        public void Indicadores_Cliente_SoloSusReservas()
        {
            var reservas = new[] { R(1, 3, 5, cliente: 2), R(2, 3, 6, cliente: 1) };

            var i = Indicadores.Calcular(Hoteles, Tipos, reservas, Hoy, clienteId: 2);

            Assert.Equal(1, i.ReservasVigentes);
            Assert.Equal(1, i.LlegadasHoy);
        }

        // ---------- ViewModels con Firebase simulado ----------

        private async Task CrearDatos()
        {
            await _db.GuardarAsync(Nodos.Hotel, "1", new Hotel { idhotel = 1, nombre = "Aurum Punta Cana" });
            await _db.GuardarAsync(Nodos.Hotel, "2", new Hotel { idhotel = 2, nombre = "Aurum Samaná" });
            await _db.GuardarAsync(Nodos.Habitacion, "1", new Habitacion { idhabitacion = 1, nombre = "Doble", capacidad = 2 });
            await _db.GuardarAsync(Nodos.TipoHabitacion, "1_1", new TipoHabitacion { hotel_id = 1, habitacion_id = 1, precio = 4500m, numhabitaciones = 3 });
            await _db.GuardarAsync(Nodos.Usuario, "uid-admin", new Usuario { idusuario = 1, usuario = "admin", nombres = "Oliver", apellidos = "Tejeda", correo = "a@prueba.test", is_admin = true });
            await _db.GuardarAsync(Nodos.Usuario, "uid-cli", new Usuario { idusuario = 2, usuario = "dgerman", nombres = "Daniel", apellidos = "Germán", correo = "c@prueba.test" });
            await _db.GuardarAsync(Nodos.Reserva, "1", R(1, 3, 7, hotel: 1, precio: 18000m));
            await _db.GuardarAsync(Nodos.Reserva, "2", R(2, 20, 22, hotel: 2, cliente: 1, tomador: "Luis Gómez", precio: 9000m));
        }

        /// <summary>Copia de la base simulada, para comprobar que una pantalla no escribio nada.</summary>
        private string Foto() => _db.ObtenerTodoJsonAsync().Result;

        [Fact]
        public async Task Reporte_CargaYFiltraEnVivo()
        {
            await CrearDatos();
            var vm = new ReporteViewModel(_db, _dialogo, _archivos, () => Hoy);

            await vm.CargarAsync();
            Assert.Equal(new[] { ReporteViewModel.TodosLosHoteles, "Aurum Punta Cana", "Aurum Samaná" }, vm.OpcionesHotel);
            Assert.Equal(2, vm.Filas.Count);
            Assert.Equal("2 reservas · 6 noches · RD$ 27,000.00", vm.TextoTotales);

            vm.IndiceHotel = 2;   // Aurum Samaná
            Assert.Equal("#2 · Luis Gómez", Assert.Single(vm.Filas).Titulo);

            vm.IndiceHotel = 0;
            vm.Cliente = "german";
            Assert.Equal("1 reserva · 4 noches · RD$ 18,000.00", vm.TextoTotales);

            vm.Limpiar();
            Assert.Equal(2, vm.Filas.Count);
        }

        [Fact]
        public async Task Reporte_RangoDeFechas()
        {
            await CrearDatos();
            var vm = new ReporteViewModel(_db, _dialogo, _archivos, () => Hoy);
            await vm.CargarAsync();

            vm.Desde = new DateTime(2026, 12, 15);
            vm.Hasta = new DateTime(2026, 12, 31);
            Assert.Equal(2, vm.Filas.Count);   // sin activar "Filtrar por fechas" no filtra

            vm.UsarFechas = true;
            Assert.Equal(2, Assert.Single(vm.Resultado).idreserva);

            vm.Hasta = new DateTime(2026, 12, 1);
            Assert.NotNull(vm.ErrorFechas);
            Assert.Empty(vm.Filas);
        }

        [Fact]
        public async Task Reporte_ExportaCsvConBomYLoComparte_SinTocarLaBase()
        {
            await CrearDatos();
            var antes = Foto();
            var vm = new ReporteViewModel(_db, _dialogo, _archivos, () => new DateTime(2026, 12, 3, 14, 5, 0));
            await vm.CargarAsync();

            await vm.ExportarAsync();

            var guardado = Assert.Single(_archivos.Guardados);
            Assert.EndsWith("/Reportes/Reporte_20261203_1405.csv", guardado.Key);
            Assert.True(guardado.Value.ConBom);
            Assert.Equal(3, guardado.Value.Contenido.Split(new[] { "\r\n" }, StringSplitOptions.RemoveEmptyEntries).Length);
            Assert.DoesNotContain("@prueba.test", guardado.Value.Contenido);   // el CSV no lleva correos
            Assert.Equal(guardado.Key, Assert.Single(_archivos.Compartidos));
            Assert.Equal(antes, Foto());
        }

        [Fact]
        public async Task Reporte_SinResultados_AvisaYNoExporta()
        {
            await CrearDatos();
            var vm = new ReporteViewModel(_db, _dialogo, _archivos, () => Hoy);
            await vm.CargarAsync();
            vm.Cliente = "nadie se llama asi";

            await vm.ExportarAsync();

            Assert.Single(_dialogo.Avisos);
            Assert.Empty(_archivos.Guardados);
        }

        [Fact]
        public async Task Respaldo_CreaElJsonConNombreYResumen_SinTocarLaBase()
        {
            await CrearDatos();
            var antes = Foto();
            var vm = new RespaldoViewModel(_db, _archivos, () => new DateTime(2026, 12, 3, 14, 5, 0));
            Assert.False(vm.HayArchivo);
            Assert.False(vm.CompartirCommand.CanExecute(null));

            await vm.CrearAsync();

            Assert.True(vm.HayArchivo);
            Assert.Equal("ReservasHotel_20261203_1405.json", vm.NombreArchivo);
            Assert.EndsWith("/Respaldos/ReservasHotel_20261203_1405.json", vm.RutaArchivo);
            Assert.False(_archivos.Guardados[vm.RutaArchivo].ConBom);
            Assert.Contains("8 registros", vm.Resumen);
            Assert.Contains("2 usuarios", vm.Resumen);
            Assert.Contains("0 administradores", vm.Resumen);
            Assert.True(vm.CompartirCommand.CanExecute(null));
            Assert.Equal(antes, Foto());

            await vm.CompartirAsync();
            Assert.Equal(vm.RutaArchivo, Assert.Single(_archivos.Compartidos));
        }

        [Fact]
        public async Task Respaldo_BaseVacia_MuestraErrorYNoGuarda()
        {
            var vm = new RespaldoViewModel(_db, _archivos, () => Hoy);

            await vm.CrearAsync();

            Assert.Equal("La base de datos está vacía: no hay nada que respaldar.", vm.MensajeError);
            Assert.Empty(_archivos.Guardados);
            Assert.False(vm.HayArchivo);
        }

        [Fact]
        public async Task Inicio_AdministradorVeTodo_ClienteVeLoSuyo()
        {
            await CrearDatos();
            await _db.GuardarAsync(Nodos.Reserva, "3", R(3, 3, 4, cliente: 1, tomador: "Otro"));

            _sesion.Iniciar(new RespuestaAuth { Uid = "uid-admin", IdToken = "t", RefreshToken = "r", SegundosDeVida = 3600 });
            _sesion.AsignarUsuario(new Usuario { IdFirebase = "uid-admin", idusuario = 1, nombres = "Oliver", is_admin = true, is_active = true });
            var admin = new InicioViewModel(_sesion, _db, () => Hoy);
            await admin.CargarAsync();
            Assert.Equal("1", admin.HotelesActivos);
            Assert.Equal("3", admin.ReservasVigentes);
            Assert.Equal("2", admin.LlegadasHoy);
            Assert.Equal("Reservas vigentes", admin.EtiquetaVigentes);

            _sesion.AsignarUsuario(new Usuario { IdFirebase = "uid-cli", idusuario = 2, nombres = "Daniel", is_admin = false, is_active = true });
            var cliente = new InicioViewModel(_sesion, _db, () => Hoy);
            await cliente.CargarAsync();
            Assert.Equal("1", cliente.ReservasVigentes);
            Assert.Equal("1", cliente.LlegadasHoy);
            Assert.Equal("Tus reservas vigentes", cliente.EtiquetaVigentes);
        }

        [Fact]
        public void Integrantes_DatosOficiales()
        {
            var vm = new IntegrantesViewModel();

            Assert.Equal("Daniel Germán C. Elvin", vm.Profesor);
            Assert.Equal("0707", vm.Seccion);
            Assert.Equal("Universidad Organización & Método (O&M)", vm.Universidad);
            Assert.Equal("Programación de Dispositivos Móviles [506146]", vm.Asignatura);
            Assert.DoesNotContain("Pendiente", vm.Universidad + vm.Asignatura);
            Assert.Contains(vm.Integrantes, i => i.Nombre == "Oliver Tejeda" && i.Matricula == "24-SISN-1-042");
            Assert.Contains(vm.Integrantes, i => i.Nombre == "David Matos" && i.Matricula == "23-EIST-1-062");
        }
    }
}
