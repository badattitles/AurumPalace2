using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using AurumPalace.Models;
using AurumPalace.Services;
using Xamarin.Forms;

namespace AurumPalace.ViewModels
{
    /// <summary>
    /// Parte comun de TODOS los formularios de mantenimiento (especificacion 3.4): botones GRABAR (nuevo),
    /// ACTUALIZAR (existente), ELIMINAR (con confirmacion) y CANCELAR, mensajes junto a cada campo y el
    /// aviso de exito. No es generica para que la barra de botones (BotonesFormulario) sirva en todas las paginas.
    /// </summary>
    public abstract class FormularioMantenimientoViewModel : VistaModeloBase
    {
        private string _mensajeError;
        private Dictionary<string, string> _errores = new Dictionary<string, string>();

        protected FormularioMantenimientoViewModel(bool esNuevo)
        {
            EsNuevo = esNuevo;
            CargarCommand = new Command(async () => await CargarAsync(), () => !EstaOcupado);
            GrabarCommand = new Command(async () => await GuardarAsync(), () => !EstaOcupado);
            ActualizarCommand = new Command(async () => await GuardarAsync(), () => !EstaOcupado);
            EliminarCommand = new Command(async () => await EliminarAsync(), () => !EstaOcupado && PuedeEliminar);
            CancelarCommand = new Command(async () => await CancelarAsync());
        }

        /// <summary>True = registro nuevo (se ve GRABAR); false = edicion (se ven ACTUALIZAR y ELIMINAR).</summary>
        public bool EsNuevo { get; }

        public bool EsEdicion => !EsNuevo;

        /// <summary>Algunos registros no se eliminan desde aqui (por ejemplo, tu propio usuario).</summary>
        public virtual bool PuedeEliminar => EsEdicion;

        /// <summary>Error general (de Firebase o de una regla de eliminacion).</summary>
        public string MensajeError
        {
            get => _mensajeError;
            set => EstablecerPropiedad(ref _mensajeError, value);
        }

        /// <summary>La pagina lo ejecuta al aparecer, para leer las opciones de los Picker.</summary>
        public ICommand CargarCommand { get; }

        public ICommand GrabarCommand { get; }
        public ICommand ActualizarCommand { get; }
        public ICommand EliminarCommand { get; }
        public ICommand CancelarCommand { get; }

        /// <summary>Mensaje del campo, o null si el campo esta bien (la vista oculta el texto vacio).</summary>
        protected string Error(string campo) => _errores.TryGetValue(campo, out var mensaje) ? mensaje : null;

        /// <summary>Guarda los errores y avisa a la vista. Devuelve true si no hay ninguno.</summary>
        protected bool AsignarErrores(Dictionary<string, string> errores)
        {
            _errores = errores ?? new Dictionary<string, string>();
            // Un nombre vacio avisa que cambiaron todas las propiedades: asi se refrescan todos los Error*.
            NotificarCambio(string.Empty);
            return _errores.Count == 0;
        }

        internal virtual Task CargarAsync() => Task.CompletedTask;

        internal abstract Task GuardarAsync();

        internal abstract Task EliminarAsync();

        internal abstract Task CancelarAsync();

        /// <summary>Corre una llamada a Firebase con el indicador de "ocupado" y traduce el error si falla.</summary>
        protected async Task<bool> EjecutarAsync(System.Func<Task> accion)
        {
            CambiarOcupado(true);
            MensajeError = null;
            try
            {
                await accion();
                return true;
            }
            catch (ErrorFirebaseException ex)
            {
                MensajeError = ex.MensajeUsuario;
                return false;
            }
            finally
            {
                CambiarOcupado(false);
            }
        }

        private void CambiarOcupado(bool valor)
        {
            EstaOcupado = valor;
            ((Command)CargarCommand).ChangeCanExecute();
            ((Command)GrabarCommand).ChangeCanExecute();
            ((Command)ActualizarCommand).ChangeCanExecute();
            ((Command)EliminarCommand).ChangeCanExecute();
        }
    }

    /// <summary>
    /// Formulario de un nodo concreto (T = Hotel, Habitacion...). Hace el flujo completo con Firebase:
    /// GRABAR/ACTUALIZAR lee el nodo (para el id nuevo y la unicidad), valida y guarda; ELIMINAR confirma,
    /// revisa las reglas de "no eliminar" y borra. Cada mantenimiento solo dice como armar y validar su registro.
    /// </summary>
    public abstract class FormularioMantenimientoViewModel<T> : FormularioMantenimientoViewModel where T : class, IEntidadFirebase
    {
        private IBaseDatosService _baseDatos;
        private INavegacionService _navegacion;
        private IDialogoService _dialogo;

        protected FormularioMantenimientoViewModel(T original, IBaseDatosService baseDatos, INavegacionService navegacion, IDialogoService dialogo)
            : base(original == null)
        {
            Original = original;
            _baseDatos = baseDatos;
            _navegacion = navegacion;
            _dialogo = dialogo;
        }

        /// <summary>El registro tal como estaba al abrir el formulario (null si es nuevo).</summary>
        protected T Original { get; }

        protected IBaseDatosService BaseDatos => Servicio(ref _baseDatos);
        protected INavegacionService Navegacion => Servicio(ref _navegacion);
        protected IDialogoService Dialogo => Servicio(ref _dialogo);

        protected abstract string Nodo { get; }

        /// <summary>Por ejemplo "Hotel guardado." o "Habitación guardada.".</summary>
        protected abstract string MensajeGuardado { get; }

        protected abstract string MensajeEliminado { get; }

        /// <summary>Pregunta de confirmacion antes de eliminar.</summary>
        protected abstract string PreguntaEliminar { get; }

        /// <summary>Arma el registro con lo escrito en el formulario (conserva la clave del original).</summary>
        protected abstract T Construir();

        /// <summary>Pone el id nuevo a un registro nuevo: el mayor id del nodo + 1 (D21).</summary>
        protected abstract void AsignarIdNuevo(T registro, IReadOnlyCollection<T> existentes);

        /// <summary>Reglas del formulario. "otros" son los demas registros del nodo (para la unicidad).</summary>
        protected abstract Task<Dictionary<string, string>> ValidarAsync(T registro, IReadOnlyCollection<T> otros);

        /// <summary>Motivo por el que no se puede eliminar (ReglasEliminacion), o null si se puede.</summary>
        protected abstract Task<string> MotivoNoEliminarAsync(T registro);

        /// <summary>Permite completar el registro con su clave (Usuarios guarda el uid asi).</summary>
        protected virtual T AlLeer(string clave, T entidad) => entidad;

        /// <summary>Se llama despues de guardar con exito (Usuarios refresca la sesion si te editaste a ti).</summary>
        protected virtual void DespuesDeGuardar(T registro)
        {
        }

        internal override async Task GuardarAsync()
        {
            var guardado = false;
            await EjecutarAsync(async () =>
            {
                var todos = (await BaseDatos.ObtenerTodosAsync<T>(Nodo)).Select(r => AlLeer(r.Key, r.Value)).ToList();
                var registro = Construir();
                if (EsNuevo)
                {
                    AsignarIdNuevo(registro, todos);
                }

                // Al crear se compara con TODOS: con claves compuestas (TipoHabitacion "3_5") un registro nuevo
                // podria tener la misma clave que uno existente y lo pisaria sin avisar.
                var otros = EsNuevo ? todos : todos.Where(t => t.ClaveFirebase != registro.ClaveFirebase).ToList();
                if (!AsignarErrores(await ValidarAsync(registro, otros)))
                {
                    return;
                }

                await BaseDatos.GuardarAsync(Nodo, registro.ClaveFirebase, registro);
                DespuesDeGuardar(registro);
                guardado = true;
            });

            if (guardado)
            {
                await Dialogo.AvisarAsync("Listo", MensajeGuardado);
                await Navegacion.VolverAsync();
            }
        }

        internal override async Task EliminarAsync()
        {
            if (!PuedeEliminar || !await Dialogo.ConfirmarAsync("Eliminar", PreguntaEliminar, "Eliminar", "Cancelar"))
            {
                return;
            }

            var eliminado = false;
            await EjecutarAsync(async () =>
            {
                var motivo = await MotivoNoEliminarAsync(Original);
                if (motivo != null)
                {
                    MensajeError = motivo;
                    return;
                }

                await BaseDatos.EliminarAsync(Nodo, Original.ClaveFirebase);
                eliminado = true;
            });

            if (eliminado)
            {
                await Dialogo.AvisarAsync("Listo", MensajeEliminado);
                await Navegacion.VolverAsync();
            }
        }

        internal override Task CancelarAsync() => Navegacion.VolverAsync();

        /// <summary>Lee todos los registros de otro nodo, como lista.</summary>
        protected async Task<List<TOtro>> LeerNodoAsync<TOtro>(string nodo) =>
            (await BaseDatos.ObtenerTodosAsync<TOtro>(nodo)).Values.ToList();
    }
}
