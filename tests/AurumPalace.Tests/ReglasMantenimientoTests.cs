using System.Collections.Generic;
using System.Linq;
using AurumPalace.Models;
using AurumPalace.Services;
using AurumPalace.ViewModels;
using Xunit;

namespace AurumPalace.Tests
{
    /// <summary>
    /// Reglas de los mantenimientos (especificacion 5, puntos 5, 7 y 8): validaciones de cada formulario,
    /// cuando no se puede eliminar, y la lectura de nodos que Firebase devuelve como arreglo.
    /// </summary>
    public class ReglasMantenimientoTests
    {
        private static readonly List<Administrador> Administradores = new List<Administrador>
        {
            new Administrador { administrador_id = 1, nombre = "María Gómez", is_active = true },
            new Administrador { administrador_id = 2, nombre = "Luis Peña", is_active = false },
        };

        private static Hotel HotelValido() => new Hotel
        {
            idhotel = 1,
            nombre = "Aurum Punta Cana",
            categoria = 5,
            domicilio = "Av. España 1",
            localidad = "Bávaro",
            provincia = "La Altagracia",
            codpostal = "23000",
            telefono = "809-555-0101",
            administrador_id = 1,
        };

        // ---------- Hotel ----------

        [Fact]
        public void Hotel_Valido_NoTieneErrores()
        {
            Assert.Empty(ValidadorMantenimientos.ValidarHotel(HotelValido(), new List<Hotel>(), Administradores));
        }

        [Fact]
        public void Hotel_NombreRepetido_SinImportarMayusculasNiEspacios()
        {
            var otros = new[] { new Hotel { idhotel = 2, nombre = "aurum  PUNTA cana " } };

            var errores = ValidadorMantenimientos.ValidarHotel(HotelValido(), otros, Administradores);

            Assert.Equal("Ya existe un hotel con ese nombre.", errores[ValidadorMantenimientos.CampoNombre]);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(6)]
        public void Hotel_CategoriaFueraDe1a5(byte categoria)
        {
            var h = HotelValido();
            h.categoria = categoria;

            Assert.Contains(ValidadorMantenimientos.CampoCategoria, ValidadorMantenimientos.ValidarHotel(h, new List<Hotel>(), Administradores).Keys);
        }

        [Fact]
        public void Hotel_SinDireccionNiAdministradorActivo()
        {
            var h = HotelValido();
            h.domicilio = " ";
            h.localidad = null;
            h.provincia = "";
            h.administrador_id = 2; // inactivo

            var errores = ValidadorMantenimientos.ValidarHotel(h, new List<Hotel>(), Administradores);

            Assert.Contains(ValidadorMantenimientos.CampoDomicilio, errores.Keys);
            Assert.Contains(ValidadorMantenimientos.CampoLocalidad, errores.Keys);
            Assert.Contains(ValidadorMantenimientos.CampoProvincia, errores.Keys);
            Assert.Contains(ValidadorMantenimientos.CampoAdministrador, errores.Keys);
        }

        [Theory]
        [InlineData("", true)]
        [InlineData("23000", true)]
        [InlineData("2300", false)]
        [InlineData("2300A", false)]
        public void Hotel_CodigoPostalOpcionalDe5Digitos(string codigo, bool valido)
        {
            var h = HotelValido();
            h.codpostal = codigo;

            var errores = ValidadorMantenimientos.ValidarHotel(h, new List<Hotel>(), Administradores);

            Assert.Equal(!valido, errores.ContainsKey(ValidadorMantenimientos.CampoCodPostal));
        }

        [Theory]
        [InlineData("809-555-0101", true)]
        [InlineData("+1 (809) 555 0101", true)]
        [InlineData("5550101", true)]
        [InlineData("555010", false)]
        [InlineData("1234567890123456", false)]
        [InlineData("809-555-ABCD", false)]
        [InlineData("809+5550101", false)]
        [InlineData(null, false)]
        public void Telefono_De7a15Digitos(string telefono, bool valido)
        {
            Assert.Equal(valido, ValidadorMantenimientos.TelefonoValido(telefono));
        }

        // ---------- Habitacion y administrador ----------

        [Theory]
        [InlineData(0, false)]
        [InlineData(1, true)]
        [InlineData(10, true)]
        [InlineData(11, false)]
        public void Habitacion_CapacidadDe1a10(byte capacidad, bool valida)
        {
            var errores = ValidadorMantenimientos.ValidarHabitacion(
                new Habitacion { nombre = "Doble", capacidad = capacidad }, new List<Habitacion>());

            Assert.Equal(!valida, errores.ContainsKey(ValidadorMantenimientos.CampoCapacidad));
        }

        [Fact]
        public void Habitacion_NombreRepetido()
        {
            var errores = ValidadorMantenimientos.ValidarHabitacion(
                new Habitacion { nombre = "suite", capacidad = 2 }, new[] { new Habitacion { idhabitacion = 1, nombre = "Suite" } });

            Assert.Contains(ValidadorMantenimientos.CampoNombre, errores.Keys);
        }

        [Fact]
        public void Administrador_NecesitaNombre()
        {
            Assert.Contains(ValidadorMantenimientos.CampoNombre,
                ValidadorMantenimientos.ValidarAdministrador(new Administrador { nombre = "J" }).Keys);
            Assert.Empty(ValidadorMantenimientos.ValidarAdministrador(new Administrador { nombre = "Juan" }));
        }

        // ---------- Usuario ----------

        private static Usuario UsuarioValido(string uid = "uid-1") => new Usuario
        {
            IdFirebase = uid,
            idusuario = 1,
            usuario = "anap",
            nombres = "Ana",
            apellidos = "Pérez",
            correo = "ana@prueba.test",
            is_active = true,
            is_admin = true,
        };

        [Fact]
        public void Usuario_NombreDeUsuarioRepetido()
        {
            var otros = new[] { new Usuario { IdFirebase = "uid-2", usuario = "ANAP" } };

            var errores = ValidadorMantenimientos.ValidarUsuario(UsuarioValido(), otros, "uid-9");

            Assert.Contains(ValidadorMantenimientos.CampoUsuario, errores.Keys);
        }

        [Fact]
        public void Usuario_NoPuedeDesactivarseNiQuitarseAdmin()
        {
            var u = UsuarioValido();
            u.is_active = false;
            u.is_admin = false;

            var errores = ValidadorMantenimientos.ValidarUsuario(u, new List<Usuario>(), "uid-1");

            Assert.Contains(ValidadorMantenimientos.CampoActivo, errores.Keys);
            Assert.Contains(ValidadorMantenimientos.CampoEsAdmin, errores.Keys);
        }

        [Fact]
        public void Usuario_OtroAdministradorSiPuedeDesactivarlo()
        {
            var u = UsuarioValido();
            u.is_active = false;
            u.is_admin = false;

            Assert.Empty(ValidadorMantenimientos.ValidarUsuario(u, new List<Usuario>(), "uid-otro"));
        }

        // ---------- No eliminar ----------

        [Fact]
        public void Eliminar_AdministradorConHoteles_NoSePuede()
        {
            var hoteles = new[] { new Hotel { administrador_id = 1 }, new Hotel { administrador_id = 1 } };

            Assert.Equal("No se puede eliminar: administra 2 hoteles. Puedes desactivarlo.",
                ReglasEliminacion.Administrador(Administradores[0], hoteles));
            Assert.Null(ReglasEliminacion.Administrador(Administradores[1], hoteles));
        }

        [Fact]
        public void Eliminar_HotelConTiposOReservas_NoSePuede()
        {
            var h = HotelValido();
            var sinNada = new List<TipoHabitacion>();

            Assert.NotNull(ReglasEliminacion.Hotel(h, new[] { new TipoHabitacion { hotel_id = 1, habitacion_id = 3 } }, new List<Reserva>()));
            Assert.NotNull(ReglasEliminacion.Hotel(h, sinNada, new[] { new Reserva { hotel_id = 1 } }));
            Assert.Null(ReglasEliminacion.Hotel(h, new[] { new TipoHabitacion { hotel_id = 2 } }, new[] { new Reserva { hotel_id = 2 } }));
        }

        [Fact]
        public void Eliminar_HabitacionUsada_NoSePuede()
        {
            var h = new Habitacion { idhabitacion = 3, nombre = "Doble" };

            Assert.NotNull(ReglasEliminacion.Habitacion(h, new[] { new TipoHabitacion { hotel_id = 1, habitacion_id = 3 } }, new List<Reserva>()));
            Assert.NotNull(ReglasEliminacion.Habitacion(h, new List<TipoHabitacion>(), new[] { new Reserva { habitacion_id = 3 } }));
            Assert.Null(ReglasEliminacion.Habitacion(h, new List<TipoHabitacion>(), new List<Reserva>()));
        }

        [Fact]
        public void Eliminar_UsuarioASiMismoOConReservas_NoSePuede()
        {
            var u = UsuarioValido();

            Assert.Equal("No puedes eliminar tu propia cuenta.", ReglasEliminacion.Usuario(u, "uid-1", new List<Reserva>()));
            Assert.NotNull(ReglasEliminacion.Usuario(u, "uid-otro", new[] { new Reserva { cliente_id = 1 } }));
            Assert.Null(ReglasEliminacion.Usuario(u, "uid-otro", new[] { new Reserva { cliente_id = 2 } }));
        }

        // ---------- Lectura de nodos y formatos ----------

        [Fact]
        public void LeerNodo_AceptaElArregloQueDevuelveFirebaseConClavesNumericas()
        {
            var json = "[null,{\"idhotel\":1,\"nombre\":\"Uno\"},null,{\"idhotel\":3,\"nombre\":\"Tres\"}]";

            var hoteles = JsonFirebase.LeerNodo<Hotel>(json);

            Assert.Equal(new[] { "1", "3" }, hoteles.Keys.OrderBy(k => k));
            Assert.Equal("Tres", hoteles["3"].nombre);
        }

        [Fact]
        public void LeerNodo_AceptaObjetoYNodoVacio()
        {
            var tipos = JsonFirebase.LeerNodo<TipoHabitacion>("{\"1_2\":{\"hotel_id\":1,\"habitacion_id\":2,\"precio\":95.5}}");

            Assert.Equal(95.5m, tipos["1_2"].precio);
            Assert.Empty(JsonFirebase.LeerNodo<Hotel>("null"));
            Assert.Empty(JsonFirebase.LeerNodo<Hotel>(""));
        }

        [Fact]
        public void Formato_EstrellasYBusquedaSinAcentos()
        {
            Assert.Equal("★★★☆☆", Formato.Estrellas(3));
            Assert.Equal("☆☆☆☆☆", Formato.Estrellas(0));
            Assert.Equal("BAVARO", Formato.ParaBuscar(" Bávaro "));
            Assert.Equal("1 hotel", Formato.Cantidad(1, "hotel", "hoteles"));
        }
    }
}
