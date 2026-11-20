# Especificación — Aurum Palace 2.0 (Sistema de Reservación Hotelera)

> Versión 2 — 19 de noviembre de 2026. Reemplaza la especificación MAUI de la Fase 0 anterior.
> Fuentes que mandan: `docs/Reservacion_Hotelera.docx` (documento del profesor) y la sección 14 de
> `docs/TRASPASO_AurumPalace2.md`. La v1 (`referencia-v1/`) solo inspira lo visual y algunos patrones.
> Lo marcado **[CONFIRMAR CON EL PROFESOR]** está decidido (D21) pero se valida en clase; si cambia, se ajusta.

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
  Se prueba en el emulador (Android 14) y en el teléfono de David Matos (Android 13, API 33).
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
  (comando del ViewModel). Si ya hay sesión guardada válida, entra directo al menú (pospuesto a la Fase 6, D32).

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
    (`is_active = true`, `is_admin = false` —salvo el primer usuario de la base, que queda como administrador—, `fechacreacion = ahora`, `clave` = marcador, ver 4.1).
- Un usuario con `is_active = false` no puede entrar (mensaje claro).

### 3.3 Menú principal estático (FlyoutPage)
- Panel lateral fijo con encabezado (logo, nombre y rol del usuario) y estas opciones con iconos:
  - Inicio (ic_home): saludo según la hora y 3 indicadores: hoteles activos, reservas vigentes, llegadas de hoy.
  - Mantenimiento (ic_settings) — **solo `is_admin = true`**: abre el menú de los 6 mantenimientos.
  - Mis reservas (ic_calendar) — para clientes (**obligatorio**, D29): el cliente crea y consulta solo sus propias reservas (`cliente_id` = su `idusuario`). Modificarlas o cancelarlas es solo del administrador (D29). El administrador gestiona todas desde Mantenimiento.
  - Reportes (ic_report) y Respaldo (ic_backup) — solo administradores.
  - Integrantes (ic_group): universidad, asignatura, sección, profesor, integrantes y tecnologías.
    Integrantes: Oliver Tejeda (24-SISN-1-042) y David Matos (23-EIST-1-062). Profesor: Daniel Germán C. Elvin. Sección 707. Pendientes: nombre de la universidad y nombre oficial de la asignatura.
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
| 6 | Reservas | ic_calendar | hotel, tipo de habitación, fechainicio, fechafin, ocupacion, cantidad, nombretomador, cliente | El precio lo calcula la app (sección 5). Muestra la disponibilidad antes de grabar. Desde "Mis reservas", el cliente es siempre el usuario con sesión. |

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
| `usuario` | idusuario (bigint→long), usuario (string), nombres (string), apellidos (string), correo (string), clave (string), is_active (bool, true), is_admin (bool, false), fechacreacion (datetime→DateTime) | el uid de Firebase Auth (`usuario/<uid>`); `idusuario` es un número consecutivo (D21) |
| `administrador` | administrador_id (bigint→long), nombre (string), is_active (bool, true) | administrador_id |
| `hotel` | idhotel (bigint→long), nombre, descripcion (string), categoria (tinyint→byte), domicilio, localidad, provincia, codpostal, telefono (string), administrador_id (FK → administrador) | idhotel |
| `habitacion` | idhabitacion (bigint→long), nombre (string), capacidad (tinyint→byte) | idhabitacion |
| `TipoHabitacion` | hotel_id (FK → hotel), habitacion_id (FK → habitacion), descripcion (string), precio (decimal), numhabitaciones (tinyint→byte) | compuesta: `"<hotel_id>_<habitacion_id>"` |
| `reserva` | idreserva (bigint→long), fechainicio, fechafin (datetime→DateTime), precio (decimal), ocupacion (tinyint→byte), nombretomador (string), cantidad (int), cliente_id (FK → usuario.idusuario), hotel_id + habitacion_id (FK → TipoHabitacion) | idreserva |

Convenciones:
- Fechas en JSON como texto ISO 8601 (`2026-12-01T00:00:00`). Precios como número.
- Los ids `bigint` se generan en la app: el mayor id del nodo + 1 (D21).
- Las propiedades C# se llaman igual que los campos del documento, para que la correspondencia sea evidente.

### 4.1 Campo `usuario.clave`
No se guarda la contraseña real: la gestiona Firebase Auth. En `clave` se guarda el marcador fijo
`"gestionada por Firebase Auth"`. **Decidido (D28)**: nunca la contraseña ni un hash, porque cualquier
usuario con sesión puede leer el nodo `usuario`. El documento del profesor no lo especifica; es una decisión
nuestra por seguridad y se justifica en el informe técnico.

### 4.2 Reglas de seguridad de la base (se publican en la Fase 6, con permiso del usuario)
- Leer: cualquier usuario autenticado.
- Escribir en `administrador`, `hotel`, `habitacion`, `TipoHabitacion` y en `usuario` de otros:
  solo si el usuario actual tiene `is_admin = true`.
- `reserva`: el administrador escribe cualquiera; un cliente solo crea reservas nuevas con su propio `cliente_id`; no edita ni borra (D29).
  Se propone al llegar a esa fase y se publica solo con permiso del usuario.
- Es posible porque el registro de `usuario` se guarda bajo la clave del uid (D21).

## 5. Reglas de negocio (sección 14.3)
Viven en clases probadas con xUnit, no en las vistas.
1. **Fechas**: `fechafin` debe ser posterior a `fechainicio`; noches = días entre ambas (mínimo 1).
   No se crean reservas con `fechainicio` en el pasado.
2. **Disponibilidad**: dos reservas del mismo hotel y habitación se cruzan si
   `inicioA < finB` y `inicioB < finA` (el día de salida queda libre para otra entrada).
   La suma de `cantidad` de las reservas que se cruzan, más la nueva, no puede superar
   `numhabitaciones` del TipoHabitacion.
3. **Ocupación**: `ocupacion` (personas por habitación) va de 1 a `capacidad` de la habitación.
   `cantidad` (habitaciones reservadas) es al menos 1. **[CONFIRMAR CON EL PROFESOR]**
4. **Calculadora de precio**: `precio = noches × TipoHabitacion.precio × cantidad`, redondeado a 2 decimales. Se muestra en pesos dominicanos (RD$, D35).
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
8. Hotel: `categoria` de 1 a 5; teléfono con 7 a 15 dígitos (se permiten espacios, guiones, paréntesis y un "+" inicial); código postal opcional de 5 dígitos; administrador activo. Precio del TipoHabitacion mayor que 0.

Descartado de la v1: check-in/check-out, ITBIS, cargo por servicio, configuración del hotel, categorías, huéspedes y los 4 roles.

## 6. Identidad visual (inspirada en la v1)
- Paleta: Navy `#0B1426`, NavyMedio `#14213D`, NavyClaro `#22355E`, Oro `#C9A227`, OroClaro `#E9CF7A`,
  OroOscuro `#9C7A12`, Marfil `#FAF7F0` (fondo), Champaña `#EADFC3`, texto oscuro `#1C1C28`, gris `#6B7280`,
  éxito `#2E7D5B`, peligro `#B3261E`, advertencia `#C77D1A`.
- Fuentes: Cinzel (títulos) y Playfair Display Italic (lemas), licencia SIL OFL.
- Logo: opción A "Corona" (aprobado en el PC3, D26), también como icono de la app.
- Iconos vectoriales de Android (D26): ic_home (Inicio), ic_settings (Mantenimiento), ic_user (Usuarios),
  ic_admin (Administradores), ic_hotel (Hoteles), ic_bed (Habitaciones), ic_door (Tipo de Habitación),
  ic_calendar (Reservas y Mis reservas), ic_report (Reportes), ic_backup (Respaldo), ic_group (Integrantes),
  ic_logout (Cerrar sesión).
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

## 9. Preguntas abiertas — respondidas el 19 nov 2026 (ver D21)
1. Usuario de Firebase Auth ↔ `idusuario`: el registro va en `usuario/<uid>`; `idusuario` es un número consecutivo. **Decidido.**
2. Ids bigint: mayor id existente + 1. **Decidido.**
3. `administrador` = personas que dirigen hoteles (FK de hotel); `is_admin` = permiso dentro de la app. **[CONFIRMAR CON EL PROFESOR]**
4. **Cambió (confirmado por el profesor, D29):** las reservas las crean clientes y administradores. El cliente crea y consulta solo las suyas; el administrador gestiona todas desde Mantenimiento. Modificar y cancelar: solo el administrador.
5. `ocupacion` = personas por habitación; `cantidad` = habitaciones reservadas. **[CONFIRMAR CON EL PROFESOR]**
6. El primer usuario registrado queda con `is_admin = true`; los demás, con `false`. **Decidido.**

Entrega confirmada: 10 de diciembre de 2026. Pendientes: puntos 3 y 5 con el profesor; nombre oficial de la asignatura. Profesor: Daniel Germán C. Elvin.
