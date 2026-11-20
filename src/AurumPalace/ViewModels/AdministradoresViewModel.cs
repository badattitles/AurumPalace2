using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AurumPalace.Models;
using AurumPalace.Services;

namespace AurumPalace.ViewModels
{
    /// <summary>
    /// Lista del nodo "administrador": las personas que dirigen hoteles (no es el permiso is_admin, D21).
    /// Cada fila dice cuantos hoteles administra.
    /// </summary>
    public class AdministradoresViewModel : ListaMantenimientoViewModel<Administrador>
    {
        private List<Hotel> _hoteles = new List<Hotel>();

        public AdministradoresViewModel() : this(null, null, null)
        {
        }

        public AdministradoresViewModel(IBaseDatosService baseDatos, INavegacionService navegacion, IDialogoService dialogo)
            : base(baseDatos, navegacion, dialogo)
        {
            Titulo = "Administradores";
        }

        public override string Icono => "ic_admin";
        public override string TextoVacio => "No hay administradores todavía. Toca «+ Agregar».";
        public override string Ayuda => "Personas que dirigen los hoteles. No es el permiso de administrador de la app.";
        protected override string Nodo => Nodos.Administrador;

        protected override async Task CargarRelacionadosAsync() => _hoteles = await LeerNodoAsync<Hotel>(Nodos.Hotel);

        protected override IEnumerable<Administrador> Ordenar(IEnumerable<Administrador> registros) =>
            registros.OrderBy(a => a.nombre);

        protected override FilaMantenimiento CrearFila(Administrador a)
        {
            var hoteles = _hoteles.Count(h => h.administrador_id == a.administrador_id);
            var detalle = hoteles == 0 ? "Sin hoteles asignados" : "Administra " + Formato.Cantidad(hoteles, "hotel", "hoteles");
            return new FilaMantenimiento(a.nombre, detalle, a.is_active ? null : "Inactivo", a);
        }

        protected override object CrearFormulario(Administrador a) =>
            new AdministradorFormularioViewModel(a, BaseDatos, Navegacion, Dialogo);
    }

    /// <summary>Formulario de un administrador: nombre y si esta activo.</summary>
    public class AdministradorFormularioViewModel : FormularioMantenimientoViewModel<Administrador>
    {
        private string _nombre;
        private bool _activo = true;

        public AdministradorFormularioViewModel(Administrador original, IBaseDatosService baseDatos, INavegacionService navegacion, IDialogoService dialogo)
            : base(original, baseDatos, navegacion, dialogo)
        {
            Titulo = EsNuevo ? "Nuevo administrador" : "Editar administrador";
            if (original != null)
            {
                _nombre = original.nombre;
                _activo = original.is_active;
            }
        }

        public string Nombre
        {
            get => _nombre;
            set => EstablecerPropiedad(ref _nombre, value);
        }

        public bool Activo
        {
            get => _activo;
            set => EstablecerPropiedad(ref _activo, value);
        }

        public string ErrorNombre => Error(ValidadorMantenimientos.CampoNombre);

        protected override string Nodo => Nodos.Administrador;
        protected override string MensajeGuardado => "Administrador guardado.";
        protected override string MensajeEliminado => "Administrador eliminado.";
        protected override string PreguntaEliminar => $"¿Eliminar a {Original?.nombre}?";

        protected override Administrador Construir() => new Administrador
        {
            administrador_id = Original?.administrador_id ?? 0,
            nombre = (Nombre ?? "").Trim(),
            is_active = Activo,
        };

        protected override void AsignarIdNuevo(Administrador registro, IReadOnlyCollection<Administrador> existentes) =>
            registro.administrador_id = GeneradorId.Siguiente(existentes.Select(a => a.administrador_id));

        protected override Task<Dictionary<string, string>> ValidarAsync(Administrador registro, IReadOnlyCollection<Administrador> otros) =>
            Task.FromResult(ValidadorMantenimientos.ValidarAdministrador(registro));

        protected override async Task<string> MotivoNoEliminarAsync(Administrador registro) =>
            ReglasEliminacion.Administrador(registro, await LeerNodoAsync<Hotel>(Nodos.Hotel));
    }
}
