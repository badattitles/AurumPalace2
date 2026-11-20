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
    /// Parte comun de TODAS las listas de mantenimiento (especificacion 3.4): buscador, conteo de registros,
    /// boton "+ Agregar" y abrir un registro al tocarlo. No es generica para que una sola pagina XAML
    /// (ListaMantenimientoPage) pueda enlazarse a cualquier lista.
    /// </summary>
    public abstract class ListaMantenimientoViewModel : VistaModeloBase
    {
        private List<FilaMantenimiento> _todas = new List<FilaMantenimiento>();
        private IReadOnlyList<FilaMantenimiento> _filas = new List<FilaMantenimiento>();
        private string _mensajeVacio;
        private string _busqueda;
        private string _conteo;
        private string _mensajeError;
        private FilaMantenimiento _filaSeleccionada;

        protected ListaMantenimientoViewModel()
        {
            CargarCommand = new Command(async () => await CargarAsync(), () => !EstaOcupado);
            AgregarCommand = new Command(async () => await AgregarAsync(), () => !EstaOcupado);
        }

        /// <summary>Icono del encabezado (el mismo del menu de Mantenimiento).</summary>
        public abstract string Icono { get; }

        /// <summary>False en Usuarios: las cuentas nuevas se crean desde la pantalla de registro.</summary>
        public virtual bool PuedeAgregar => true;

        /// <summary>False en "Mis reservas": el cliente solo consulta sus reservas, no las cambia (D29).</summary>
        public virtual bool PuedeEditar => true;

        /// <summary>Texto de ayuda bajo el encabezado (null = sin ayuda).</summary>
        public virtual string Ayuda => null;

        /// <summary>Lo que se muestra cuando la lista esta vacia.</summary>
        public abstract string TextoVacio { get; }

        /// <summary>
        /// Filas que se ven, ya filtradas por el buscador. Se REEMPLAZA la lista entera (no Clear + Add fila por
        /// fila): en Android la CollectionView se cerraba al pasar de vacia a llena con cambios sueltos (D37).
        /// </summary>
        public IReadOnlyList<FilaMantenimiento> Filas
        {
            get => _filas;
            private set => EstablecerPropiedad(ref _filas, value);
        }

        /// <summary>
        /// Por que la lista esta vacia: TextoVacio si no hay registros, o "nada coincide" si es por el buscador.
        /// null cuando hay filas (la etiqueta se oculta). Reemplaza al EmptyView de la CollectionView (D37).
        /// </summary>
        public string MensajeVacio
        {
            get => _mensajeVacio;
            private set => EstablecerPropiedad(ref _mensajeVacio, value);
        }

        /// <summary>Texto del buscador: filtra por titulo y detalle, sin importar acentos ni mayusculas.</summary>
        public string Busqueda
        {
            get => _busqueda;
            set
            {
                if (EstablecerPropiedad(ref _busqueda, value))
                {
                    Filtrar();
                }
            }
        }

        /// <summary>"3 registros" o, si hay busqueda, "1 de 3 registros".</summary>
        public string Conteo
        {
            get => _conteo;
            private set => EstablecerPropiedad(ref _conteo, value);
        }

        public string MensajeError
        {
            get => _mensajeError;
            set => EstablecerPropiedad(ref _mensajeError, value);
        }

        /// <summary>La vista enlaza aqui la fila tocada: se abre su formulario y la seleccion se limpia.</summary>
        public FilaMantenimiento FilaSeleccionada
        {
            get => _filaSeleccionada;
            set
            {
                if (EstablecerPropiedad(ref _filaSeleccionada, value) && value != null)
                {
                    _ = EditarAsync(value);
                }
            }
        }

        /// <summary>La pagina lo ejecuta cada vez que aparece, asi la lista se refresca al volver del formulario.</summary>
        public ICommand CargarCommand { get; }

        public ICommand AgregarCommand { get; }

        protected abstract INavegacionService Navegacion { get; }

        /// <summary>Lee de Firebase los registros y los convierte en filas.</summary>
        protected abstract Task<List<FilaMantenimiento>> LeerFilasAsync();

        /// <summary>Crea el ViewModel del formulario: entidad null = registro nuevo.</summary>
        protected abstract object CrearFormularioDe(object entidad);

        internal async Task CargarAsync()
        {
            CambiarOcupado(true);
            MensajeError = null;
            try
            {
                _todas = await LeerFilasAsync();
                Filtrar();
            }
            catch (ErrorFirebaseException ex)
            {
                MensajeError = ex.MensajeUsuario;
            }
            finally
            {
                CambiarOcupado(false);
            }
        }

        internal Task AgregarAsync() =>
            PuedeAgregar ? Navegacion.AbrirFormularioAsync(CrearFormularioDe(null)) : Task.CompletedTask;

        internal async Task EditarAsync(FilaMantenimiento fila)
        {
            if (PuedeEditar)
            {
                await Navegacion.AbrirFormularioAsync(CrearFormularioDe(fila.Entidad));
            }

            FilaSeleccionada = null;
        }

        private void Filtrar()
        {
            var texto = Formato.ParaBuscar(Busqueda);
            var visibles = texto.Length == 0
                ? _todas
                : _todas.Where(f => Formato.ParaBuscar(f.Titulo + " " + f.Detalle).Contains(texto)).ToList();

            Filas = visibles.ToList();
            MensajeVacio = Filas.Count > 0 ? null
                : _todas.Count == 0 ? TextoVacio
                : $"Nada coincide con «{Busqueda.Trim()}».";

            var total = Formato.Cantidad(_todas.Count, "registro", "registros");
            Conteo = texto.Length == 0 ? total : $"{visibles.Count} de {total}";
        }

        private void CambiarOcupado(bool valor)
        {
            EstaOcupado = valor;
            ((Command)CargarCommand).ChangeCanExecute();
            ((Command)AgregarCommand).ChangeCanExecute();
        }
    }

    /// <summary>
    /// Lista de un nodo concreto de Firebase (T = Hotel, Habitacion...). Lee el nodo, deja que cada
    /// mantenimiento cargue datos relacionados (por ejemplo, los administradores de los hoteles),
    /// ordena y arma las filas.
    /// </summary>
    public abstract class ListaMantenimientoViewModel<T> : ListaMantenimientoViewModel where T : class, IEntidadFirebase
    {
        private IBaseDatosService _baseDatos;
        private INavegacionService _navegacion;
        private IDialogoService _dialogo;

        protected ListaMantenimientoViewModel(IBaseDatosService baseDatos, INavegacionService navegacion, IDialogoService dialogo)
        {
            _baseDatos = baseDatos;
            _navegacion = navegacion;
            _dialogo = dialogo;
        }

        protected IBaseDatosService BaseDatos => Servicio(ref _baseDatos);
        protected override INavegacionService Navegacion => Servicio(ref _navegacion);
        protected IDialogoService Dialogo => Servicio(ref _dialogo);

        /// <summary>Nombre del nodo en Firebase (Nodos.Hotel, Nodos.Habitacion...).</summary>
        protected abstract string Nodo { get; }

        /// <summary>Permite completar el registro con su clave (Usuarios guarda el uid asi).</summary>
        protected virtual T AlLeer(string clave, T entidad) => entidad;

        /// <summary>Lee otros nodos que la lista necesita para mostrarse (por defecto, ninguno).</summary>
        protected virtual Task CargarRelacionadosAsync() => Task.CompletedTask;

        protected abstract IEnumerable<T> Ordenar(IEnumerable<T> registros);

        protected abstract FilaMantenimiento CrearFila(T registro);

        /// <summary>Crea el formulario de este mantenimiento: null = registro nuevo.</summary>
        protected abstract object CrearFormulario(T entidad);

        protected override object CrearFormularioDe(object entidad) => CrearFormulario(entidad as T);

        protected override async Task<List<FilaMantenimiento>> LeerFilasAsync()
        {
            var registros = (await BaseDatos.ObtenerTodosAsync<T>(Nodo)).Select(r => AlLeer(r.Key, r.Value)).ToList();
            await CargarRelacionadosAsync();
            return Ordenar(registros).Select(CrearFila).ToList();
        }

        /// <summary>Lee todos los registros de otro nodo, como lista.</summary>
        protected async Task<List<TOtro>> LeerNodoAsync<TOtro>(string nodo) =>
            (await BaseDatos.ObtenerTodosAsync<TOtro>(nodo)).Values.ToList();
    }
}
