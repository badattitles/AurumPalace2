# Aurum Palace 2.0 — Traspaso de contexto

> Archivo de traspaso generado el 18 de noviembre de 2026 a partir de un chat de planificación.
> Asistente que lo lee: todo lo de aquí es contexto confirmado. No repitas la investigación;
> solo verifica lo marcado como PENDIENTE. Continúa desde la sección "Estado actual".

## 1. Situación
- Proyecto final universitario (sección 707): app Android de gestión hotelera.
- Equipo: el usuario (no programa) y su compañero Matos.
- Entrega: miércoles 25 de noviembre de 2026 (una semana desde el 18 de noviembre).
- Método: Claude Code construye todo el código. El usuario interviene solo en los puntos de control (sección 6).
- Referencia: versión 1 "Aurum Palace" (Xamarin.Forms), en el .zip "AurumPalace_ProyectoFinal_Secc707".
  Hay además una guía de estudio de la v1 en un artifact de claude.ai.
  El .zip NO se ha localizado todavía: va en la carpeta `referencia-v1/` del proyecto.

## 2. Qué hace la v1 (especificación de partida)
- Plataforma: Xamarin.Forms 5.0.0.2196, C# 7.3, .NET Standard 2.0, Xamarin.Essentials 1.7.0, MVVM, Android. iOS excluido. Unas 7.900 líneas.
- Backend: Firebase Authentication y Realtime Database por API REST con HttpClient (sin SDK); timeout de 30 s.
  - Login: POST `identitytoolkit.googleapis.com/v1/accounts:signInWithPassword`
  - Registro: `accounts:signUp`. Recuperación: `accounts:sendOobCode`.
  - Renovar token: POST `securetoken.googleapis.com/v1/token`. Ante una respuesta 401 renueva y reintenta una vez.
  - Datos: GET/PUT/DELETE `<url>/aurum_palace/<nodo>/<id>.json?auth=<token>`.
  - Nodos: Usuarios, categorias, habitaciones, huespedes, reservaciones, configuracion.
  - Prefijos de Id: CAT, HAB, HUE, RES, USR.
  - Reglas de la base: `auth != null` (inseguro; se mejora en la v2).
- Roles: Administrador, Gerente, Recepcionista, Concierge. El primer usuario registrado queda como Administrador.
- Pantallas:
  - Entrada: bienvenida animada; el logo "late" cada 3 s.
  - Login: recordar correo con Preferences, ojo para ver la contraseña.
  - Registro: nombre de al menos 3 letras, correo válido, contraseña de al menos 8, aceptar términos.
  - Menú principal: saludo según la hora, nombre y rol, 3 KPI (habitaciones disponibles, reservas activas, llegadas hoy), cerrar sesión con confirmación.
  - Menú de mantenimiento.
  - CRUD de Habitaciones, Categorías, Huéspedes, Reservaciones y Usuarios. Todos usan la misma forma: encabezado, botón agregar, filtro, lista, formulario con GRABAR / ACTUALIZAR / ELIMINAR / CANCELAR. El CRUD es genérico (`MaestroBaseVM<T>`, `Repositorio<T>`).
  - Panel ejecutivo: ocupación, reservas activas, llegadas y salidas de hoy, ingresos del mes y totales, tarifa promedio, ingresos por categoría, mejores huéspedes. Las canceladas no cuentan en los ingresos.
  - Reporte de reservaciones: con filtros y opción de compartir.
  - Configuración: perfil, contraseña y parámetros (ITBIS 18 %, servicio 10 %, horarios, moneda). Porcentajes entre 0 y 100. Solo Administrador o Gerente cambia parámetros o carga datos demo.
  - Integrantes: universidad, asignatura, sección, profesor, integrantes, tecnologías.
- Reglas de negocio:
  - No reservar con fechas que se crucen con otra reserva activa de la misma habitación.
  - No superar la capacidad de la habitación.
  - No reservar una habitación en mantenimiento.
  - Calcular noches, ITBIS, servicio y total.
  - Check-in: no antes de la fecha de entrada, ni con la habitación ocupada o en mantenimiento; deja la habitación Ocupada.
  - Check-out: deja la habitación en Limpieza.
  - El número de habitación es único.
  - No eliminar: una categoría con habitaciones (se sugiere inactivarla); una habitación o un huésped con reservas activas; un usuario a sí mismo.
  - Un usuario no puede desactivarse ni cambiar su propio rol.
  - Un usuario desactivado no puede iniciar sesión.
  - Reserva activa = Confirmada o Check-in.
  - Estados de la reserva: Confirmada → Check-in → Check-out, o Confirmada → Cancelada. En Check-in no se edita ni se elimina.
- Identidad visual: paleta Navy (azul marino), Oro y Marfil (fondo); fuentes Cinzel y Playfair; emojis como íconos; logo `logo_hotel.png`.

## 3. Decisiones tomadas (verificadas el 18 de noviembre de 2026)
- Xamarin.Forms: sin soporte desde el 1 de mayo de 2024. Visual Studio 2026 ya no abre proyectos Xamarin; solo VS 2022 17.14 los abre.
- Stack elegido: **.NET 10 (LTS) + .NET MAUI 10**, C#, XAML, MVVM con CommunityToolkit.Mvvm y CommunityToolkit.Maui, Shell, inyección de dependencias, Firebase por REST, solo Android (`net10.0-android`), xUnit.
  - MAUI 10 tiene soporte hasta el 11 de mayo de 2027.
  - Se descartó .NET 11 / MAUI 11 (salió el 10 de noviembre de 2026; soporte hasta mayo de 2028) por ser demasiado nuevo: las librerías todavía se están ajustando.
- Arquitectura: `src/AurumPalace.Core` (lógica testeable, sin MAUI) + `src/AurumPalace.App` (MAUI) + `tests/AurumPalace.Core.Tests` + `docs/` + `referencia-v1/`.
- IDE: Visual Studio 2026 Community con la carga de trabajo ".NET Multi-platform App UI development". Claude Code se ejecuta en la terminal.

## 4. Estado actual (al cierre del chat anterior)
- [ ] PENDIENTE PC0: Matos le pregunta al profesor si Xamarin.Forms es obligatorio o si acepta .NET MAUI.
      Si exige Xamarin → aplicar el Plan B (sección 8).
- [ ] PENDIENTE: confirmar el sistema operativo y la RAM de la laptop (se asume Windows) y el plan de Claude (Pro o Max; el plan gratis no incluye Claude Code).
- [ ] PENDIENTE: localizar el .zip de la v1.
- [ ] PENDIENTE: nombres de los integrantes y del profesor, y la universidad y asignatura exactas (para la pantalla Integrantes).
- [ ] Nada instalado aún. Siguiente paso: checklist de la sección 7 y luego la Fase 0.

## 5. Plan de 7 días
| Día | Fecha | Fase | Resultado | Usuario |
|---|---|---|---|---|
| 1 | mié 18 nov | PC0 + entorno + Fase 0 | Decisión del profesor, instalación, especificación, app vacía en el emulador | PC0, PC1 |
| 2 | jue 19 nov | Fase 1 Núcleo | Tema, fuentes, Shell, servicios HTTP y Firebase, sesión | PC2 Firebase, PC3 diseño |
| 3 | vie 20 nov | Fase 2 Acceso | Entrada, login, registro, recuperación, perfiles y roles | PC4 |
| 4 | sáb 21 nov | Fase 3 Mantenimientos | CRUD genérico + Categorías, Habitaciones, Huéspedes, Usuarios | PC4 |
| 5 | dom 22 nov | Fase 4 Reservaciones | Reglas, cálculo, check-in y check-out, con pruebas | PC4 |
| 6 | lun 23 nov | Fase 5 + Fase 6 | Panel, reporte, configuración, integrantes, datos demo; pruebas, revisión, reglas de Firebase por rol | PC4 |
| 7 | mar 24 nov | Fase 7 Entrega | APK firmado, guía de estudio, video de respaldo, ensayo | PC5 |
| — | mié 25 nov | Entrega | — | — |

- Congelar funciones el lunes 23 por la noche.
- Si hay retraso, se recorta en este orden: compartir reporte → animaciones → mejores huéspedes → ingresos por categoría.
- Nunca se recortan: login y roles, los 5 CRUD, las reglas de reserva, check-in/out, el panel básico.

## 6. Puntos de control (Claude se detiene y pide al usuario)
- PC0: requisitos del curso.
- PC1: instalar y activar el entorno (cuentas, administrador, virtualización en la BIOS).
- PC2: consola de Firebase (crear el proyecto, activar Email/Password, crear la Realtime Database, copiar la ApiKey y la URL). Claude guía clic por clic.
- PC3: aprobar nombre, colores, pantallas e integrantes.
- PC4: probar en el emulador al cierre de cada fase.
- PC5: probar el APK y ensayar la exposición.
- Además, antes de: borrar archivos, cambiar el stack, publicar reglas de Firebase o cargar datos demo en la base real.
- Nunca pedir contraseñas por chat.

## 7. Checklist de la laptop (Windows)
1. Requisitos: Windows 10 1809+; 16 GB de RAM recomendados para el emulador (con 8 GB, usar un teléfono físico); unos 40 GB libres en SSD; virtualización activa en la BIOS.
2. Git for Windows.
3. Claude Code, desde PowerShell sin administrador: `irm https://claude.ai/install.ps1 | iex`.
   Abrir una terminal nueva, ejecutar `claude --version` y `claude doctor`, y luego `claude` para iniciar sesión.
4. Visual Studio 2026 Community con la carga de trabajo .NET MAUI (incluye .NET 10, OpenJDK, Android SDK y emulador).
5. Un emulador Android desde Device Manager, o un teléfono con depuración USB.
6. Cuenta de GitHub y cuenta de Google (Firebase).

## 8. Plan B: si el profesor exige Xamarin.Forms
- Visual Studio 2022 17.14 con el componente Xamarin. No instalar VS 2026 encima ni actualizar nada si ya funciona.
- Prueba previa: abrir la v1 y ejecutarla en el emulador. Si corre, el entorno ya existe.
- Stack: Xamarin.Forms 5.0 + Xamarin.Essentials. Core y Compartido en .NET Standard 2.0. CommunityToolkit.Mvvm. Solo Android.
- Compilar con el MSBuild.exe de VS 2022 (los proyectos Xamarin.Android no compilan con `dotnet build`). Desplegar con `adb`. Claude crea `ejecutar.ps1` para hacerlo en un solo comando.
- Emulador en Android 14 (API 34) o menor.
- Pruebas xUnit con `dotnet test` sobre Core (netstandard2.0): funciona igual.
- El plan de 7 días no cambia.

## 9. Lecciones de la v1 (no repetir)
- Colores escritos fuera de la paleta (en 3 sitios).
- Sesión guardada en variables estáticas.
- Menú de mantenimiento sin ViewModel.
- Reglas de Firebase abiertas a cualquier usuario autenticado.
- Cero pruebas automáticas.
- Documentación con números de línea.
- `MainPage.xaml` sobrante de la plantilla.

## 10. CLAUDE.md (guardar en la raíz del proyecto)
```markdown
# CLAUDE.md — Aurum Palace 2.0

## Usuario y comunicación
- El usuario es estudiante y NO programa. Tú escribes todo el código, las pruebas y la documentación.
- Responde en español, con frases cortas. Si usas un término técnico, explícalo en una línea.
- Nunca le pidas que edite código. Pídele solo lo de "Puntos de control".
- Al cerrar cada tarea dile: qué cambió, cómo probarlo en el emulador (pasos numerados) y qué sigue.
- Entrega el 25 de noviembre de 2026. Prioriza lo que la sección 5 de docs/TRASPASO_AurumPalace2.md marca como "nunca se recorta".

## Qué construimos
App Android para gestionar un hotel de lujo. Especificación: docs/ESPECIFICACION.md
(se escribe en la Fase 0 a partir de referencia-v1/ y de la sección 2 del traspaso).
referencia-v1/ es solo lectura: inspírate, no copies.

## Stack (no cambiar sin una decisión aprobada en docs/DECISIONES.md)
- .NET 10 + .NET MAUI 10, C#, XAML. Solo Android: net10.0-android.
- MVVM con CommunityToolkit.Mvvm ([ObservableProperty], [RelayCommand]) y CommunityToolkit.Maui.
- Navegación con Shell. Inyección de dependencias en MauiProgram.cs.
- Firebase Authentication + Realtime Database por API REST con HttpClient (sin SDK).
- Pruebas: xUnit sobre AurumPalace.Core.

## Estructura
- src/AurumPalace.Core: Modelos, Reglas, Calculos, Validaciones, Servicios (Firebase REST), interfaces. Sin MAUI.
- src/AurumPalace.App: Views, ViewModels, Resources/Styles (Colors.xaml, Styles.xaml), Fonts, Images, MauiProgram.cs.
- tests/AurumPalace.Core.Tests: xUnit.
- docs/: TRASPASO_AurumPalace2.md, ESPECIFICACION.md, ESTADO.md, DECISIONES.md, GUIA-ESTUDIO.md.

## Comandos
- Compilar: dotnet build src/AurumPalace.App -f net10.0-android
- Ejecutar: dotnet build src/AurumPalace.App -t:Run -f net10.0-android
- Pruebas: dotnet test
- Dispositivos conectados: adb devices

## Reglas de código
- Toda regla de negocio o cálculo vive en Core y tiene al menos una prueba. Los ViewModels solo orquestan.
- Colores, tamaños y textos de marca solo en Resources/Styles. Ningún color escrito en C# ni en una vista.
- Cada pantalla = Page.xaml + Page.xaml.cs (solo InitializeComponent y animaciones) + ViewModel.
- La sesión vive en ISesionService inyectado; nada de estáticos globales.
- Errores de Firebase traducidos a mensajes claros en español.
- Dominio en español (Habitacion, Reservacion); sufijos técnicos estándar (ViewModel, Service, Page).
- Comentarios /// en español en clases públicas, explicando el porqué: sirven para la exposición.
- Documenta por clase y método, nunca por número de línea.

## Secretos
- ApiKey y DatabaseUrl de Firebase en src/AurumPalace.App/Secrets.cs, listado en .gitignore; plantilla en Secrets.example.cs.
- Nunca pidas, muestres ni guardes contraseñas. Nunca hagas commit de Secrets.cs.

## Ciclo de cada tarea
1. Lee docs/ESTADO.md para saber la fase y el siguiente paso.
2. Escribe un plan corto (archivos y resultado visible). Ejecútalo sin esperar, salvo que toque un punto de control.
3. Implementa en pasos pequeños; compila tras cada paso; corre dotnet test.
4. Si algo falla, diagnostica y corrige tú (hasta 3 intentos con hipótesis distintas); después explica el bloqueo en lenguaje simple.
5. Commit en español: "fase-N: qué se hizo".
6. Actualiza docs/ESTADO.md (hecho / pendiente / siguiente) y anota las decisiones en docs/DECISIONES.md.

## Puntos de control: detente y pide al usuario
PC0 requisitos del curso · PC1 entorno · PC2 consola de Firebase · PC3 aprobación de diseño y datos
· PC4 prueba al cierre de cada fase · PC5 entrega.
También antes de: borrar archivos, cambiar el stack, publicar reglas de Firebase o cargar datos demo en la base real.

## Terminado (por fase)
Compila sin errores, dotnet test en verde, el usuario probó el flujo en el emulador,
ESTADO.md al día y commit hecho.
```

## 11. Primer prompt para Claude Code
Ejecutar `claude` dentro de `C:\Proyectos\AurumPalace2`, que ya debe contener
`referencia-v1\` con el .zip y `docs\TRASPASO_AurumPalace2.md`:
```
Lee docs/TRASPASO_AurumPalace2.md completo. Luego:
1. Crea CLAUDE.md en la raíz con el contenido de su sección 10.
2. Verifica mi entorno con claude --version, git --version, dotnet --info, dotnet workload list
   y adb devices. Dame una tabla: componente, estado, cómo arreglarlo. Si falta algo, detente y guíame.
3. Descomprime referencia-v1/*.zip y escribe docs/ESPECIFICACION.md: pantallas, entidades y campos,
   reglas, roles y permisos, nodos de Firebase. Usa también la sección 2 del traspaso. No copies código.
4. Crea docs/ESTADO.md con el plan de 7 días y marca la Fase 0 en curso.
5. Crea la solución según CLAUDE.md, compílala y ejecútala en el emulador con una pantalla "Aurum Palace 2.0".
6. Inicializa git con un .gitignore para .NET y haz el primer commit.
```

## 12. Fuentes verificadas
- Instalación de Claude Code: https://code.claude.com/docs/en/setup
- Soporte de .NET MAUI: https://dotnet.microsoft.com/en-us/platform/support/policy/maui
- Soporte de Xamarin: https://dotnet.microsoft.com/en-us/platform/support/policy/Xamarin
- Xamarin eliminado en Visual Studio 2026: https://learn.microsoft.com/en-us/visualstudio/releases/2026/port-migrate-and-upgrade-visual-studio-projects
- Lanzamiento de .NET 11: https://tecadmin.net/dotnet-11-released-whats-new/
- Instalar .NET MAUI: https://learn.microsoft.com/en-us/dotnet/maui/get-started/installation

## 13. Estado del entorno al 19 de noviembre de 2026 (actualiza las secciones 3, 4 y 7)

> Verificado con scripts de solo lectura y cambios aprobados en el equipo del usuario
> (evidencia en C:\Users\OliverTejeda\CAMBIOS_GBH-0580\). No repitas estas verificaciones;
> en el paso 2 del primer prompt basta con confirmar versiones.

### Decisiones nuevas
- Stack confirmado: **.NET 10 (SDK 10.0.404) + .NET MAUI 10**, como dice la seccion 3.
  OJO: VS 2026 (18.12) trae por defecto el SDK **11.0.100**. El proyecto DEBE llevar un
  `global.json` en la raiz que fije el SDK 10:
  `{ "sdk": { "version": "10.0.404", "rollForward": "latestFeature" } }`
  Sin ese archivo, `dotnet` usara .NET 11 y fallara (la carga MAUI de .NET 11 no esta instalada).
- PC0 sigue PENDIENTE: si el profesor exige Xamarin, se aplica el Plan B (seccion 8).
- Emulador: Android 14 (API 34), elegido porque sirve tanto para MAUI 10 como para el Plan B.

### Equipo
- Host `GBH-0580`, Windows 11 Pro, 15.5 GB de RAM, unos 95 GB libres en C:.
- Es el equipo de trabajo del usuario: trabaja SOLO dentro de `C:\Proyectos\AurumPalace2`.
  No leas ni toques otras carpetas (por ejemplo `~\IT-Trabajo`, `~\CAMBIOS_GBH-0580`).
- Consola: Windows PowerShell 5.1. Lo que necesite administrador (UAC) se lo pides al usuario;
  no lo intentes tu.

### Inventario confirmado
| Componente | Estado | Detalle |
|---|---|---|
| Git | OK | 2.55.0. Falta `user.name` / `user.email`: pideselos al usuario antes del primer commit y configuralos SOLO en este repositorio (`git config` sin `--global`) |
| Claude Code | OK | 2.1.327, plan Pro |
| .NET SDK | OK | 9.0.321, **10.0.404**, 11.0.100 |
| Cargas (banda 10) | OK | `maui-android` 10.0.110, `android` 36.1.118, `maui-windows` 10.0.110 |
| Cargas (banda 11) | Incompleta | Al instalar MAUI 10 se quitaron los paquetes MAUI 11. No se usan; no reparar |
| NuGet | OK | Fuente `nuget.org` agregada (antes solo existia la carpeta offline de VS) |
| Visual Studio 2026 | OK con aviso | Community 18.12, carga .NET MAUI. El componente AndroidTools_MAUI fallo al instalar; no bloquea compilar por la terminal |
| Visual Studio 2022 | OK (respaldo Plan B) | 17.14 con Xamarin. No desinstalar ni actualizar |
| JDK | OK | `C:\Program Files (x86)\Android\openjdk\jdk-17.0.14` (JAVA_HOME vacio, `java` fuera del PATH) |
| Android SDK | OK | `C:\Program Files (x86)\Android\android-sdk`: plataformas 33, 34, 35, 36, 37.0; build-tools 32, 35, 36.0.0, 37; cmdline-tools 7.0 y 12.0; emulador 35.5.10 |
| Hypervisor Platform | OK | Activada y validada |
| Emulador | OK | AVD `AurumPalace_API34`: Pixel 6, Android 14 API 34, Google APIs, x86_64. Lo abre el usuario desde VS (Administrador de dispositivos) |
| adb | OK | `C:\Program Files (x86)\Android\android-sdk\platform-tools\adb.exe` (fuera del PATH). Con el emulador abierto: `emulator-5554 device` |
| GitHub CLI (gh) | No instalado | Opcional |

Si `dotnet build` no encuentra el SDK de Android o el JDK, pasa las rutas de arriba con
`-p:AndroidSdkDirectory=...` y `-p:JavaSdkDirectory=...` antes de proponer instalar nada.
Para ejecutar en el emulador: `dotnet build src/AurumPalace.App -t:Run -f net10.0-android`
con el emulador ya abierto.

### Proyecto
- Carpeta: `C:\Proyectos\AurumPalace2\`
  - `referencia-v1\AurumPalace_ProyectoFinal_Secc707.zip` (v1 original, solo lectura)
  - `docs\TRASPASO_AurumPalace2.md` (este archivo)

### Datos para la pantalla Integrantes
- Oliver Tejeda, matricula 24-SISN-1-042.
- David Matos, matricula PENDIENTE.
- Profesor, universidad y nombre exacto de la asignatura: PENDIENTES. Seccion 707.

### Cuentas
- GitHub: el usuario tiene cuenta. Sin repositorio remoto todavia (git local).
- Firebase: NO hay proyecto. Se crea en PC2 con la cuenta de Google del usuario.

### Calendario real
- El arranque se retraso un dia: la Fase 0 se hace el jueves 19 de noviembre (dia 2).
  Recupera el tiempo comprimiendo las fases 1 y 2; respeta la lista de recortes de la seccion 5.

### Insumos (uso del plan Pro)
- El uso se comparte con el chat de claude.ai; tiene limites por ventana de tiempo y semanales.
- Una fase por sesion. Al cerrar cada tarea deja `docs/ESTADO.md` al dia, para que una sesion
  nueva retome sin releer todo el codigo.
- Si la sesion se corta por limite de uso, el usuario la retoma con `claude --continue`.

## 14. Nuevas instrucciones del profesor (19 de noviembre de 2026) — MANDAN SOBRE TODO LO ANTERIOR

> El profesor asigno proyectos especificos. El nuestro es "Sistema de Reservacion Hotelera".
> El documento oficial esta en `docs/Reservacion_Hotelera.docx`. Si algo de las secciones 1 a 13
> contradice esta seccion o ese documento, manda esta seccion y el documento.

### 14.1 Decisiones del usuario (19/11/2026)
- **Plataforma: Xamarin.Forms (se activa el Plan B de la seccion 8).** El documento lo exige.
  (Solo como referencia: Matos conto en un audio que el profesor comento que "todos usan MAUI";
  no cambia nada, seguimos el documento.)
- **Modelo de datos: el del documento, al pie de la letra** (6 nodos, mismos nombres y campos).
  Se abandona el modelo de la v1 (categorias, huespedes, configuracion, 4 roles).
- **Campo `usuario.clave`: NO se guarda la contrasena real.** Firebase Auth gestiona la contrasena;
  en `clave` se guarda un marcador fijo ("gestionada por Firebase Auth") o un hash. Se le explicara
  al profesor en la proxima clase y en el informe tecnico.
- **Entrega: 10 de diciembre de 2026** (ya no el 25 de noviembre). PENDIENTE confirmar el mes.
- La solucion MAUI de la Fase 0 se conserva SOLO como respaldo en git (etiqueta), no se usa.

### 14.2 Requisitos del documento (resumen fiel)
- Arquitectura MVVM estricta: **ninguna logica en el code-behind (.xaml.cs)**. Todo con Data Binding,
  ICommand e INotifyPropertyChanged en los ViewModels. Las animaciones van en Behaviors/Triggers,
  no en el code-behind.
- Carpetas obligatorias: `Models/`, `ViewModels/` (logica de presentacion, validaciones,
  calculadoras de precios, comandos), `Views/` (XAML), `Services/` (Firebase Auth y Realtime Database).
- Firebase Authentication (registro e inicio de sesion por correo y contrasena) y Firebase Realtime
  Database (CRUD en tiempo real) — por REST como en la v1.
- Pantallas:
  - **StartPage**: logo o marca + animaciones de entrada (escala, opacidad o desplazamiento) antes
    de pasar a la autenticacion.
  - **LoginRegisterPage**: login y registro en la MISMA vista, con transicion animada (fade,
    despliegue o rotacion) para alternar, sin recargar la pantalla.
  - **Menu principal estatico** (FlyoutPage, TabbedPage o panel fijo). Recomendado: FlyoutPage.
  - **Mantenimiento** (CRUD completo): Usuarios, Administradores, Hoteles, Habitaciones,
    Tipo de Habitacion (asociacion Hotel-Habitacion), Reservas.
  - **Reportes y respaldo**: consulta e historial de reservas con filtro por hotel, rango de fechas
    o cliente, y exportacion/backup de los registros.
  - Iconos tematicos: ic_hotel, ic_bed, ic_calendar, ic_user, ic_report, etc.
- Nodos de Firebase (base "ReservasHotel"), campos exactos:
  - `usuario`: idusuario (bigint), usuario, nombres, apellidos, correo, clave, is_active (bool, true),
    is_admin (bool, false), fechacreacion (datetime).
  - `administrador`: administrador_id (bigint), nombre, is_active (bool, true).
  - `hotel`: idhotel (bigint), nombre, descripcion, categoria (tinyint), domicilio, localidad,
    provincia, codpostal, telefono, administrador_id (FK administrador).
  - `habitacion`: idhabitacion (bigint), nombre, capacidad (tinyint).
  - `TipoHabitacion`: hotel_id (FK hotel), habitacion_id (FK habitacion), descripcion,
    precio (decimal), numhabitaciones (tinyint). Clave primaria compuesta hotel_id + habitacion_id.
  - `reserva`: idreserva (bigint), fechainicio, fechafin (datetime), precio (decimal),
    ocupacion (tinyint), nombretomador, cantidad (int), cliente_id (FK usuario),
    hotel_id y habitacion_id (FK TipoHabitacion).
- Entregables: codigo fuente; CRUDs funcionales; modulo de reportes y backup; **informe tecnico**
  (portada, capturas de StartPage, Login/Registro animado, Mantenimientos y Reportes, enlace al
  repositorio GitHub con credenciales de prueba).
- Evaluacion (20 %): MVVM 4 % · Firebase 4 % · UI/UX y animaciones 4 % · Mantenimientos 4 % ·
  Navegacion y reportes 4 %.

### 14.3 Reglas de negocio que se conservan (no las pide el documento, pero dan solidez)
- No reservar la misma habitacion/tipo en un hotel con fechas que se crucen si no quedan
  habitaciones libres (`numhabitaciones` del TipoHabitacion).
- `ocupacion` no puede superar la `capacidad` de la habitacion.
- Calculadora de precio: noches x precio del TipoHabitacion x cantidad.
- No eliminar: hotel con tipos de habitacion o reservas; habitacion o TipoHabitacion con reservas;
  administrador asignado a un hotel; un usuario a si mismo.
- Usuario con is_active = false no inicia sesion. Solo is_admin = true entra a Mantenimiento.
- Se descartan de la v1: check-in/check-out, ITBIS, cargo por servicio, configuracion del hotel.

### 14.4 Entorno para el Plan B (ya validado en la seccion 13)
- Visual Studio 2022 17.14 con Xamarin (Xamarin.Android 13.2.2) — NO actualizar ni tocar.
- Compilar con el MSBuild.exe de VS 2022 (`C:\Program Files\Microsoft Visual Studio\2022\Community\MSBuild\Current\Bin\MSBuild.exe`);
  los proyectos Xamarin.Android no compilan con `dotnet build`.
- Xamarin.Android apunta como maximo a Android 13 (API 33). La plataforma android-33 ya esta
  instalada. El emulador `AurumPalace_API34` (Android 14) ejecuta la app sin problema.
- `global.json`: VS 2022 17.14 NO soporta el SDK 10. Si hace falta global.json, fijarlo en
  **9.0.321** (la banda de VS 17.14). Las pruebas xUnit corren con `dotnet test`.
- Crear `ejecutar.ps1` que compile con MSBuild, instale con adb y abra la app en el emulador en un
  solo comando.

### 14.5 Calendario nuevo (PENDIENTE confirmar mes: se asume 10 de diciembre)
- Hay unas 3 semanas. Rehacer la Fase 0 en Xamarin, luego fases cortas con PC4 al cierre de cada una.
- Congelar funciones el 6 de diciembre. Del 7 al 9: informe tecnico, capturas, repositorio en
  GitHub, APK para los telefonos de Matos y ensayo.
