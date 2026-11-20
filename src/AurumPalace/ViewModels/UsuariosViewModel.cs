using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AurumPalace.Models;
using AurumPalace.Services;

namespace AurumPalace.ViewModels
{
    /// <summary>
    /// Lista del nodo "usuario". No tiene "+ Agregar": una cuenta nueva necesita contrasena, y esa solo se
    /// crea desde la pantalla de registro (especificacion 3.4). Aqui se editan los datos y los permisos.
    /// </summary>
    public class UsuariosViewModel : ListaMantenimientoViewModel<Usuario>
    {
        private ISesionService _sesion;

        public UsuariosViewModel() : this(null, null, null, null)
        {
        }

        public UsuariosViewModel(IBaseDatosService baseDatos, INavegacionService navegacion, IDialogoService dialogo, ISesionService sesion)
            : base(baseDatos, navegacion, dialogo)
        {
            _sesion = sesion;
            Titulo = "Usuarios";
        }

        public override string Icono => "ic_user";
        public override bool PuedeAgregar => false;
        public override string Ayuda => "Las cuentas nuevas se crean desde «Regístrate» en la pantalla de acceso.";
        public override string TextoVacio => "No hay usuarios.";
        protected override string Nodo => Nodos.Usuario;

        /// <summary>La clave del registro es el uid de Firebase Auth: se guarda en IdFirebase.</summary>
        protected override Usuario AlLeer(string clave, Usuario u)
        {
            u.IdFirebase = clave;
            return u;
        }

        protected override IEnumerable<Usuario> Ordenar(IEnumerable<Usuario> registros) => registros.OrderBy(u => u.idusuario);

        protected override FilaMantenimiento CrearFila(Usuario u)
        {
            var etiqueta = !u.is_active ? "Inactivo" : u.is_admin ? "Admin" : null;
            return new FilaMantenimiento(u.NombreCompleto, $"{u.usuario} · {u.correo}", etiqueta, u);
        }

        protected override object CrearFormulario(Usuario u) =>
            new UsuarioFormularioViewModel(u, BaseDatos, Navegacion, Dialogo, Servicio(ref _sesion));
    }

    /// <summary>
    /// Formulario de un usuario existente: usuario, nombres, apellidos, is_active e is_admin.
    /// El correo es de solo lectura (es el de su cuenta de Firebase Auth). Nadie puede desactivarse,
    /// quitarse el permiso de administrador ni eliminarse a si mismo.
    /// </summary>
    public class UsuarioFormularioViewModel : FormularioMantenimientoViewModel<Usuario>
    {
        private readonly ISesionService _sesion;
        private string _usuario;
        private string _nombres;
        private string _apellidos;
        private bool _activo;
        private bool _esAdmin;

        public UsuarioFormularioViewModel(Usuario original, IBaseDatosService baseDatos, INavegacionService navegacion, IDialogoService dialogo, ISesionService sesion)
            : base(original, baseDatos, navegacion, dialogo)
        {
            _sesion = sesion;
            Titulo = "Editar usuario";
            _usuario = original.usuario;
            _nombres = original.nombres;
            _apellidos = original.apellidos;
            _activo = original.is_active;
            _esAdmin = original.is_admin;
        }

        public string Usuario { get => _usuario; set => EstablecerPropiedad(ref _usuario, value); }
        public string Nombres { get => _nombres; set => EstablecerPropiedad(ref _nombres, value); }
        public string Apellidos { get => _apellidos; set => EstablecerPropiedad(ref _apellidos, value); }
        public bool Activo { get => _activo; set => EstablecerPropiedad(ref _activo, value); }
        public bool EsAdmin { get => _esAdmin; set => EstablecerPropiedad(ref _esAdmin, value); }

        public string Correo => Original.correo;
        public string Codigo => $"Usuario n.º {Original.idusuario} · creado el {Original.fechacreacion:dd/MM/yyyy}";

        /// <summary>True si el registro es el de quien tiene la sesion abierta.</summary>
        public bool EsUnoMismo => Original.IdFirebase != null && Original.IdFirebase == _sesion?.Uid;

        /// <summary>Aviso para quien se edita a si mismo (null para los demas).</summary>
        public string AvisoUnoMismo => EsUnoMismo ? "Es tu cuenta: no puedes desactivarte, quitarte el permiso ni eliminarte." : null;

        public override bool PuedeEliminar => !EsUnoMismo;

        public string ErrorUsuario => Error(ValidadorMantenimientos.CampoUsuario);
        public string ErrorNombres => Error(ValidadorMantenimientos.CampoNombres);
        public string ErrorApellidos => Error(ValidadorMantenimientos.CampoApellidos);
        public string ErrorActivo => Error(ValidadorMantenimientos.CampoActivo);
        public string ErrorEsAdmin => Error(ValidadorMantenimientos.CampoEsAdmin);

        protected override string Nodo => Nodos.Usuario;
        protected override string MensajeGuardado => "Usuario guardado.";
        protected override string MensajeEliminado => "Registro del usuario eliminado. Su cuenta de acceso ya no podrá entrar.";

        protected override string PreguntaEliminar =>
            $"¿Eliminar a {Original.NombreCompleto}? Ya no podrá entrar a la app. Si solo quieres bloquearlo, mejor desactívalo.";

        protected override Usuario AlLeer(string clave, Usuario u)
        {
            u.IdFirebase = clave;
            return u;
        }

        /// <summary>Copia lo que no se edita aqui (id, correo, clave, fecha) y cambia solo lo del formulario.</summary>
        protected override Usuario Construir() => new Usuario
        {
            IdFirebase = Original.IdFirebase,
            idusuario = Original.idusuario,
            usuario = (Usuario ?? "").Trim(),
            nombres = (Nombres ?? "").Trim(),
            apellidos = (Apellidos ?? "").Trim(),
            correo = Original.correo,
            clave = Models.Usuario.MarcadorClave,
            is_active = Activo,
            is_admin = EsAdmin,
            fechacreacion = Original.fechacreacion,
        };

        /// <summary>Los usuarios no se crean aqui, asi que nunca hace falta un id nuevo.</summary>
        protected override void AsignarIdNuevo(Usuario registro, IReadOnlyCollection<Usuario> existentes)
        {
        }

        protected override Task<Dictionary<string, string>> ValidarAsync(Usuario registro, IReadOnlyCollection<Usuario> otros) =>
            Task.FromResult(ValidadorMantenimientos.ValidarUsuario(registro, otros, _sesion?.Uid));

        protected override async Task<string> MotivoNoEliminarAsync(Usuario registro) =>
            ReglasEliminacion.Usuario(registro, _sesion?.Uid, await LeerNodoAsync<Reserva>(Nodos.Reserva));

        /// <summary>Si te editaste a ti mismo, el menu y el saludo usan tus datos nuevos.</summary>
        protected override void DespuesDeGuardar(Usuario registro)
        {
            if (EsUnoMismo)
            {
                _sesion.AsignarUsuario(registro);
            }
        }
    }
}
