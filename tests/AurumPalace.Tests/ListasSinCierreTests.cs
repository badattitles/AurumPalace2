using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AurumPalace.Models;
using AurumPalace.Tests.Apoyo;
using AurumPalace.ViewModels;
using Xunit;

namespace AurumPalace.Tests
{
    /// <summary>
    /// Fallo del PC4 de la Fase 5 (D37): en Reportes la app se cerraba al desactivar "Filtrar por fechas".
    /// Causa (logcat): IllegalStateException "Observer ... was not registered" dentro de la CollectionView de
    /// Android. La lista pasaba de VACIA (se veia el EmptyView) a LLENA agregando filas una por una
    /// (Clear + Add); con cada Add, Xamarin cambiaba el adaptador del EmptyView en medio de otro cambio.
    /// El renderer de Android no se puede ejecutar en xUnit, asi que estas pruebas reproducen la MISMA secuencia
    /// a nivel de ViewModel y comprueban lo que la evita: la lista se reemplaza entera de una vez (un solo aviso,
    /// ningun Add suelto) y ninguna pagina usa EmptyView.
    /// </summary>
    public class ListasSinCierreTests
    {
        private readonly BaseDatosFalsa _db = new BaseDatosFalsa();
        private readonly NavegacionFalsa _navegacion = new NavegacionFalsa();
        private readonly DialogoFalso _dialogo = new DialogoFalso();
        private readonly ArchivosFalsos _archivos = new ArchivosFalsos();

        private async Task CrearReservasDeDiciembre()
        {
            await _db.GuardarAsync(Nodos.Hotel, "1", new Hotel { idhotel = 1, nombre = "Aurum Punta Cana" });
            await _db.GuardarAsync(Nodos.Habitacion, "1", new Habitacion { idhabitacion = 1, nombre = "Doble", capacidad = 2 });
            await _db.GuardarAsync(Nodos.Usuario, "uid-cli", new Usuario { idusuario = 2, usuario = "dgerman", nombres = "Daniel", apellidos = "Germán" });
            foreach (var id in new[] { 1, 2 })
            {
                await _db.GuardarAsync(Nodos.Reserva, id.ToString(), new Reserva
                {
                    idreserva = id, hotel_id = 1, habitacion_id = 1, cliente_id = 2, nombretomador = "Daniel Germán",
                    fechainicio = new DateTime(2026, 12, 1 + id), fechafin = new DateTime(2026, 12, 3 + id),
                    cantidad = 1, ocupacion = 2, precio = 9000m,
                });
            }
        }

        /// <summary>Cuenta los avisos de cambio de una propiedad.</summary>
        private static List<string> Escuchar(VistaModeloBase vm)
        {
            var avisos = new List<string>();
            vm.PropertyChanged += (s, e) => avisos.Add(e.PropertyName);
            return avisos;
        }

        [Fact]
        public async Task Reporte_DesactivarFechasTrasNoEncontrarNada_ReemplazaLaListaDeUnaVez()
        {
            await CrearReservasDeDiciembre();
            // Hoy es noviembre: el rango por defecto (el mes actual) no tiene reservas. Asi lo vio el usuario.
            var vm = new ReporteViewModel(_db, _dialogo, _archivos, () => new DateTime(2026, 11, 20));
            await vm.CargarAsync();
            Assert.Equal(2, vm.Filas.Count);

            // 1. Activar el filtro de fechas: no hay nada en noviembre.
            vm.UsarFechas = true;
            Assert.Empty(vm.Filas);
            Assert.Equal(ReporteViewModel.SinReservasEnFechas, vm.MensajeVacio);

            // 2. Desactivarlo (el paso que cerraba la app): vuelven las 2 filas en UN solo cambio.
            var listaVacia = vm.Filas;
            var avisos = Escuchar(vm);
            vm.UsarFechas = false;

            Assert.Equal(2, vm.Filas.Count);
            Assert.NotSame(listaVacia, vm.Filas);                                   // lista nueva, no la misma rellenada
            Assert.False(vm.Filas is INotifyCollectionChanged);                     // sin avisos de Add fila por fila
            Assert.Equal(1, avisos.Count(a => a == nameof(ReporteViewModel.Filas)));
            Assert.Null(vm.MensajeVacio);
        }

        [Fact]
        public async Task Reporte_CambiarDeHotelTrasNoEncontrarNada_TambienReemplazaDeUnaVez()
        {
            // Segundo cierre del logcat (23:19): el mismo fallo, entrando por el selector de hotel.
            await CrearReservasDeDiciembre();
            await _db.GuardarAsync(Nodos.Hotel, "2", new Hotel { idhotel = 2, nombre = "Aurum Samaná" });
            var vm = new ReporteViewModel(_db, _dialogo, _archivos, () => new DateTime(2026, 11, 20));
            await vm.CargarAsync();

            vm.IndiceHotel = 2;   // Aurum Samaná: sin reservas
            Assert.Empty(vm.Filas);
            Assert.Equal(ReporteViewModel.SinReservasConFiltros, vm.MensajeVacio);

            var avisos = Escuchar(vm);
            vm.IndiceHotel = 1;
            Assert.Equal(2, vm.Filas.Count);
            Assert.Equal(1, avisos.Count(a => a == nameof(ReporteViewModel.Filas)));
        }

        [Fact]
        public async Task Reporte_SinNingunaReserva_LoDiceClaro()
        {
            var vm = new ReporteViewModel(_db, _dialogo, _archivos, () => new DateTime(2026, 11, 20));
            await vm.CargarAsync();

            Assert.Equal(ReporteViewModel.SinReservas, vm.MensajeVacio);
        }

        [Fact]
        public async Task Reporte_RangoAlReves_SoloMuestraElErrorDeFechas()
        {
            await CrearReservasDeDiciembre();
            var vm = new ReporteViewModel(_db, _dialogo, _archivos, () => new DateTime(2026, 11, 20));
            await vm.CargarAsync();

            vm.UsarFechas = true;
            vm.Hasta = vm.Desde.AddDays(-1);

            Assert.NotNull(vm.ErrorFechas);
            Assert.Null(vm.MensajeVacio);   // no dos mensajes a la vez
        }

        [Fact]
        public async Task Mantenimientos_BuscarSinResultadosYBorrarLaBusqueda_ReemplazaDeUnaVez()
        {
            // Mismo patron en la lista de todos los mantenimientos y "Mis reservas": buscar algo que no
            // existe vacia la lista; borrar la busqueda la volvia a llenar fila por fila.
            await _db.GuardarAsync(Nodos.Habitacion, "1", new Habitacion { idhabitacion = 1, nombre = "Doble", capacidad = 2 });
            await _db.GuardarAsync(Nodos.Habitacion, "2", new Habitacion { idhabitacion = 2, nombre = "Suite", capacidad = 4 });
            var vm = new HabitacionesViewModel(_db, _navegacion, _dialogo);
            await vm.CargarAsync();

            vm.Busqueda = "penthouse";
            Assert.Empty(vm.Filas);
            Assert.Equal("Nada coincide con «penthouse».", vm.MensajeVacio);

            var avisos = Escuchar(vm);
            vm.Busqueda = "";

            Assert.Equal(2, vm.Filas.Count);
            Assert.False(vm.Filas is INotifyCollectionChanged);
            Assert.Equal(1, avisos.Count(a => a == nameof(ListaMantenimientoViewModel.Filas)));
            Assert.Null(vm.MensajeVacio);
        }

        [Fact]
        public async Task Mantenimientos_ListaSinRegistros_MuestraSuTextoVacio()
        {
            var vm = new HabitacionesViewModel(_db, _navegacion, _dialogo);
            await vm.CargarAsync();

            Assert.Equal(vm.TextoVacio, vm.MensajeVacio);
        }

        [Fact]
        public void NingunaPaginaUsaEmptyViewNiColeccionesQueSeRellenanFilaPorFila()
        {
            var raiz = BuscarProyectoCompartido();
            var paginas = Directory.GetFiles(Path.Combine(raiz, "Views"), "*.xaml");
            var viewModels = Directory.GetFiles(Path.Combine(raiz, "ViewModels"), "*.cs");

            Assert.NotEmpty(paginas);
            Assert.DoesNotContain(paginas, p => File.ReadAllText(p).Contains("<CollectionView.EmptyView>"));
            Assert.DoesNotContain(viewModels, v => File.ReadAllText(v).Contains("ObservableCollection<"));
        }

        private static string BuscarProyectoCompartido()
        {
            var dir = new DirectoryInfo(AppContext.BaseDirectory);
            while (dir != null && !File.Exists(Path.Combine(dir.FullName, "AurumPalace.sln")))
            {
                dir = dir.Parent;
            }

            return Path.Combine(dir.FullName, "src", "AurumPalace");
        }
    }
}
