# Especificación — Aurum Palace 2.0 (Sistema de Reservación Hotelera)

> Versión 2 — 19 de noviembre de 2026. Reemplaza la especificación MAUI de la Fase 0 anterior.
> Fuentes que mandan: `docs/Reservacion_Hotelera.docx` (documento del profesor) y la sección 14 de
> `docs/TRASPASO_AurumPalace2.md`. La v1 (`referencia-v1/`) solo inspira lo visual y algunos patrones.
> Lo marcado **[PENDIENTE]** espera respuesta del usuario o del profesor (ver "Preguntas abiertas").

## 1. Objetivo
App Android, hecha en **Xamarin.Forms** con **MVVM estricto**, para gestionar reservaciones en
**varios hoteles**. Usa **Firebase Authentication** (correo y contraseña) para el acceso y
**Firebase Realtime Database** (base "ReservasHotel") para guardar los datos.

## 2. Arquitectura (exigida por el documento)
- Proyecto compartido .NET Standard 2.0 `AurumPalace` con las carpetas:
  - `Models/`: las 6 entidades del documento, con los mismos nombres de campo.
  - `ViewModels/`: lógica de presentación, validaciones, calculadora de precios y comandos (`ICommand`).
    Cada ViewModel implementa `INotifyPropertyChanged` (a través de una clase base propia).
  - `Views/`: páginas XAML. Cada `.xaml.cs` contiene **solo** `InitializeComponent()`.
  - `Services/`: conexión REST a Firebase Auth y Realtime Database, sesión y navegación.
  - `Behaviors/`: animaciones (Behaviors y TriggerActions), para no poner código en las vistas.
  - `Resources/`: colores, estilos y textos de marca.
- Proyecto `AurumPalace.Android` (Xamarin.Android, compila contra Android 13 / API 33).
- Proyecto `AurumPalace.Tests` (xUnit): prueba modelos, validaciones, calculadora y reglas.
- Firebase por API REST con `HttpClient` (sin SDK), como en la v1:
  - Login `accounts:signInWithPassword`, registro `accounts:signUp`, recuperación `accounts:sendOobCode`,
    renovación del token en `securetoken.googleapis.com/v1/token`; ante un 401 se renueva y se reintenta una vez.
  - Datos: GET/PUT/PATCH/DELETE `<DatabaseUrl>/ReservasHotel/<nodo>/<clave>.json?auth=<token>`.
  - Tiempo de espera de 30 s. Errores traducidos a mensajes claros en español.
- La sesión (usuario actual, token) vive en un servicio único inyectado (`ISesionService`), no en estáticos sueltos.

## 3. Pantallas

### 3.1 StartPage (bienvenida)
- Fondo Navy, logo del hotel, nombre "AURUM PALACE", lema y estrellas en Oro.
- Animación de entrada: el logo crece (escala 0.6 → 1) y aparece (opacidad 0 → 1); el texto sube
  (desplazamiento) con un pequeño retraso. Hecho con un Behavior.
- Al terminar la animación se habilita el botón "COMENZAR", que lleva a LoginRegisterPage
  (comando del ViewModel). Si ya hay sesión guardada válida, entra directo al menú.

### 3.2 LoginRegisterPage (login y registro en la misma vista)
- Una sola página con dos formularios superpuestos. Un interruptor "¿No tienes cuenta? Regístrate" /
  "¿Ya tienes cuenta? Inicia sesión" cambia la propiedad `EsRegistro` del ViewModel.
- Transición animada sin recargar la página: el formulario que sale hace fade + giro en Y y el que
  entra aparece con fade (DataTrigger + TriggerActions).
- Login: correo, contraseña (con ojo para mostrarla), "recordar correo" (Preferences),
  "¿Olvidaste tu contraseña?" (envía correo de recuperación).
- Registro: usuario, nombres, apellidos, correo, contraseña y confirmación.
  - Validaciones: usuario de 3 a 20 caracteres sin espacios; nombres y apellidos de al menos 2 letras;
    correo válido; contraseña de al menos 8 caracteres; las dos contraseñas iguales; usuario y correo únicos.
  - Crea la cuenta en Firebase Auth y luego el registro en el nodo `usuario`
    (`is_active = true`, `is_admin = false`, `fechacreacion = ahora`, `clave` = marcador, ver 4.1).
- Un usuario con `is_active = false` no puede entrar (mensaje claro).

### 3.3 Menú principal estático (FlyoutPage)
- Panel lateral fijo con encabezado (logo, nombre y rol del usuario) y estas opciones con iconos:
  - Inicio (ic_home): saludo según la hora y 3 indicadores: hoteles activos, reservas vigentes, llegadas de hoy.
  - Mantenimiento (ic_settings) — **solo `is_admin = true`**: abre el menú de los 6 mantenimientos.
  - Mis reservas (ic_calendar) — para usuarios no administradores **[PENDIENTE pregunta 4]**.
  - Reportes (ic_report) y Respaldo (ic_backup) — solo administradores.
  - Integrantes (ic_user): universidad, asignatura, sección, profesor, integrantes y tecnologías.
  - Cerrar sesión (ic_logout), con confirmación.
- La opción seleccionada se muestra en el panel de detalle dentro de una NavigationPage.

### 3.4 Mantenimientos (CRUD completo)
Todos siguen el mismo patrón (inspirado en la v1, con un ViewModel base genérico):
- Lista con encabezado, buscador (filtro por texto), botón "+ Agregar" y conteo de registros.
- Formulario con botones GRABAR (nuevo), ACTUALIZAR (existente), ELIMINAR (con confirmación) y CANCELAR.
- Mensajes de validación junto al campo y mensajes de éxito/error claros.

| # | Mantenimiento | Icono | Campos en el formulario | Notas |
|---|---|---|---|---|
| 1 | Usuarios | ic_user | usuario, nombres, apellidos, correo, is_active, is_admin | No se crea la contraseña aquí (se registra en LoginRegisterPage). Correo de solo lectura al editar. Un usuario no puede eliminarse, desactivarse ni quitarse `is_admin` a sí mismo. |
| 2 | Administradores | ic_admin | nombre, is_active | Personas que administran hoteles (ver pregunta 3). |
| 3 | Hoteles | ic_hotel | nombre, descripcion, categoria (1–5 estrellas), domicilio, localidad, provincia, codpostal, telefono, administrador | El administrador se elige en un Picker con los administradores activos. |
| 4 | Habitaciones | ic_bed | nombre, capacidad (1–10) | Es el **tipo genérico** de habitación (Sencilla, Doble, Suite…), compartido por los hoteles. |
| 5 | Tipo de Habitación | ic_door | hotel, habitacion, descripcion, precio, numhabitaciones (1–255) | Asocia un hotel con una habitación. Hotel y habitación no se cambian al editar (son la clave). |
| 6 | Reservas | ic_calendar | hotel, tipo de habitación, fechainicio, fechafin, ocupacion, cantidad, nombretomador, cliente | El precio lo calcula la app (sección 5). Muestra la disponibilidad antes de grabar. |

### 3.5 Reportes y respaldo
- **Reporte de reservas**: filtros por hotel, rango de fechas (se cruza con la estadía) y cliente
  (texto sobre nombretomador o el usuario). Lista con hotel, habitación, fechas, noches, cantidad y precio.
  Totales: número de reservas, noches y monto. Orden por fechainicio descendente (historial).
- **Exportar**: el resultado filtrado a CSV y compartirlo (Xamarin.Essentials Share).
- **Respaldo (backup)**: descarga los 6 nodos y guarda un archivo JSON con fecha y hora
  (`ReservasHotel_aaaammdd_hhmm.json`), y permite compartirlo. Restaurar desde el archivo es opcional (se puede recortar).

## 4. Datos en Firebase Realtime Database
Raíz: `ReservasHotel/`. Nombres de nodo y de campo **exactos del documento**.

| Nodo | Campos (tipo del documento → tipo en C#) | Clave del registro en Firebase |
|---|---|---|
| `usuario` | idusuario (bigint→long), usuario (string), nombres (string), apellidos (string), correo (string), clave (string), is_active (bool, true), is_admin (bool, false), fechacreacion (datetime→DateTime) | **[PENDIENTE pregunta 1]** propuesta: el uid de Firebase Auth |
| `administrador` | administrador_id (bigint→long), nombre (string), is_active (bool, true) | administrador_id |
| `hotel` | idhotel (bigint→long), nombre, descripcion (string), categoria (tinyint→byte), domicilio, localidad, provincia, codpostal, telefono (string), administrador_id (FK → administrador) | idhotel |
| `habitacion` | idhabitacion (bigint→long), nombre (string), capacidad (tinyint→byte) | idhabitacion |
| `TipoHabitacion` | hotel_id (FK → hotel), habitacion_id (FK → habitacion), descripcion (string), precio (decimal), numhabitaciones (tinyint→byte) | compuesta: `"<hotel_id>_<habitacion_id>"` |
| `reserva` | idreserva (bigint→long), fechainicio, fechafin (datetime→DateTime), precio (decimal), ocupacion (tinyint→byte), nombretomador (string), cantidad (int), cliente_id (FK → usuario.idusuario), hotel_id + habitacion_id (FK → TipoHabitacion) | idreserva |

Convenciones:
- Fechas en JSON como texto ISO 8601 (`2026-12-01T00:00:00`). Precios como número.
- Los ids `bigint` se generan en la app **[PENDIENTE pregunta 2]** (propuesta: el mayor id del nodo + 1).
- Las propiedades C# se llaman igual que los campos del documento, para que la correspondencia sea evidente.

### 4.1 Campo `usuario.clave`
No se guarda la contraseña real: la gestiona Firebase Auth. En `clave` se guarda el marcador fijo
`"gestionada por Firebase Auth"`. Se explica al profesor y en el informe técnico.

### 4.2 Reglas de seguridad de la base (se publican en la Fase 6, con permiso del usuario)
- Leer: cualquier usuario autenticado.
- Escribir en `administrador`, `hotel`, `habitacion`, `TipoHabitacion` y en `usuario` de otros:
  solo si el usuario actual tiene `is_admin = true`.
- `reserva`: el administrador escribe cualquiera; un cliente solo las suyas (si se aprueba la pregunta 4).
- Esto es posible si el registro de `usuario` se guarda bajo la clave del uid (pregunta 1).

## 5. Reglas de negocio (sección 14.3)
Viven en clases probadas con xUnit, no en las vistas.
1. **Fechas**: `fechafin` debe ser posterior a `fechainicio`; noches = días entre ambas (mínimo 1).
   No se crean reservas con `fechainicio` en el pasado.
2. **Disponibilidad**: dos reservas del mismo hotel y habitación se cruzan si
   `inicioA < finB` y `inicioB < finA` (el día de salida queda libre para otra entrada).
   La suma de `cantidad` de las reservas que se cruzan, más la nueva, no puede superar
   `numhabitaciones` del TipoHabitacion.
3. **Ocupación**: `ocupacion` (personas por habitación) va de 1 a `capacidad` de la habitación.
   `cantidad` (habitaciones reservadas) es al menos 1. **[PENDIENTE pregunta 5]** sobre el significado.
4. **Calculadora de precio**: `precio = noches × TipoHabitacion.precio × cantidad`, redondeado a 2 decimales.
5. **No eliminar**:
   - un hotel con tipos de habitación o reservas;
   - una habitación con tipos de habitación o reservas;
   - un TipoHabitacion con reservas;
   - un administrador asignado a algún hotel (se sugiere desactivarlo);
   - un usuario a sí mismo (ni desactivarse ni quitarse `is_admin`).
   - un usuario con reservas.
6. **Acceso**: `is_active = false` no inicia sesión. Solo `is_admin = true` entra a Mantenimiento, Reportes y Respaldo.
7. **Unicidad**: `usuario` y `correo` únicos; `nombre` de hotel único; `nombre` de habitación único;
   un solo TipoHabitacion por par hotel + habitación.
8. Hotel: `categoria` de 1 a 5; teléfono con 7 a 15 dígitos. Precio del TipoHabitacion mayor que 0.

Descartado de la v1: check-in/check-out, ITBIS, cargo por servicio, configuración del hotel, categorías, huéspedes y los 4 roles.

## 6. Identidad visual (inspirada en la v1)
- Paleta: Navy `#0B1426`, NavyMedio `#14213D`, NavyClaro `#22355E`, Oro `#C9A227`, OroClaro `#E9CF7A`,
  OroOscuro `#9C7A12`, Marfil `#FAF7F0` (fondo), Champaña `#EADFC3`, texto oscuro `#1C1C28`, gris `#6B7280`,
  éxito `#2E7D5B`, peligro `#B3261E`, advertencia `#C77D1A`.
- Fuentes: Cinzel (títulos) y Playfair Display Italic (lemas), licencia SIL OFL.
- Iconos vectoriales de Android: ic_hotel, ic_bed, ic_door, ic_calendar, ic_user, ic_admin, ic_report,
  ic_backup, ic_home, ic_settings, ic_logout.
- Todos los colores, tamaños y textos de marca viven en `Resources/` (ningún color en C# ni en una vista).

## 7. Entregables (documento, sección 5)
- Código fuente en GitHub con credenciales de prueba (un administrador y un cliente).
- CRUDs funcionales de las 6 entidades; módulo de reportes y backup.
- Informe técnico: portada, capturas de StartPage, Login/Registro animado, Mantenimientos y Reportes,
  enlace al repositorio y credenciales de prueba.

## 8. Evaluación (20 %) y cómo la cubrimos
| Criterio | Peso | Cómo lo cubrimos |
|---|---|---|
| Arquitectura MVVM | 4 % | Carpetas exigidas, `.xaml.cs` solo con InitializeComponent, ICommand, INotifyPropertyChanged, animaciones en Behaviors |
| Firebase | 4 % | Login/registro/recuperación por REST; CRUD de los 6 nodos |
| UI/UX y animaciones | 4 % | Paleta Navy/Oro, iconos hoteleros, animaciones en StartPage y LoginRegisterPage |
| Mantenimientos | 4 % | 6 CRUD completos con validaciones y reglas |
| Navegación y reportes | 4 % | FlyoutPage estático, reporte con filtros, CSV y backup |

## 9. Preguntas abiertas
1. ¿Cómo se relaciona el usuario de Firebase Auth (uid, texto) con `usuario.idusuario` (bigint)?
   Propuesta: guardar el registro en `usuario/<uid>` y mantener `idusuario` como número secuencial.
2. ¿Cómo se generan los ids bigint? Propuesta: mayor id existente + 1 (sin nodos extra).
3. ¿Qué diferencia hay entre el nodo `administrador` y `usuario.is_admin`? Propuesta: `administrador` son
   las personas que administran hoteles (FK de hotel); `is_admin` es el permiso dentro de la app.
4. ¿Un usuario normal (cliente) puede hacer reservas desde la app, o solo los administradores?
5. ¿`ocupacion` = personas por habitación y `cantidad` = habitaciones reservadas? ¿O al revés?
6. ¿Cómo se crea el primer administrador? Propuesta: el primer usuario registrado queda con `is_admin = true`.
