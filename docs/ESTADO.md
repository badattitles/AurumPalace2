# Estado del proyecto — Aurum Palace 2.0 (Sistema de Reservación Hotelera)

> Última actualización: jueves 19 de noviembre de 2026.
> Una sesión nueva empieza leyendo este archivo. Mandan la sección 14 del traspaso y `docs/Reservacion_Hotelera.docx`.

## Cambio de rumbo (19 nov)
El profesor asignó el proyecto "Sistema de Reservación Hotelera" en **Xamarin.Forms** con un modelo de
datos propio (6 nodos). La Fase 0 en MAUI se guardó en git (etiqueta `maui-fase0-respaldo`) y la Fase 0
se rehace en Xamarin.

## Fase actual
**Fase 0 — Base Xamarin: TERMINADA** (jueves 19 nov; PC4 aprobado).
**Fase 1 — Núcleo: EN CURSO** (empieza con PC2, consola de Firebase).

## Plan hasta el 10 de diciembre
| Fechas | Fase | Resultado | Usuario | Estado |
|---|---|---|---|---|
| jue 19 nov | Fase 0 Base Xamarin | Especificación nueva, solución Xamarin, pantalla "Aurum Palace 2.0" en el emulador, ejecutar.ps1, pruebas | PC4 | Hecho |
| jue 19 – sáb 21 nov | Fase 1 Núcleo | Respuestas a preguntas abiertas; 6 modelos; servicios REST de Auth y Database; sesión; navegación; tema, fuentes e iconos | PC2 Firebase, PC3 diseño y datos, PC4 | **En curso** |
| dom 22 – mar 24 nov | Fase 2 Acceso | StartPage animada, LoginRegisterPage con transición, recuperación, roles (is_admin, is_active), menú FlyoutPage | PC4 | Pendiente |
| mié 25 – vie 27 nov | Fase 3 Mantenimientos I | CRUD genérico + Usuarios, Administradores, Hoteles, Habitaciones | PC4 | Pendiente |
| sáb 28 – lun 30 nov | Fase 4 Mantenimientos II | Tipo de Habitación y Reservas: disponibilidad, ocupación, calculadora de precio, con pruebas | PC4 | Pendiente |
| mar 1 – jue 3 dic | Fase 5 Reportes y respaldo | Reporte con filtros (hotel, fechas, cliente), CSV, backup JSON; pantalla Inicio con indicadores; Integrantes | PC4 | Pendiente |
| vie 4 – dom 6 dic | Fase 6 Pulido | Reglas de Firebase por rol, datos demo, revisión de MVVM, pruebas. **Congelar funciones el 6** | PC4, permiso para reglas y datos demo | Pendiente |
| lun 7 – mié 9 dic | Fase 7 Entrega | Informe técnico con capturas, repositorio GitHub, APK para teléfonos, ensayo | PC5 | Pendiente |
| jue 10 dic | Entrega | — | — | — |

- Nunca se recortan (lo que evalúa el documento): login y registro con Firebase, StartPage y
  LoginRegisterPage animadas, menú estático, los 6 CRUD, reglas de reserva y calculadora, reporte con filtros y backup.
- Si hay retraso, se recorta en este orden: restaurar backup → exportar CSV → indicadores de Inicio →
  "Mis reservas" para clientes → recordar correo.

## Fase 0 — detalle
Hecho:
- [x] Etiqueta `maui-fase0-respaldo` y retiro de la solución MAUI (src/, tests/, global.json, .slnx).
- [x] CLAUDE.md reemplazado por la versión Xamarin.
- [x] docs/ESPECIFICACION.md reescrita según el documento del profesor.
- [x] docs/DECISIONES.md (D12–D19) y este plan.

- [x] Solución Xamarin (AurumPalace, AurumPalace.Android, AurumPalace.Tests) compila sin advertencias.
- [x] ejecutar.ps1 compila, instala y abre la app; la pantalla "AURUM PALACE 2.0" (Navy/Oro, Cinzel y Playfair)
      se ve en el emulador (verificado con captura).
- [x] 3 pruebas xUnit en verde (`dotnet test tests/AurumPalace.Tests`).
- [x] Commit "fase-0: base Xamarin segun instrucciones del profesor".

Pendiente:
- [x] PC4: el usuario vio la pantalla en el emulador (aprobado el 19 nov).

Notas:
- La app MAUI vieja (`com.aurumpalace.hotel`) se desinstaló del emulador (con permiso del usuario).
- Zona horaria del emulador: República Dominicana (UTC-4, sin horario de verano). Las fechas de reserva se manejan en hora local.
- El icono y el logo son provisionales; el logo definitivo y los iconos ic_* van en la Fase 1 (PC3).

## Notas para la Fase 6 (pedidas por el usuario el 19 nov)
- Agregar reglas `.validate` basicas en docs/reglas-firebase.json: tipos y rangos de campos (por ejemplo categoria 1-5,
  capacidad 1-10, precio > 0, fechas como texto ISO, is_active/is_admin booleanos). Mostrarlas y publicar solo con aprobacion.
- Informe tecnico: documentar que cualquier usuario con sesion puede leer el nodo `usuario` (incluidos los correos).

## Pendientes abiertos
- Preguntas 1 a 6 respondidas (D21). Confirmar con el profesor la 3 (administrador vs is_admin), la 4 (quién hace
  las reservas) y la 5 (ocupacion/cantidad); si cambia algo, se ajusta.
- Confirmar que la entrega es el 10 de diciembre (el usuario lo dará después).
- PC2 hecho (19 nov). Reglas de docs/reglas-firebase.json publicadas y verificadas (19 nov).
- Integrantes: matrícula de David Matos, profesor, universidad y asignatura exactas (el usuario los dará después).

## Siguiente paso
Fase 1 - hecho: PC2 (proyecto aurumpalace2, Auth correo/contrasena, base us-central1 en modo bloqueado; clave y URL en Secrets.cs).
Fase 1 - hecho: 6 modelos, servicios REST de Auth y Database, sesion, registro de servicios; 27 pruebas en verde.
Fase 1 - reglas publicadas y verificadas por REST (19 nov): (1) sin sesion -> 401; (2) con sesion ReservasHotel.json -> 200 null (vacia); (3) escribir hotel sin ser admin -> 401. El primer intento de publicacion no se habia guardado (la consola seguia en modo bloqueado); el usuario volvio a publicar. Cuentas temporales de prueba borradas.
Fase 1 - PC3 en revision (19 nov): 11 iconos ic_* y 3 opciones de logo (A Corona, B Escudo AP, C Palacio),
vectoriales en el proyecto Android. Pantalla temporal MuestraDisenoPage (App.cs la abre mientras dure el PC3).
Captura: docs/capturas/pc3-muestra-diseno.png. 29 pruebas en verde.
Esperando: que el usuario elija el logo y apruebe los iconos.
Luego: el logo elegido pasa a ser el icono de la app (ic_launcher) y la pantalla de bienvenida vuelve a abrir
primero; PC4 de la Fase 1. La navegacion se hace en la Fase 2 junto con las pantallas.
Las reglas de seguridad se muestran al usuario y se publican solo con su aprobación.
