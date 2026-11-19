using System;
using System.Linq;
using AurumPalace.Models;
using AurumPalace.Services;
using Newtonsoft.Json.Linq;
using Xunit;

namespace AurumPalace.Tests
{
    /// <summary>
    /// Comprueba que los modelos se guardan en Firebase con los nombres EXACTOS del documento
    /// y que los datos auxiliares (claves, nombre completo) no se cuelan como campos.
    /// </summary>
    public class ModelosTests
    {
        [Fact]
        public void Usuario_ValoresPorDefectoDelDocumento()
        {
            var u = new Usuario();

            Assert.True(u.is_active);
            Assert.False(u.is_admin);
            Assert.Equal(Usuario.MarcadorClave, u.clave);
        }

        [Fact]
        public void Usuario_SeGuardaConLosCamposExactos_YSinElUid()
        {
            var u = new Usuario
            {
                IdFirebase = "uid-123",
                idusuario = 7,
                usuario = "oliver",
                nombres = "Oliver",
                apellidos = "Tejeda",
                correo = "o@ejemplo.com",
                fechacreacion = new DateTime(2026, 11, 19, 18, 30, 0),
            };

            var texto = JsonFirebase.Escribir(u);
            var json = JObject.Parse(texto);

            var esperados = new[] { "idusuario", "usuario", "nombres", "apellidos", "correo", "clave", "is_active", "is_admin", "fechacreacion" };
            Assert.Equal(esperados, json.Properties().Select(p => p.Name));
            Assert.Contains("\"fechacreacion\":\"2026-11-19T18:30:00\"", texto);
        }

        [Fact]
        public void Reserva_SeGuardaConLosCamposExactos()
        {
            var json = JObject.Parse(JsonFirebase.Escribir(new Reserva { nombretomador = "Ana" }));

            var esperados = new[] { "idreserva", "fechainicio", "fechafin", "precio", "ocupacion", "nombretomador", "cantidad", "cliente_id", "hotel_id", "habitacion_id" };
            Assert.Equal(esperados, json.Properties().Select(p => p.Name));
        }

        [Fact]
        public void TipoHabitacion_UsaClaveCompuesta()
        {
            var tipo = new TipoHabitacion { hotel_id = 3, habitacion_id = 5 };
            var reserva = new Reserva { hotel_id = 3, habitacion_id = 5 };

            Assert.Equal("3_5", tipo.ClaveFirebase);
            Assert.Equal(tipo.ClaveFirebase, reserva.ClaveTipoHabitacion);
        }

        [Fact]
        public void Entidades_UsanSuIdComoClave()
        {
            Assert.Equal("4", new Hotel { idhotel = 4 }.ClaveFirebase);
            Assert.Equal("2", new Habitacion { idhabitacion = 2 }.ClaveFirebase);
            Assert.Equal("9", new Administrador { administrador_id = 9 }.ClaveFirebase);
            Assert.Equal("11", new Reserva { idreserva = 11 }.ClaveFirebase);
        }

        [Fact]
        public void Hotel_SeLeeDesdeJsonDeFirebase()
        {
            var json = "{\"idhotel\":1,\"nombre\":\"Aurum Punta Cana\",\"categoria\":5,\"administrador_id\":2}";

            var hotel = JsonFirebase.Leer<Hotel>(json);

            Assert.Equal(1, hotel.idhotel);
            Assert.Equal((byte)5, hotel.categoria);
            Assert.Equal(2, hotel.administrador_id);
        }
    }
}
