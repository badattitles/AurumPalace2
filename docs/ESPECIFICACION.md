# Especificación — Aurum Palace 2.0

> Fuente: la v1 en `referencia-v1/` (Xamarin.Forms) y la sección 2 de `docs/TRASPASO_AurumPalace2.md`.
> Este documento describe **qué** hace la app; no contiene código de la v1.
> Las mejoras de la v2 se marcan con **[v2]**.

## 1. Alcance
- App Android de gestión de un hotel de lujo ("Aurum Palace").
- Personal del hotel: inicia sesión, administra habitaciones, categorías, huéspedes, reservaciones y usuarios; consulta indicadores y reportes.
- Backend: Firebase Authentication + Realtime Database por API REST (sin SDK). Timeout de 30 s.

## 2. Roles y permisos

| Acción | Administrador | Gerente | Recepcionista | Concierge |
|---|:-:|:-:|:-:|:-:|
| Iniciar sesión, ver menú y KPI | ✓ | ✓ | ✓ | ✓ |
| CRUD de Categorías, Habitaciones, Huéspedes | ✓ | ✓ | ✓ | ✓ |
| CRUD de Reservaciones, check-in/out, cancelar | ✓ | ✓ | ✓ | ✓ |
| Ver lista de Usuarios | ✓ | ✓ | ✓ (solo lectura) | ✓ (solo lectura) |
| Crear, editar, eliminar Usuarios | ✓ | ✓ | ✗ | ✗ |
| Cambiar parámetros del hotel | ✓ | ✓ | ✗ | ✗ |
| Cargar datos demo | ✓ | ✓ | ✗ | ✗ |
| Editar su propio perfil (nombre) y pedir cambio de contraseña | ✓ | ✓ | ✓ | ✓ |

- En la v1, "es administrador" = Administrador **o** Gerente.
- El primer usuario que se registra en la base queda como **Administrador**; los siguientes, como **Recepcionista**.
- Si un usuario no tiene perfil al iniciar sesión, se le crea uno (nombre sugerido a partir del correo: `maria.perez@x.com` → "Maria Perez").
- Íconos por rol: Administrador 👑, Gerente 🎩, Recepcionista 🛎️, Concierge 🗝️.
- **[v2]** Los permisos también se aplican en las reglas de Firebase (por rol), no solo en la app.
- **[v2]** Pendiente de decidir (PC3): si Recepcionista/Concierge tienen límites extra (por ejemplo, no eliminar categorías). La v1 no los tiene.

## 3. Entidades y campos

Todas heredan de una entidad base con `Id` (texto; es la clave del registro en Firebase).
Formato de Id: `PREFIJO-yyMMddHHmmssfff-NNN` (fecha UTC + número aleatorio 100–999).
Prefijos: CAT, HAB, HUE, RES, USR. El Id de un Usuario es el `localId` (uid) de Firebase Auth.

### Categoría (`categorias`)
| Campo | Tipo | Regla |
|---|---|---|
| Nombre | texto | Obligatorio, mín. 3 letras, único (sin distinguir mayúsculas) |
| Descripcion | texto | Opcional |
| TarifaBase | decimal | > 0 |
| CapacidadMaxima | entero | ≥ 1 |
| Icono | emoji | Uno de: 👑 💎 🌴 🌊 🌺 ⭐ 🏖️ 🛏️ (por defecto 👑) |
| Activa | bool | Por defecto verdadero |
Calculado (no se guarda): cantidad de habitaciones, "Desde US$ X / noche".

### Habitación (`habitaciones`)
| Campo | Tipo | Regla |
|---|---|---|
| Numero | texto | Obligatorio, **único** |
| Piso | entero | 0 a 200 |
| CategoriaId / CategoriaNombre | texto | Obligatorio (se guarda el nombre copiado) |
| PrecioNoche | decimal | > 0 |
| Capacidad | entero | ≥ 1 |
| Vista | texto | Vista al mar, Frente a la playa, Piscina, Jardín tropical, Campo de golf, Ciudad |
| Estado | texto | Disponible, Ocupada, Limpieza, Mantenimiento (por defecto Disponible) |
| Descripcion | texto | Opcional |

### Huésped (`huespedes`)
| Campo | Tipo | Regla |
|---|---|---|
| NombreCompleto | texto | Obligatorio |
| TipoDocumento | texto | Cédula o Pasaporte |
| Documento | texto | Obligatorio, **único** |
| Nacionalidad | texto | Obligatorio |
| Telefono | texto | Opcional; si se escribe: 7–20 caracteres de dígitos, espacio, + - ( ) |
| Correo | texto | Opcional; si se escribe: formato válido |
| EsVip | bool | — |
| Preferencias | texto | Opcional |
| FechaRegistro | fecha | Automática |
Calculado: iniciales (avatar), cantidad de estadías.

### Reservación (`reservaciones`)
| Campo | Tipo | Nota |
|---|---|---|
| Codigo | texto | Legible: `RSV-yyMMdd-NNNN` |
| HuespedId / HuespedNombre | texto | Nombre copiado |
| HabitacionId / HabitacionNumero / CategoriaNombre | texto | Copiados |
| FechaEntrada / FechaSalida | fecha | Solo la parte de fecha |
| Noches | entero | Calculado |
| Adultos / Ninos | entero | Adultos ≥ 1, Niños ≥ 0 |
| PrecioNoche, Subtotal, Impuestos, CargoServicio, Total | decimal | Calculados |
| Estado | texto | Confirmada, Check-in, Check-out, Cancelada |
| Observaciones | texto | Opcional |
| CreadoPor | texto | Correo del usuario que la creó |
| FechaRegistro | fecha | Automática |
| FechaCheckIn / FechaCheckOut | fecha opcional | Se llenan al hacer check-in / check-out |

### Usuario (`Usuarios`)
| Campo | Tipo | Regla |
|---|---|---|
| NombreCompleto | texto | Obligatorio, mín. 3 letras |
| Correo | texto | Válido y único |
| Rol | texto | Uno de los 4 roles |
| Activo | bool | Por defecto verdadero |
| FechaRegistro | fecha | Automática |
Al crear un usuario, el Administrador/Gerente asigna una **contraseña temporal** (mín. 8). La app crea la cuenta en Firebase Auth y el perfil.
**[v2]** Crear la cuenta del nuevo usuario sin cambiar la sesión del administrador actual.

### Configuración del hotel (`configuracion`, un solo registro)
| Campo | Por defecto | Regla |
|---|---|---|
| PorcentajeItbis | 18 | 0 a 100 |
| PorcentajeServicio | 10 | 0 a 100 |
| HoraCheckIn | 15:00 | HH:mm |
| HoraCheckOut | 12:00 | HH:mm |
| Moneda | US$ | US$, RD$, € |
| ActualizadoPor / FechaActualizacion | — | Automáticos |

### Integrante (no se guarda en Firebase)
Nombre, Matrícula, Responsabilidad. Datos fijos en la app (ver sección 7).

## 4. Reglas de negocio

### Reservaciones
1. **Activa** = Confirmada o Check-in.
2. Flujo de estados: Confirmada → Check-in → Check-out, o Confirmada → Cancelada.
3. Solo se edita una reservación **Confirmada**. En Check-in no se edita ni se elimina ("El huésped está hospedado. Registra primero el check-out.").
4. La fecha de salida debe ser posterior a la de entrada.
5. Una reservación nueva no puede empezar antes de hoy.
6. Estadía máxima: 60 noches.
7. Al menos 1 adulto. Adultos + niños ≤ capacidad de la habitación.
8. No se reserva una habitación en Mantenimiento.
9. **Sin cruce de fechas**: no puede haber otra reservación activa de la misma habitación con `entradaA < salidaB` y `entradaB < salidaA` (el día de salida de una puede ser el de entrada de otra). El mensaje indica el código y fechas de la reserva que choca.
10. Cálculo: `noches = días entre fechas (mín. 0)`; `subtotal = precio × noches`; `ITBIS = subtotal × %ITBIS`; `servicio = subtotal × %servicio`; `total = subtotal + ITBIS + servicio`. Cada importe se redondea a 2 decimales (mitades hacia arriba). Los porcentajes salen de Configuración.
11. **Check-in**: solo desde una Confirmada; no antes de la fecha de entrada; no si la habitación está Ocupada o en Mantenimiento. Deja la reserva en Check-in (guarda la hora) y la habitación en **Ocupada**.
12. **Check-out**: solo desde Check-in. Deja la reserva en Check-out (guarda la hora) y la habitación en **Limpieza**.
13. **Cancelar**: solo desde Confirmada; pide confirmación.

### Habitaciones
14. El número es único.
15. No se puede sacar de "Ocupada" una habitación con una reserva en Check-in (se hace con el check-out).
16. No se elimina una habitación con reservas activas.
17. Requiere que exista al menos una categoría.

### Categorías
18. Nombre único. No se elimina si tiene habitaciones: se sugiere marcarla inactiva.

### Huéspedes
19. Documento único. No se elimina un huésped con reservas activas.

### Usuarios
20. Un usuario no puede eliminarse, desactivarse ni cambiar su propio rol.
21. Un usuario desactivado no puede iniciar sesión ("Tu usuario está desactivado. Contacta al administrador del hotel.").

### Configuración
22. Porcentajes entre 0 y 100. Solo Administrador o Gerente cambia parámetros o carga datos demo.
23. Los datos demo (categorías, habitaciones, huéspedes, reservaciones) solo se cargan si esas tablas están vacías, y piden confirmación. **[v2]** Además es un punto de control antes de cargarlos en la base real.

### Formatos
- Moneda: símbolo + `#,##0.00` (ej. `US$ 1,250.00`). Fecha: `dd/MM/yyyy`.
- Entrada de números tolerante: acepta `1250`, `1,250.50`, `1250,50`, `US$ 1,250`.
- Saludo: antes de 12 h "Buenos días", antes de 19 h "Buenas tardes", si no "Buenas noches".
- Correo válido: `algo@algo.algo` sin espacios.

## 5. Pantallas

| # | Pantalla | Contenido y comportamiento |
|---|---|---|
| 1 | **Entrada** | Bienvenida animada; el logo "late" cada 3 s. Botones a Login y Registro. |
| 2 | **Login** | Correo y contraseña; ojo para ver la contraseña; "recordar correo" (preferencias del teléfono); enlace "¿Olvidaste tu contraseña?" que pide el correo y envía el enlace de recuperación (mensaje neutro: "si el correo está registrado..."). Valida correo y contraseña vacíos y formato. |
| 3 | **Registro** | Nombre (mín. 3), correo válido, contraseña (mín. 8) y confirmación iguales, aceptar términos (con texto de términos). Al terminar, mensaje de bienvenida y vuelta al login. |
| 4 | **Menú principal** | Saludo según la hora, nombre, rol con ícono y correo. 3 KPI: habitaciones Disponibles, reservas activas, llegadas hoy (Confirmadas con entrada hoy); "—" si falla la carga. Accesos: Mantenimiento, Reportes, Configuración, Integrantes. Cerrar sesión con confirmación. |
| 5 | **Menú de mantenimiento** | Accesos a los 5 CRUD. **[v2]** con su ViewModel. |
| 6–10 | **CRUD** Categorías, Habitaciones, Huéspedes, Reservaciones, Usuarios | Forma común: encabezado, botón "➕ AGREGAR NUEVO/A …", filtro (estado y/o texto), lista con tarjetas (íconos y color por estado), formulario con **GRABAR / ACTUALIZAR / ELIMINAR / CANCELAR**; eliminar pide confirmación; mensajes de éxito/error. Genérico para las 5 entidades. |
| 8b | Reservaciones (extra) | Botones Check-in, Check-out y Cancelar reservación según el estado; resumen del cálculo en vivo (noches, subtotal, ITBIS %, servicio %, total). |
| 10b | Usuarios (extra) | Aviso "🔒 solo consulta" para roles sin permiso. Campo de contraseña temporal solo al crear. |
| 11 | **Menú de reportes** | Accesos a Panel ejecutivo y Reporte de reservaciones. |
| 12 | **Panel ejecutivo** | Total de habitaciones y % ocupación (Ocupadas / total); barras por estado de habitación; reservas activas; llegadas hoy; salidas hoy (Check-in con salida hoy); huéspedes (total y VIP); ingresos del mes (por mes de entrada) y totales; tarifa promedio (subtotal / noches); ingresos por categoría (barras); top 3 mejores huéspedes. Las **canceladas no cuentan** en ingresos. Botón compartir (texto). |
| 13 | **Reporte de reservaciones** | Filtros: estado, búsqueda (huésped, código, nº habitación), rango de fechas de entrada (por defecto el mes actual). Totales: cantidad, noches, ingresos (sin canceladas). Detalle de una reserva al tocarla. Compartir como texto. |
| 14 | **Configuración** | Perfil (nombre editable, rol, correo); cambiar contraseña (envía enlace al correo); parámetros del hotel (ITBIS, servicio, horarios, moneda) editables solo por Admin/Gerente; cargar datos demo; versión de la app. |
| 15 | **Integrantes** | Universidad, asignatura, sección, profesor, nombre del proyecto, integrantes (iniciales, nombre, matrícula, responsabilidad) y tecnologías usadas. |

Orden de recorte si hay retraso (traspaso, sección 5): compartir reporte → animaciones → mejores huéspedes → ingresos por categoría.

## 6. Firebase

### Autenticación (REST)
| Operación | Endpoint |
|---|---|
| Login | POST `identitytoolkit.googleapis.com/v1/accounts:signInWithPassword?key=<ApiKey>` |
| Registro | POST `…/accounts:signUp?key=<ApiKey>` |
| Recuperar contraseña | POST `…/accounts:sendOobCode?key=<ApiKey>` (`requestType: PASSWORD_RESET`) |
| Renovar token | POST `securetoken.googleapis.com/v1/token?key=<ApiKey>` |
Ante una respuesta 401 (token vencido) se renueva el token y se reintenta **una vez**. Los errores de Firebase (EMAIL_NOT_FOUND, INVALID_PASSWORD, EMAIL_EXISTS, etc.) se traducen a mensajes en español.

### Realtime Database
- URL: `<DatabaseUrl>/aurum_palace/<nodo>/<id>.json?auth=<idToken>`. Operaciones GET, PUT, DELETE.
- Consulta liviana `shallow=true` para saber si un nodo tiene registros.

```
aurum_palace/
  Usuarios/<uid>          (ojo: con mayúscula, igual que la v1)
  categorias/<CAT-…>
  habitaciones/<HAB-…>
  huespedes/<HUE-…>
  reservaciones/<RES-…>
  configuracion           (un solo objeto)
```

- Reglas v1: `auth != null` (cualquier usuario autenticado lee y escribe todo).
- **[v2]** Reglas por rol: leer requiere usuario activo; `Usuarios` y `configuracion` solo los escribe Admin/Gerente (salvo el propio perfil sin cambiar rol/activo); validaciones básicas de campos. Publicarlas es un punto de control.
- **[v2]** ApiKey y DatabaseUrl fuera del código versionado (`Secrets.cs` en `.gitignore`). La v1 las tenía escritas en el código.

## 7. Identidad visual
- Paleta: Navy `#0B1426`, Navy medio `#14213D`, Navy claro `#22355E`; Oro `#C9A227`, Oro claro `#E9CF7A`, Oro oscuro `#9C7A12`; Marfil (fondo) `#FAF7F0`, Champaña `#EADFC3`; texto `#1C1C28` / gris `#6B7280`.
- Estados: Éxito `#2E7D5B`, Peligro `#B3261E`, Advertencia `#C77D1A`, Info `#2F5D9B`.
  - Habitación: Disponible verde ✓, Ocupada rojo ●, Limpieza azul ✨, Mantenimiento ámbar 🔧.
  - Reserva: Confirmada azul 📅, Check-in verde 🛎️, Check-out gris 🔑, Cancelada rojo ✖.
- Fuentes: Cinzel (regular y negrita) para títulos, Playfair Italic para acentos. Licencia OFL (incluida en la v1).
- Emojis como íconos. Logo `logo_hotel.png`.
- **[v2]** Ningún color fuera de `Resources/Styles`.

## 8. Datos de la pantalla Integrantes
- Universidad: Universidad O&M (según la v1; **confirmar**).
- Asignatura: Programación de Dispositivos Móviles (506146) (según la v1; **confirmar**).
- Sección 0707 · Cuatrimestre septiembre–diciembre 2026.
- Profesor: **PENDIENTE**.
- Integrantes: Oliver Tejeda (24-SISN-1-042); David Matos (matrícula **PENDIENTE**).
- Tecnologías v2: .NET 10, .NET MAUI 10, C#, XAML, MVVM (CommunityToolkit), Firebase Authentication y Realtime Database, xUnit.

## 9. Lecciones de la v1 que la v2 corrige
Colores fuera de la paleta · sesión en variables estáticas · menú de mantenimiento sin ViewModel · reglas de Firebase abiertas · cero pruebas · documentación con números de línea · `MainPage.xaml` sobrante · claves de Firebase escritas en el código.
