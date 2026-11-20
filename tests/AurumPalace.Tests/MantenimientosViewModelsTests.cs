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
    /// Flujo completo de los mantenimientos de la Fase 3 (lista y formulario) con Firebase SIMULADO:
    /// ninguna prueba escribe en la base real (regla del usuario para la Fase 3).
    /// </summary>
    public class MantenimientosViewModelsTests
    {
        private readonly BaseDatosFalsa _db = new BaseDatosFalsa();
        private readonly NavegacionFalsa _navegacion = new NavegacionFalsa();
        private readonly DialogoFalso _dialogo = new DialogoFalso();
        private readonly SesionService _sesion = new SesionService();

        private Task Poner<T>(string nodo, string clave, T registro) => _db.GuardarAsync(nodo, clave, registro);

        private T Leer<T>(string nodo, string clave) where T : class => _db.ObtenerAsync<T>(nodo, clave).Result;

        private int Cuantos(string nodo) => _db.Nodos.TryGetValue(nodo, out var registros) ? registros.Count : 0;

        // ---------- Menu de Mantenimiento ----------

        [Fact]
        public async Task Menu_TieneLos6MantenimientosYAbreLaLista()
        {
            var vm = new MantenimientoViewModel(_navegacion);

            Assert.Equal(6, vm.Opciones.Count);
            await vm.AbrirAsync(vm.Opciones.First(o => o.Destino == Mantenimiento.Hoteles));

            Assert.Equal(new[] { "Lista:Hoteles" }, _navegacion.Destinos);
            Assert.Null(vm.OpcionSeleccionada);
        }

        // ---------- Habitaciones ----------

        [Fact]
        public async Task Habitacion_Nueva_SeGrabaConId1AvisaYVuelve()
        {
            var vm = new HabitacionFormularioViewModel(null, _db, _navegacion, _dialogo) { Nombre = " Doble ", Capacidad = 2 };

            Assert.True(vm.EsNuevo);
            await vm.GuardarAsync();

            var guardada = Leer<Habitacion>(Nodos.Habitacion, "1");
            Assert.Equal("Doble", guardada.nombre);
            Assert.Equal(2, guardada.capacidad);
            Assert.Equal(new[] { "Habitación guardada." }, _dialogo.Avisos);
            Assert.Equal(new[] { "Volver" }, _navegacion.Destinos);
        }

        [Fact]
        public async Task Habitacion_Nueva_TomaElSiguienteIdYNoRepiteNombre()
        {
            await Poner(Nodos.Habitacion, "4", new Habitacion { idhabitacion = 4, nombre = "Suite", capacidad = 4 });

            var repetida = new HabitacionFormularioViewModel(null, _db, _navegacion, _dialogo) { Nombre = "suite", Capacidad = 2 };
            await repetida.GuardarAsync();
            Assert.Equal("Ya existe una habitación con ese nombre.", repetida.ErrorNombre);
            Assert.Empty(_navegacion.Destinos);

            var nueva = new HabitacionFormularioViewModel(null, _db, _navegacion, _dialogo) { Nombre = "Sencilla", Capacidad = 1 };
            await nueva.GuardarAsync();
            Assert.Equal("Sencilla", Leer<Habitacion>(Nodos.Habitacion, "5").nombre);
        }

        [Fact]
        public async Task Habitacion_Editar_ConservaElIdYSePuedeDejarElMismoNombre()
        {
            var original = new Habitacion { idhabitacion = 2, nombre = "Doble", capacidad = 2 };
            await Poner(Nodos.Habitacion, "2", original);
            var vm = new HabitacionFormularioViewModel(original, _db, _navegacion, _dialogo) { Capacidad = 3 };

            Assert.True(vm.EsEdicion);
            await vm.GuardarAsync();

            Assert.Null(vm.ErrorNombre);
            Assert.Equal(1, Cuantos(Nodos.Habitacion));
            Assert.Equal(3, Leer<Habitacion>(Nodos.Habitacion, "2").capacidad);
        }

        [Fact]
        public async Task Habitacion_EliminarUsadaEnUnTipo_MuestraElMotivoYNoBorra()
        {
            var h = new Habitacion { idhabitacion = 3, nombre = "Doble", capacidad = 2 };
            await Poner(Nodos.Habitacion, "3", h);
            await Poner(Nodos.TipoHabitacion, "1_3", new TipoHabitacion { hotel_id = 1, habitacion_id = 3, precio = 90 });
            var vm = new HabitacionFormularioViewModel(h, _db, _navegacion, _dialogo);

            await vm.EliminarAsync();

            Assert.StartsWith("No se puede eliminar", vm.MensajeError);
            Assert.Equal(1, Cuantos(Nodos.Habitacion));
            Assert.Empty(_navegacion.Destinos);
        }

        [Fact]
        public async Task Habitacion_EliminarLibre_PreguntaBorraYVuelve()
        {
            var h = new Habitacion { idhabitacion = 3, nombre = "Doble", capacidad = 2 };
            await Poner(Nodos.Habitacion, "3", h);
            var vm = new HabitacionFormularioViewModel(h, _db, _navegacion, _dialogo);

            await vm.EliminarAsync();

            Assert.Equal(1, _dialogo.Preguntas);
            Assert.Equal(0, Cuantos(Nodos.Habitacion));
            Assert.Equal(new[] { "Habitación eliminada." }, _dialogo.Avisos);
            Assert.Equal(new[] { "Volver" }, _navegacion.Destinos);
        }

        [Fact]
        public async Task Habitacion_EliminarCancelado_NoHaceNada()
        {
            var h = new Habitacion { idhabitacion = 3, nombre = "Doble", capacidad = 2 };
            await Poner(Nodos.Habitacion, "3", h);
            _dialogo.Respuesta = false;

            await new HabitacionFormularioViewModel(h, _db, _navegacion, _dialogo).EliminarAsync();

            Assert.Equal(1, Cuantos(Nodos.Habitacion));
            Assert.Empty(_navegacion.Destinos);
        }

        [Fact]
        public async Task Formulario_ErrorDeFirebase_SeMuestraEnEspanol()
        {
            _db.FallarAlGuardar = "Permission denied";
            var vm = new HabitacionFormularioViewModel(null, _db, _navegacion, _dialogo) { Nombre = "Doble", Capacidad = 2 };

            await vm.GuardarAsync();

            Assert.Equal("No tienes permiso para esta operación.", vm.MensajeError);
            Assert.False(vm.EstaOcupado);
            Assert.Empty(_navegacion.Destinos);
        }

        // ---------- Hoteles y administradores ----------

        private async Task CrearAdministradores()
        {
            await Poner(Nodos.Administrador, "1", new Administrador { administrador_id = 1, nombre = "María Gómez", is_active = true });
            await Poner(Nodos.Administrador, "2", new Administrador { administrador_id = 2, nombre = "Luis Peña", is_active = false });
        }

        private static void LlenarHotel(HotelFormularioViewModel vm)
        {
            vm.Nombre = "Aurum Punta Cana";
            vm.Categoria = 5;
            vm.Domicilio = "Av. España 1";
            vm.Localidad = "Bávaro";
            vm.Provincia = "La Altagracia";
            vm.Telefono = "809-555-0101";
        }

        [Fact]
        public async Task Hotel_ElPickerMuestraSoloAdministradoresActivos()
        {
            await CrearAdministradores();
            var vm = new HotelFormularioViewModel(null, _db, _navegacion, _dialogo);

            await vm.CargarAsync();

            Assert.Equal(new[] { "María Gómez" }, vm.NombresAdministradores);
            Assert.Equal(-1, vm.IndiceAdministrador);
            Assert.Equal("★★★☆☆", vm.Estrellas);
        }

        [Fact]
        public async Task Hotel_SinAdministradores_AvisaQueHayQueCrearUno()
        {
            var vm = new HotelFormularioViewModel(null, _db, _navegacion, _dialogo);

            await vm.CargarAsync();

            Assert.StartsWith("Primero crea un administrador", vm.MensajeError);
        }

        [Fact]
        public async Task Hotel_SinElegirAdministrador_NoSeGraba()
        {
            await CrearAdministradores();
            var vm = new HotelFormularioViewModel(null, _db, _navegacion, _dialogo);
            await vm.CargarAsync();
            LlenarHotel(vm);

            await vm.GuardarAsync();

            Assert.Equal("Elige un administrador activo.", vm.ErrorAdministrador);
            Assert.Equal(0, Cuantos(Nodos.Hotel));
        }

        [Fact]
        public async Task Hotel_Completo_SeGrabaConSuAdministrador()
        {
            await CrearAdministradores();
            var vm = new HotelFormularioViewModel(null, _db, _navegacion, _dialogo);
            await vm.CargarAsync();
            LlenarHotel(vm);
            vm.IndiceAdministrador = 0;

            await vm.GuardarAsync();

            var hotel = Leer<Hotel>(Nodos.Hotel, "1");
            Assert.Equal("Aurum Punta Cana", hotel.nombre);
            Assert.Equal(5, hotel.categoria);
            Assert.Equal(1, hotel.administrador_id);
            Assert.Equal(new[] { "Volver" }, _navegacion.Destinos);
        }

        [Fact]
        public async Task Hotel_ConAdministradorQueLuegoSeDesactivo_SePuedeEditarSinCambiarlo()
        {
            await CrearAdministradores();
            var original = new Hotel
            {
                idhotel = 7, nombre = "Aurum Santiago", categoria = 4, domicilio = "C/ Del Sol 10", localidad = "Centro",
                provincia = "Santiago", telefono = "8095550000", administrador_id = 2,
            };
            await Poner(Nodos.Hotel, "7", original);
            var vm = new HotelFormularioViewModel(original, _db, _navegacion, _dialogo);
            await vm.CargarAsync();

            Assert.Equal(new[] { "Luis Peña (inactivo)", "María Gómez" }, vm.NombresAdministradores);
            Assert.Equal(0, vm.IndiceAdministrador);
            vm.Categoria = 3;
            await vm.GuardarAsync();

            Assert.Null(vm.ErrorAdministrador);
            Assert.Equal(3, Leer<Hotel>(Nodos.Hotel, "7").categoria);
        }

        [Fact]
        public async Task Administrador_EliminarConHotel_MuestraElMotivo()
        {
            await CrearAdministradores();
            await Poner(Nodos.Hotel, "1", new Hotel { idhotel = 1, nombre = "Uno", administrador_id = 1 });
            var admin = Leer<Administrador>(Nodos.Administrador, "1");
            var vm = new AdministradorFormularioViewModel(admin, _db, _navegacion, _dialogo);

            await vm.EliminarAsync();

            Assert.Equal("No se puede eliminar: administra 1 hotel. Puedes desactivarlo.", vm.MensajeError);
            Assert.Equal(2, Cuantos(Nodos.Administrador));
        }

        [Fact]
        public async Task Administrador_Nuevo_SeGrabaActivo()
        {
            var vm = new AdministradorFormularioViewModel(null, _db, _navegacion, _dialogo) { Nombre = "Ana Ruiz" };

            await vm.GuardarAsync();

            var admin = Leer<Administrador>(Nodos.Administrador, "1");
            Assert.Equal("Ana Ruiz", admin.nombre);
            Assert.True(admin.is_active);
        }

        // ---------- Listas ----------

        [Fact]
        public async Task ListaHoteles_MuestraEstrellasYAdministradorYBuscaSinAcentos()
        {
            await CrearAdministradores();
            await Poner(Nodos.Hotel, "1", new Hotel { idhotel = 1, nombre = "Aurum Bávaro", categoria = 5, localidad = "Bávaro", provincia = "La Altagracia", administrador_id = 1 });
            await Poner(Nodos.Hotel, "2", new Hotel { idhotel = 2, nombre = "Aurum Santiago", categoria = 4, localidad = "Centro", provincia = "Santiago", administrador_id = 2 });
            var vm = new HotelesViewModel(_db, _navegacion, _dialogo);

            await vm.CargarAsync();

            Assert.Equal("2 registros", vm.Conteo);
            Assert.Equal("★★★★★ · Bávaro, La Altagracia · Adm.: María Gómez", vm.Filas[0].Detalle);

            vm.Busqueda = "bavaro";
            Assert.Single(vm.Filas);
            Assert.Equal("1 de 2 registros", vm.Conteo);

            vm.Busqueda = "";
            Assert.Equal(2, vm.Filas.Count);
        }

        [Fact]
        public async Task Lista_AgregarYTocarUnaFila_AbrenElFormulario()
        {
            await Poner(Nodos.Habitacion, "1", new Habitacion { idhabitacion = 1, nombre = "Doble", capacidad = 2 });
            var vm = new HabitacionesViewModel(_db, _navegacion, _dialogo);
            await vm.CargarAsync();

            await vm.AgregarAsync();
            Assert.True(((HabitacionFormularioViewModel)_navegacion.UltimoFormulario).EsNuevo);

            await vm.EditarAsync(vm.Filas[0]);
            var edicion = (HabitacionFormularioViewModel)_navegacion.UltimoFormulario;
            Assert.Equal("Doble", edicion.Nombre);
            Assert.Null(vm.FilaSeleccionada);
        }

        [Fact]
        public async Task ListaAdministradores_DiceCuantosHotelesTieneYMarcaInactivos()
        {
            await CrearAdministradores();
            await Poner(Nodos.Hotel, "1", new Hotel { idhotel = 1, nombre = "Uno", administrador_id = 1 });
            var vm = new AdministradoresViewModel(_db, _navegacion, _dialogo);

            await vm.CargarAsync();

            var luis = vm.Filas.Single(f => f.Titulo == "Luis Peña");
            var maria = vm.Filas.Single(f => f.Titulo == "María Gómez");
            Assert.Equal("Administra 1 hotel", maria.Detalle);
            Assert.Equal("Inactivo", luis.Etiqueta);
        }

        // ---------- Usuarios ----------

        private static Usuario Ana() => new Usuario
        {
            idusuario = 1, usuario = "anap", nombres = "Ana", apellidos = "Pérez", correo = "ana@prueba.test",
            is_active = true, is_admin = true, fechacreacion = new DateTime(2026, 11, 20, 9, 0, 0),
        };

        private static Usuario Beto() => new Usuario
        {
            idusuario = 2, usuario = "beto", nombres = "Alberto", apellidos = "Díaz", correo = "beto@prueba.test",
            is_active = true, is_admin = false, fechacreacion = new DateTime(2026, 11, 20, 10, 0, 0),
        };

        private void IniciarComoAna()
        {
            _sesion.Iniciar(new RespuestaAuth { Uid = "uid-ana", IdToken = "t", RefreshToken = "r", SegundosDeVida = 3600 });
            var ana = Ana();
            ana.IdFirebase = "uid-ana";
            _sesion.AsignarUsuario(ana);
        }

        [Fact]
        public async Task ListaUsuarios_NoPermiteAgregarYGuardaElUid()
        {
            await Poner(Nodos.Usuario, "uid-ana", Ana());
            await Poner(Nodos.Usuario, "uid-beto", Beto());
            var vm = new UsuariosViewModel(_db, _navegacion, _dialogo, _sesion);

            await vm.CargarAsync();
            await vm.AgregarAsync();

            Assert.False(vm.PuedeAgregar);
            Assert.Empty(_navegacion.Destinos);
            Assert.Equal("Admin", vm.Filas[0].Etiqueta);
            Assert.Equal("uid-beto", ((Usuario)vm.Filas[1].Entidad).IdFirebase);
        }

        [Fact]
        public async Task Usuario_UnoMismo_NoPuedeDesactivarseNiEliminarse()
        {
            IniciarComoAna();
            await Poner(Nodos.Usuario, "uid-ana", Ana());
            var yo = Ana();
            yo.IdFirebase = "uid-ana";
            var vm = new UsuarioFormularioViewModel(yo, _db, _navegacion, _dialogo, _sesion) { Activo = false };

            Assert.False(vm.PuedeEliminar);
            Assert.NotNull(vm.AvisoUnoMismo);
            await vm.GuardarAsync();

            Assert.Equal("No puedes desactivar tu propia cuenta.", vm.ErrorActivo);
            Assert.True(Leer<Usuario>(Nodos.Usuario, "uid-ana").is_active);
        }

        [Fact]
        public async Task Usuario_EditarOtro_ConservaCorreoFechaYMarcadorDeClave()
        {
            IniciarComoAna();
            await Poner(Nodos.Usuario, "uid-ana", Ana());
            await Poner(Nodos.Usuario, "uid-beto", Beto());
            var beto = Beto();
            beto.IdFirebase = "uid-beto";
            var vm = new UsuarioFormularioViewModel(beto, _db, _navegacion, _dialogo, _sesion) { Nombres = "Roberto", EsAdmin = true };

            await vm.GuardarAsync();

            var guardado = Leer<Usuario>(Nodos.Usuario, "uid-beto");
            Assert.Equal("Roberto", guardado.nombres);
            Assert.True(guardado.is_admin);
            Assert.Equal("beto@prueba.test", guardado.correo);
            Assert.Equal(Usuario.MarcadorClave, guardado.clave);
            Assert.Equal(new DateTime(2026, 11, 20, 10, 0, 0), guardado.fechacreacion);
            Assert.Equal(2, guardado.idusuario);
            Assert.Equal(2, Cuantos(Nodos.Usuario));
        }

        [Fact]
        public async Task Usuario_UsuarioRepetido_NoSeGuarda()
        {
            IniciarComoAna();
            await Poner(Nodos.Usuario, "uid-ana", Ana());
            await Poner(Nodos.Usuario, "uid-beto", Beto());
            var beto = Beto();
            beto.IdFirebase = "uid-beto";
            var vm = new UsuarioFormularioViewModel(beto, _db, _navegacion, _dialogo, _sesion) { Usuario = "AnaP" };

            await vm.GuardarAsync();

            Assert.Equal("Ese nombre de usuario ya está en uso.", vm.ErrorUsuario);
            Assert.Equal("beto", Leer<Usuario>(Nodos.Usuario, "uid-beto").usuario);
        }

        [Fact]
        public async Task Usuario_EditarseASiMismo_ActualizaLaSesion()
        {
            IniciarComoAna();
            await Poner(Nodos.Usuario, "uid-ana", Ana());
            var yo = Ana();
            yo.IdFirebase = "uid-ana";
            var vm = new UsuarioFormularioViewModel(yo, _db, _navegacion, _dialogo, _sesion) { Nombres = "Ana Lucía" };

            await vm.GuardarAsync();

            Assert.Equal("Ana Lucía", _sesion.Usuario.nombres);
        }
    }
}
