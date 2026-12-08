# Decisiones — Aurum Palace 2.0

> Cada decisión: fecha, qué se decidió y por qué. Cambiar el stack requiere una entrada nueva aprobada.
> Las decisiones marcadas **REEMPLAZADA** se conservan como historial; ya no se aplican.

## D1 — Abandonar Xamarin.Forms (18 nov 2026) — REEMPLAZADA por D12
- Xamarin.Forms no tiene soporte desde el 1 de mayo de 2024.
- Visual Studio 2026 ya no abre proyectos Xamarin; solo VS 2022 17.14.

## D2 — Stack: .NET 10 (LTS) + .NET MAUI 10 (18 nov 2026; confirmada 19 nov) — REEMPLAZADA por D12
- C#, XAML, MVVM con CommunityToolkit.Mvvm y CommunityToolkit.Maui, Shell, inyección de dependencias.
- Firebase Authentication + Realtime Database por API REST con HttpClient (sin SDK). *(Esto se conserva en D12.)*
- Solo Android (`net10.0-android`). Pruebas con xUnit.

## D3 — Descartar .NET 11 / MAUI 11 (18 nov 2026) — REEMPLAZADA por D12 (ya no se usa MAUI)

## D4 — Arquitectura Core + App + Tests (18 nov 2026) — REEMPLAZADA por D15
- `src/AurumPalace.Core` + `src/AurumPalace.App` (MAUI) + `tests/AurumPalace.Core.Tests`.

## D5 — IDE Visual Studio 2026 (18 nov 2026) — REEMPLAZADA por D12
- Ahora se compila con el MSBuild de Visual Studio 2022 17.14 (Xamarin). Claude Code sigue en la terminal.

## D6 — Fijar el SDK 10.0.404 con global.json (19 nov 2026) — REEMPLAZADA por D16

## D7 — Emulador Android 14 (API 34) (19 nov 2026) — vigente
- AVD `AurumPalace_API34` (Pixel 6, Google APIs, x86_64). Ejecuta apps de Xamarin.Android sin problema.

## D8 — Plan B disponible (19 nov 2026) — CUMPLIDA: se activó (D12)

## D9 — Calendario comprimido a 7 días (19 nov 2026) — REEMPLAZADA por D14

## D10 — Git solo local por ahora (19 nov 2026) — vigente
- Sin repositorio remoto. El documento pide GitHub para la entrega: se crea en la Fase 7 con el usuario.

## D11 — referencia-v1/ fuera de git (19 nov 2026) — vigente
- La v1 trae su ApiKey y URL de Firebase escritas en el código. `referencia-v1/` va en `.gitignore`.

---

## D12 — Plataforma Xamarin.Forms (Plan B) (19 nov 2026) — decisión del usuario
- El documento del profesor (`docs/Reservacion_Hotelera.docx`) exige Xamarin.Forms y MVVM.
- Stack: Xamarin.Forms 5.0.0.2196 + Xamarin.Essentials 1.7.0, C#, XAML, solo Android.
- Compilación con el MSBuild de VS 2022 17.14 (los proyectos Xamarin.Android no compilan con `dotnet build`).
- La solución MAUI se guarda en git con la etiqueta `maui-fase0-respaldo` y se quitó del árbol de trabajo.

## D13 — Modelo de datos del documento, al pie de la letra (19 nov 2026) — decisión del usuario
- 6 nodos: `usuario`, `administrador`, `hotel`, `habitacion`, `TipoHabitacion`, `reserva`, en la base "ReservasHotel".
- Se abandona el modelo de la v1 (categorías, huéspedes, configuración, 4 roles, check-in/out, ITBIS).
- Las propiedades C# se llaman igual que los campos del documento (`idusuario`, `is_active`…), para que el
  profesor vea la correspondencia uno a uno. Las clases van en PascalCase (`Usuario`, `TipoHabitacion`).
- Agregar un campo extra exige aprobación del usuario (ver preguntas abiertas en ESPECIFICACION.md).

## D14 — Entrega el 10 de diciembre de 2026 (19 nov 2026) — decisión del usuario
- Mes pendiente de confirmar; se asume diciembre. Congelar funciones el 6 de diciembre.

## D15 — Estructura de la solución Xamarin (19 nov 2026)
- `src/AurumPalace/` (.NET Standard 2.0) con `Models/`, `ViewModels/`, `Views/`, `Services/`, `Behaviors/`, `Resources/`.
- `src/AurumPalace.Android/` (Xamarin.Android, `TargetFrameworkVersion` v13.0 = API 33, minSdk 21).
- `tests/AurumPalace.Tests/` (xUnit, net9.0) referencia directamente al proyecto compartido.
- Solución `AurumPalace.sln` (formato clásico, que VS 2022 abre).

## D16 — global.json fijado en el SDK 9.0.321 (19 nov 2026)
- Sin él, `dotnet` y el MSBuild de VS 2022 tomarían el SDK 11, que VS 17.14 no soporta.
- `{ "sdk": { "version": "9.0.321", "rollForward": "latestPatch" } }`. No borrarlo.

## D17 — MVVM con clases propias, sin CommunityToolkit.Mvvm (19 nov 2026)
- `VistaModeloBase` implementa `INotifyPropertyChanged` a mano y los comandos usan `Command` de Xamarin.Forms.
- Por qué: el documento evalúa explícitamente `INotifyPropertyChanged` e `ICommand`; escribirlos a la vista
  facilita la exposición y evita generadores de código que exigen C# moderno sobre .NET Standard 2.0.

## D18 — Ninguna lógica en el code-behind (19 nov 2026)
- Cada `.xaml.cs` solo llama a `InitializeComponent()`. El ViewModel se asigna en el XAML
  (`<ContentPage.BindingContext>`) y las animaciones van en Behaviors/TriggerActions.
- `App` es una clase C# normal (`App.cs`, sin XAML): es el punto de arranque, como `Program.cs`.
  Carga el tema y abre la primera página. Se probó declarar la página inicial en `App.xaml`
  (`<Application.MainPage>`), pero la página se creaba antes que los estilos y la app se cerraba.

## D20 — Un solo archivo de tema: `Resources/Tema.xaml` (19 nov 2026)
- Colores, textos de marca, tamaños y estilos van juntos y en ese orden.
- Por qué: en Xamarin.Forms, un diccionario de estilos fusionado aparte no encuentra con `StaticResource`
  los colores de otro diccionario hermano (la app se cerraba con "StaticResource not found for key Navy").

## D19 — Ejecución con `ejecutar.ps1` (19 nov 2026)
- Compila con MSBuild de VS 2022 (`SignAndroidPackage`), instala con `adb install -r` y abre la app con `adb shell am start`.
- En Debug se incrustan los ensamblados en el APK (`EmbedAssembliesIntoApk = true`) para poder instalarlo con adb.
- ABIs: `x86_64` (emulador) y `arm64-v8a` (teléfonos).

## D21 — Respuestas a las preguntas abiertas 1 a 6 (19 nov 2026) — decisión del usuario
- **Usuario de Auth ↔ `idusuario`:** el registro se guarda en `ReservasHotel/usuario/<uid>`; `idusuario` es un número
  consecutivo. Por qué: así las reglas de Firebase pueden leer `is_admin` del usuario conectado sin agregar campos.
- **Ids bigint:** el mayor id existente del nodo + 1 (sin nodos extra de contadores).
- **`administrador` vs `is_admin`** *(confirmar con el profesor)*: `administrador` son las personas que dirigen
  hoteles (FK de hotel); `is_admin` es el permiso para entrar a Mantenimiento, Reportes y Respaldo.
- **Reservas** — *REEMPLAZADO por D29 (20 nov 2026)*: el administrador gestiona todas desde Mantenimiento.
  "Mis reservas" para clientes es un extra opcional (está en la lista de recortes).
- **`ocupacion` y `cantidad`** *(confirmar con el profesor)*: `ocupacion` = personas por habitación (≤ capacidad);
  `cantidad` = habitaciones reservadas (la suma no supera `numhabitaciones`).
- **Primer administrador:** el primer usuario registrado en la base queda con `is_admin = true`.
- Si el profesor cambia algo de lo marcado "confirmar", se ajusta y se anota aquí.

## D22 - Secretos en src/AurumPalace/Configuracion/Secrets.cs (19 nov 2026)
- `Secrets.cs` (ApiKey y DatabaseUrl) esta en `.gitignore` (regla `**/Secrets.cs`); la plantilla
  `Secrets.example.cs` si se versiona y no se compila. En otra computadora: copiar la plantilla y llenarla.

## D23 - Servicios con DependencyService de Xamarin.Forms (19 nov 2026)
- `App.cs` crea una sola instancia de cada servicio (sesion, Auth, base de datos) y la registra con
  `DependencyService.RegisterSingleton`. Por que: los ViewModels se crean en el XAML (constructor sin
  parametros), asi que piden los servicios al DependencyService; las pruebas les pasan servicios falsos por
  un segundo constructor. No hay variables estaticas sueltas con la sesion.
- Un solo `HttpClient` con tiempo maximo de 30 s.

## D24 - JSON con Newtonsoft.Json 13.0.3 (19 nov 2026)
- Fechas como `yyyy-MM-ddTHH:mm:ss` en hora local (Republica Dominicana), sin zona. Campos nulos no se envian.
- Propiedades auxiliares (`IdFirebase`, `ClaveFirebase`, `NombreCompleto`) llevan `[JsonIgnore]`: viven en
  memoria y NUNCA se guardan, asi los nodos tienen solo los campos del documento (no son campos extra).

## D25 - Token: renovacion preventiva y reintento ante 401 (19 nov 2026)
- Si al token le queda menos de 1 minuto, se renueva antes de llamar. Si Firebase responde 401, se renueva
  y se reintenta una sola vez; si vuelve a fallar, se muestra el error traducido.

## D26 - Iconos y logo vectoriales en el proyecto Android (19 nov 2026)
- Iconos `ic_*` y opciones de logo como dibujos vectoriales XML en `Resources/drawable` (sin PNG): se ven
  nitidos en cualquier pantalla y toman el color `oro` de `colors.xml` (ningun color en C# ni en las vistas).
- Trazos de los iconos basados en Material Icons de Google (licencia Apache 2.0); se cita en el informe.
- Las vistas los usan por nombre (`Source="ic_hotel"`). Una prueba comprueba que cada nombre usado existe.
- Pantalla temporal `MuestraDisenoPage` para el PC3; App.cs la abre solo mientras se aprueba el diseno.

## D27 - Resumen de cada tarea en docs/ULTIMO_RESUMEN.md (19 nov 2026)
- Pedido por el usuario: el resumen final de cada tarea se escribe tambien en docs/ULTIMO_RESUMEN.md
  (reemplaza al anterior). Agregado como paso 7 del ciclo en CLAUDE.md.

## D26 (actualizacion, 20 nov 2026) - PC3 aprobado
- Logo: opcion A "Corona", confirmado con David Matos. Se usa en la bienvenida (`logo_aurum`) y como icono de la
  app (icono adaptable en Android 8+). Las opciones B y C quedan sin usar.
- Iconos aprobados con 3 ajustes: Habitaciones = ic_bed; Tipo de Habitacion = ic_door; ic_settings = Mantenimiento
  (no hay pantalla de ajustes); nuevo ic_group para Integrantes (distinto de ic_user).
- Se retiro la pantalla temporal de muestra; la app vuelve a abrir en la bienvenida.

## D14 (actualizacion, 20 nov 2026) - Entrega confirmada
- La entrega es el 10 de diciembre de 2026 (confirmado por el usuario).

## D28 - usuario.clave guarda un marcador fijo (20 nov 2026) - decision del usuario
- `clave` guarda siempre el texto fijo "gestionada por Firebase Auth". Nunca la contrasena ni un hash.
- Por que: cualquier usuario con sesion puede leer el nodo `usuario`; un hash ahi podria atacarse fuera de linea.
  La contrasena real la guarda y verifica Firebase Authentication.
- El documento del profesor no lo especifica: es decision nuestra por seguridad y se justifica en el informe.

## D29 - Reservas: las crean clientes y administradores (20 nov 2026) - confirmado por el profesor
- REEMPLAZA el punto 4 de D21.
- El cliente crea y consulta solo sus propias reservas (`cliente_id` = su `idusuario`) en la pantalla "Mis reservas".
- El administrador gestiona todas desde Mantenimiento.
- POR DECIDIR: si el cliente puede modificar o cancelar sus reservas.
- Impacto: (a) las reglas del nodo `reserva` deberan dejar que un cliente escriba solo reservas con su propio
  `cliente_id` (checkpoint: se propone en su fase y NO se publica sin aprobacion); (b) "Mis reservas" pasa de
  extra opcional a obligatoria y sale de la lista de recortes.

## D29 (actualizacion, 20 nov 2026) - Alcance del cliente en reservas - decision del usuario
- El cliente SOLO crea y consulta sus propias reservas. Modificar y cancelar es solo del administrador.
- Reglas (Fase 6, se muestran y se publican solo con aprobacion): un cliente puede crear una reserva nueva con su
  propio `cliente_id`, pero no cambiar ni borrar una que ya existe.
- "Mis reservas" es lista + alta; sin editar ni eliminar. Se descarta el medio dia extra que costaba editar/cancelar.

## D30 - Acceso: registro en dos pasos con "deshacer" (20 nov 2026)
- AccesoService une Firebase Auth y el nodo usuario. Registro: 1) crea la cuenta en Auth; 2) lee el nodo usuario
  (para revisar que el nombre de usuario no se repita y calcular idusuario = mayor + 1); 3) guarda usuario/<uid>.
- Si el paso 2 o 3 falla, se borra la cuenta recien creada en Auth (`accounts:delete`), para no dejar cuentas
  sin datos. Por eso IAuthService tiene EliminarCuentaAsync (solo para deshacer).
- El primer usuario de la base queda con is_admin = true (D21). Las reglas publicadas solo lo permiten si el nodo
  usuario todavia no existe.
- Login: si la cuenta no tiene registro en usuario, o tiene is_active = false, no entra y la sesion se cierra.

## D31 - Navegacion, dialogos y preferencias como servicios (20 nov 2026)
- INavegacionService, IDialogoService e IPreferenciasService viven en Services/. Las implementaciones que crean
  paginas o muestran dialogos (NavegacionService, DialogoService) viven en Views/: son las unicas que conocen paginas.
- Los ViewModels piden los servicios al usarlos (VistaModeloBase.Servicio), porque las vistas los crean en XAML con
  el constructor sin parametros; las pruebas pasan servicios falsos por el otro constructor.
- Las secciones de fases futuras abren PendientePage ("Esta sección llega en la Fase N").

## D32 - Sesion guardada al reabrir la app: se pospone (20 nov 2026)
- La especificacion 3.1 dice "si ya hay sesion guardada valida, entra directo al menu". Exige guardar el refresh
  token en SecureStorage. Se pospone a la Fase 6 (pulido) y entra en la lista de recortes. Por ahora, cada vez
  que se abre la app se inicia sesion.

## D33 - Cuentas reales, profesor y verificacion del correo (20 nov 2026) - datos del usuario
- Profesor: Daniel Germán C. Elvin. Va en Integrantes y en la portada del informe. Falta el nombre oficial de la asignatura.
- Existen 2 cuentas reales: el administrador (Oliver, idusuario 1) y un cliente de prueba para el profesor
  (idusuario 2, alias "+dgerman" del correo de Oliver). Las credenciales van en el informe tecnico (Fase 7),
  NUNCA en el repositorio.
- Las cuentas se recrearon el 20 nov porque los correos se escribieron mal: Firebase no verifica el correo al registrar.
- Fase 6: evaluar si exigir la verificacion del correo (correo de confirmacion de Firebase). Se decide con el usuario.

## D34 - Mantenimientos: CRUD generico y lectura de nodos como arreglo (20 nov 2026)
- Dos clases base (ListaMantenimientoViewModel y FormularioMantenimientoViewModel), cada una en version no generica
  (para que una sola pagina XAML se enlace a cualquier mantenimiento) y generica <T> (el trabajo con Firebase).
  Cada mantenimiento solo dice como armar, validar y mostrar su registro. Una sola ListaMantenimientoPage para todos;
  un formulario por entidad (sus campos son distintos) con la barra comun BotonesFormulario.
- Las reglas viven fuera de los ViewModels: ValidadorMantenimientos y ReglasEliminacion (probadas con xUnit).
- GRABAR lee el nodo antes de guardar: calcula el id nuevo (mayor + 1, D21) y revisa que el nombre no se repita.
- Las listas se recargan cada vez que aparecen (AlAparecerBehavior), asi se ven los cambios al volver del formulario.
- Exito: aviso con un boton y vuelta a la lista. Error: mensaje junto al campo o bajo el formulario.
- Firebase devuelve un ARREGLO JSON ([null, {...}, {...}]) cuando las claves de un nodo son numeros seguidos
  (1, 2, 3...). JsonFirebase.LeerNodo acepta arreglo u objeto y salta los null.
- Usuarios: sin "+ Agregar" (una cuenta necesita contrasena; se crea en "Regístrate"). Correo de solo lectura.
  Eliminar borra solo el registro del nodo usuario: la cuenta de Firebase Auth queda, pero ya no puede entrar
  (sin perfil, D30). Por eso la app sugiere desactivar en vez de eliminar.
- Hotel: el Picker muestra los administradores activos; al editar, tambien el que ya tenia aunque este inactivo,
  y se puede guardar sin cambiarlo.

## D35 - Reservas y tipos de habitacion (20 nov 2026)
- Los precios se muestran en pesos dominicanos: "RD$ 4,500.00". En la base se guarda solo el numero (decimal).
  El precio se escribe con punto o coma decimal.
- Una sola lista (ReservasViewModel) sirve para Mantenimiento > Reservas (todas, administrador) y para "Mis reservas"
  (solo las del cliente, sin abrirlas para editar). Un solo formulario para los dos; en modo cliente el cliente_id es
  siempre el de la sesion y no hay ACTUALIZAR ni ELIMINAR (D29).
- Al grabar se vuelven a leer las reservas y el tipo: la disponibilidad se revisa con datos frescos y el precio se
  recalcula con el precio vigente. Una reserva vieja se puede editar sin tocar su entrada (la regla "no en el pasado"
  aplica al crear o al cambiar la entrada).
- Personas y habitaciones se eligen con Picker (1 a capacidad, 1 a numhabitaciones) y no con Stepper: un Stepper de
  Xamarin.Forms falla si el maximo es igual al minimo (por ejemplo, un tipo con 1 sola habitacion).
- El administrador puede eliminar reservas (no hay registros que dependan de ellas).
- Regla de Firebase para clientes: propuesta en docs/reglas-firebase-propuesta-d29.json. Agrega bajo `reserva` un
  `$idreserva` que deja a un usuario activo CREAR (no cambiar ni borrar) una reserva cuyo cliente_id sea su idusuario.
- **CAMBIO 9 - regla de reservas para clientes PUBLICADA** por el usuario el 20 nov 2026 a las 4:51 p.m. (Claude no
  publico nada). Antes la probo con 4 simulaciones en el Rules Playground de Firebase:
  1. Cliente crea una reserva a su nombre: PERMITIDO.
  2. Cliente crea una reserva a nombre de otro: DENEGADO.
  3. Cliente modifica una reserva existente: DENEGADO.
  4. Administrador escribe en `reserva`: PERMITIDO.
  Prueba real: el profesor creo la reserva #2 desde "Mis reservas" y el administrador la ve en Mantenimiento > Reservas.
  docs/reglas-firebase.json queda igual a docs/reglas-firebase-propuesta-d29.json (lo publicado); la propuesta se
  conserva como historial.
- Limites conocidos (van al informe tecnico):
  - Los ids se reutilizan tras borrar: el nuevo id es el mayor existente + 1, asi que si se borra el ultimo registro
    su numero vuelve a usarse.
  - Las reglas no validan precio ni cantidad: un cliente que escriba directo a Firebase (sin la app) podria guardar
    un precio o una cantidad falsos. La app si los valida y recalcula el precio al grabar.

## D36 - Reportes, respaldo, Inicio e Integrantes (20 nov 2026)
- Reporte de reservas: se leen los nodos una vez y se filtra en memoria (hotel, cliente y, si se activa el
  interruptor, un rango de fechas). El rango usa la misma regla que la disponibilidad: cuenta la reserva si
  duerme al menos una noche dentro de [desde, hasta]; la que sale el dia "desde" no cuenta. Totales: reservas,
  noches y monto en RD$.
- CSV: separado por comas, numeros con punto y fechas aaaa-mm-dd (no dependen del idioma del telefono), con marca
  UTF-8 para que Excel lea los acentos. Un texto que empieza con = + - @ se guarda con un apostrofo delante para que
  Excel no lo ejecute como formula. El CSV no lleva correos.
- Respaldo: solo LEE ReservasHotel y guarda ReservasHotel_aaaammdd_hhmm.json en la carpeta PRIVADA de la app
  (Android: /data/user/0/com.aurumpalace.reservas/files/Respaldos/; los CSV en .../files/Reportes/). Otras apps
  no la ven y se borra al desinstalar. Para sacarlo del telefono se usa "Compartir". El respaldo SI lleva los
  correos de los usuarios: .gitignore bloquea ReservasHotel_*.json y Reporte_*.csv para que nunca entren al repo.
- Restaurar desde un respaldo: NO implementado. Escribiria en la base real (punto de control). La especificacion
  permite recortarlo. Propuesta para que el usuario decida, en docs/ESTADO.md.
- Inicio: "Hoteles activos" = hoteles con al menos un tipo de habitacion (el nodo hotel no tiene campo "activo").
  "Reservas vigentes" = las que aun no terminan (salida despues de hoy: en curso o proximas). "Llegadas de hoy" =
  entrada hoy. El cliente ve solo sus reservas en los dos ultimos.
- Integrantes: universidad y asignatura muestran "Pendiente de confirmar" hasta tener los nombres oficiales.
  Seccion 707 (del traspaso).
- Error corregido (venia de la Fase 1): sin internet, Android lanza sus propias excepciones (por ejemplo
  Java.Net.UnknownHostException) y no HttpRequestException; la app se cerraba (paso el 20 nov a las 6:26 p.m. en el
  emulador). Ahora cualquier falla de red muestra "No hay conexión a internet...". Prueba automatica incluida.

## D37 - Listas sin EmptyView y reemplazadas de una vez (20 nov 2026)
- Fallo del PC4 de la Fase 5: en Reportes la app se cerraba al desactivar "Filtrar por fechas" (y, en el segundo
  cierre del logcat, al cambiar de hotel). Causa exacta (logcat, 23:17 y 23:19 hora del emulador):
  `IllegalStateException: Observer RecyclerViewDataObserver was not registered`, en
  `ItemsViewRenderer.UpdateEmptyViewVisibility -> RecyclerView.swapAdapter`, llamado desde
  `ReporteViewModel.Aplicar -> ObservableCollection.Add`. La lista pasaba de vacia (EmptyView visible) a llena
  con Clear + Add fila por fila; con el primer Add, Xamarin.Forms 5 cambia el adaptador del EmptyView por el de
  las filas mientras Android aun reciclaba las vistas del anterior (cabecera incluida). Es un fallo conocido del
  renderer de CollectionView en Android con EmptyView + Header.
- Hipotesis evaluadas: (1) EmptyView + Add fila por fila al pasar de vacio a lleno: CONFIRMADA por la traza;
  (2) la cabecera (con el interruptor) dentro de la CollectionView se recicla en medio del toque: agrava (1), se
  elimina al quitar el EmptyView; (3) cambios desde otro hilo: descartada (todo ocurre en el hilo principal).
- Correccion: ninguna CollectionView usa EmptyView; el mensaje de lista vacia es una etiqueta propia (MensajeVacio)
  que se oculta cuando hay filas. Las filas ya no son ObservableCollection: el ViewModel entrega una lista nueva
  entera en cada filtro (un solo aviso). Aplicado en Reportes y en ListaMantenimientoPage (los 6 mantenimientos y
  "Mis reservas", que tenian el mismo patron con el buscador).
- Mensajes: Reportes dice "No hay reservas en esas fechas." / "No hay reservas con esos filtros." / "Todavía no hay
  reservas."; los mantenimientos dicen su TextoVacio o "Nada coincide con «...»." si es por el buscador.
- Pruebas: ListasSinCierreTests reproduce las dos secuencias (fechas y hotel) y la del buscador, y una prueba revisa
  que ninguna pagina use EmptyView ni ningun ViewModel use ObservableCollection.

## D38 - Formato de entrega y cierre del proyecto (8 dic 2026) - decision del usuario
- **Fechas (REEMPLAZAN D14):** el portal cierra el martes 8 de diciembre de 2026 a las 11:59 p.m. y permite UN SOLO
  envio. Evaluacion presencial el miercoles 9 de diciembre.
- **Lo que pide el portal:** (1) codigo fuente + JSON del proyecto comprimidos en WinRAR (.rar); (2) hoja de
  presentacion en PDF. El informe tecnico con portada lo preparo el usuario aparte (PDF).
- **Contenido del .rar:**
  - `AurumPalace2/`: el codigo de HEAD sacado con `git archive` (asi no lleva bin, obj, .vs ni referencia-v1).
  - `Secrets.cs` copiado SOLO dentro del .rar, en su ruta (`src/AurumPalace/Configuracion/`), para que el profesor
    pueda compilar sin configurar nada. Nunca entra a git.
  - El JSON exportado de Firebase (lo pone el usuario) y el PDF del informe.
  - Antes de comprimir se compila la copia por si sola (MSBuild de VS 2022, Debug) y luego se borran sus bin y obj.
- **Carpeta de trabajo `Entrega/`:** dentro del proyecto pero en `.gitignore` (lleva Secrets.cs y el JSON con los
  correos de los usuarios).
- **Repositorio GitHub:** pasa a publico (lo hace el usuario). No lleva Secrets.cs: se comprobo el 8 dic que nunca entro
  al historial (ninguna rama ni etiqueta). Tampoco lleva referencia-v1/ ni respaldos.
- **Por que Secrets.cs va en el .rar:** sin el, la app no compila (falta la clase con ApiKey y DatabaseUrl). Riesgo
  aceptado: quien tenga el .rar puede crear cuentas en el proyecto Firebase y, con sesion, leer la base (reglas D35).
  La ApiKey web de Firebase no es una contrasena; la proteccion son las reglas.
- **Funciones congeladas el 8 dic.** Fase 6 (pulido) cancelada: no se tocan las reglas de Firebase; las notas de
  pulido, `.validate`, restaurar respaldo (D36) y sesion guardada (D32) quedan como mejoras futuras en el informe.
- Ultimo cambio de codigo: datos oficiales en Integrantes (universidad "Universidad Organización & Método (O&M)",
  asignatura "Programación de Dispositivos Móviles [506146]", seccion "0707"). Reemplaza la nota de Integrantes de D36.
