using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Input;
using AurumPalace.Services;
using Xamarin.Forms;

namespace AurumPalace.ViewModels
{
    /// <summary>
    /// ViewModel de LoginRegisterPage: login y registro en la misma vista (especificacion 3.2).
    /// EsRegistro decide que formulario se ve; la vista anima el cambio con DataTriggers y TriggerActions.
    /// Las reglas de los campos estan en ValidadorAcceso y el trabajo con Firebase en AccesoService.
    /// </summary>
    public class LoginRegisterViewModel : VistaModeloBase
    {
        private IAccesoService _acceso;
        private INavegacionService _navegacion;
        private IPreferenciasService _preferencias;

        private bool _esRegistro;
        private string _correo;
        private string _contrasena;
        private string _confirmacion;
        private string _usuario;
        private string _nombres;
        private string _apellidos;
        private bool _mostrarContrasena;
        private bool _recordarCorreo;
        private string _mensajeError;
        private string _mensajeExito;
        private Dictionary<string, string> _errores = new Dictionary<string, string>();

        public LoginRegisterViewModel() : this(null, null, null)
        {
            // En la app, el correo recordado se carga al crear la pantalla.
            Correo = Servicio(ref _preferencias).CorreoRecordado;
            RecordarCorreo = !string.IsNullOrEmpty(Correo);
        }

        public LoginRegisterViewModel(IAccesoService acceso, INavegacionService navegacion, IPreferenciasService preferencias)
        {
            _acceso = acceso;
            _navegacion = navegacion;
            _preferencias = preferencias;
            Titulo = "Acceso";

            CambiarModoCommand = new Command(() => EsRegistro = !EsRegistro);
            IniciarSesionCommand = new Command(async () => await IniciarSesionAsync(), () => !EstaOcupado);
            RegistrarCommand = new Command(async () => await RegistrarAsync(), () => !EstaOcupado);
            RecuperarCommand = new Command(async () => await RecuperarAsync(), () => !EstaOcupado);
        }

        /// <summary>False = formulario de login; true = formulario de registro.</summary>
        public bool EsRegistro
        {
            get => _esRegistro;
            set
            {
                if (EstablecerPropiedad(ref _esRegistro, value))
                {
                    LimpiarMensajes();
                    Titulo = value ? "Crear cuenta" : "Acceso";
                }
            }
        }

        public string Correo { get => _correo; set => EstablecerPropiedad(ref _correo, value); }
        public string Contrasena { get => _contrasena; set => EstablecerPropiedad(ref _contrasena, value); }
        public string Confirmacion { get => _confirmacion; set => EstablecerPropiedad(ref _confirmacion, value); }
        public string Usuario { get => _usuario; set => EstablecerPropiedad(ref _usuario, value); }
        public string Nombres { get => _nombres; set => EstablecerPropiedad(ref _nombres, value); }
        public string Apellidos { get => _apellidos; set => EstablecerPropiedad(ref _apellidos, value); }
        public bool RecordarCorreo { get => _recordarCorreo; set => EstablecerPropiedad(ref _recordarCorreo, value); }

        /// <summary>Casilla "Mostrar contraseña". La vista usa OcultarContrasena en IsPassword.</summary>
        public bool MostrarContrasena
        {
            get => _mostrarContrasena;
            set
            {
                if (EstablecerPropiedad(ref _mostrarContrasena, value))
                {
                    NotificarCambio(nameof(OcultarContrasena));
                }
            }
        }

        public bool OcultarContrasena => !MostrarContrasena;

        /// <summary>Error general (por ejemplo, el que devuelve Firebase).</summary>
        public string MensajeError { get => _mensajeError; private set => EstablecerPropiedad(ref _mensajeError, value); }

        /// <summary>Aviso de exito (por ejemplo, correo de recuperacion enviado).</summary>
        public string MensajeExito { get => _mensajeExito; private set => EstablecerPropiedad(ref _mensajeExito, value); }

        // Mensaje de cada campo, que la vista muestra debajo de su Entry.
        public string ErrorUsuario => Error(ValidadorAcceso.CampoUsuario);
        public string ErrorNombres => Error(ValidadorAcceso.CampoNombres);
        public string ErrorApellidos => Error(ValidadorAcceso.CampoApellidos);
        public string ErrorCorreo => Error(ValidadorAcceso.CampoCorreo);
        public string ErrorContrasena => Error(ValidadorAcceso.CampoContrasena);
        public string ErrorConfirmacion => Error(ValidadorAcceso.CampoConfirmacion);

        public ICommand CambiarModoCommand { get; }
        public ICommand IniciarSesionCommand { get; }
        public ICommand RegistrarCommand { get; }
        public ICommand RecuperarCommand { get; }

        internal async Task IniciarSesionAsync()
        {
            LimpiarMensajes();
            if (!AsignarErrores(ValidadorAcceso.ValidarLogin(Correo, Contrasena)))
            {
                return;
            }

            if (await EjecutarAsync(() => Servicio(ref _acceso).IniciarSesionAsync(Correo, Contrasena)))
            {
                Servicio(ref _preferencias).CorreoRecordado = RecordarCorreo ? Correo.Trim() : null;
                Contrasena = null;
                Servicio(ref _navegacion).IrAlMenu();
            }
        }

        internal async Task RegistrarAsync()
        {
            LimpiarMensajes();
            var datos = new DatosRegistro
            {
                Usuario = Usuario,
                Nombres = Nombres,
                Apellidos = Apellidos,
                Correo = Correo,
                Contrasena = Contrasena,
                Confirmacion = Confirmacion,
            };
            if (!AsignarErrores(ValidadorAcceso.ValidarRegistro(datos)))
            {
                return;
            }

            if (await EjecutarAsync(() => Servicio(ref _acceso).RegistrarAsync(datos)))
            {
                Contrasena = null;
                Confirmacion = null;
                Servicio(ref _navegacion).IrAlMenu();
            }
        }

        internal async Task RecuperarAsync()
        {
            LimpiarMensajes();
            var errores = ValidadorAcceso.ValidarLogin(Correo, "x");
            if (!AsignarErrores(errores))
            {
                return;
            }

            if (await EjecutarAsync(() => Servicio(ref _acceso).EnviarRecuperacionAsync(Correo)))
            {
                MensajeExito = "Te enviamos un correo para cambiar la contraseña. Revisa también la carpeta de spam.";
            }
        }

        /// <summary>Corre la llamada a Firebase con el indicador de "ocupado" y traduce el error si falla.</summary>
        private async Task<bool> EjecutarAsync(System.Func<Task> accion)
        {
            CambiarOcupado(true);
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
            ((Command)IniciarSesionCommand).ChangeCanExecute();
            ((Command)RegistrarCommand).ChangeCanExecute();
            ((Command)RecuperarCommand).ChangeCanExecute();
        }

        /// <summary>Muestra los errores por campo. Devuelve true si no hay ninguno.</summary>
        private bool AsignarErrores(Dictionary<string, string> errores)
        {
            _errores = errores;
            NotificarErrores();
            return errores.Count == 0;
        }

        private void LimpiarMensajes()
        {
            MensajeError = null;
            MensajeExito = null;
            AsignarErrores(new Dictionary<string, string>());
        }

        private string Error(string campo) => _errores.TryGetValue(campo, out var mensaje) ? mensaje : null;

        private void NotificarErrores()
        {
            NotificarCambio(nameof(ErrorUsuario));
            NotificarCambio(nameof(ErrorNombres));
            NotificarCambio(nameof(ErrorApellidos));
            NotificarCambio(nameof(ErrorCorreo));
            NotificarCambio(nameof(ErrorContrasena));
            NotificarCambio(nameof(ErrorConfirmacion));
        }
    }
}
