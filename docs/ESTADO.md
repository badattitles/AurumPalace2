# Estado del proyecto — Aurum Palace 2.0

> Última actualización: jueves 19 de noviembre de 2026.
> Una sesión nueva empieza leyendo este archivo.

## Fase actual
**Fase 0 — Estructura inicial: TERMINADA** (jueves 19 nov).
**Fase 1 — Núcleo: SIGUIENTE** (jueves 19 nov, empieza con PC2 y PC3).

## Plan de 7 días (ajustado al calendario real)
Las fases 1 y 2 se comprimen para recuperar el día perdido.

| Día | Fecha | Fase | Resultado | Usuario | Estado |
|---|---|---|---|---|---|
| 1 | mié 18 nov | Entorno | Instalación y verificación del equipo | PC1 | Hecho |
| 2 | jue 19 nov | Fase 0 + Fase 1 Núcleo | Especificación, app vacía en el emulador; tema, fuentes, Shell, servicios HTTP y Firebase, sesión | PC0, PC2 Firebase, PC3 diseño | **En curso** |
| 3 | vie 20 nov | Fase 2 Acceso (+ resto de Fase 1) | Entrada, login, registro, recuperación, perfiles y roles | PC4 | Pendiente |
| 4 | sáb 21 nov | Fase 3 Mantenimientos | CRUD genérico + Categorías, Habitaciones, Huéspedes, Usuarios | PC4 | Pendiente |
| 5 | dom 22 nov | Fase 4 Reservaciones | Reglas, cálculo, check-in y check-out, con pruebas | PC4 | Pendiente |
| 6 | lun 23 nov | Fase 5 + Fase 6 | Panel, reporte, configuración, integrantes, datos demo; pruebas, revisión, reglas de Firebase por rol | PC4 | Pendiente |
| 7 | mar 24 nov | Fase 7 Entrega | APK firmado, guía de estudio, video de respaldo, ensayo | PC5 | Pendiente |
| — | mié 25 nov | Entrega | — | — | — |

- Congelar funciones el lunes 23 por la noche.
- Si hay retraso, se recorta en este orden: compartir reporte → animaciones → mejores huéspedes → ingresos por categoría.
- Nunca se recortan: login y roles, los 5 CRUD, las reglas de reserva, check-in/out, el panel básico.

## Fase 0 — detalle
Hecho:
- [x] CLAUDE.md (con sección Entorno) y global.json (SDK 10.0.404).
- [x] Entorno confirmado (Claude Code, Git, .NET 10.0.404, cargas MAUI/Android, adb con emulador).
- [x] v1 descomprimida en referencia-v1/ y docs/ESPECIFICACION.md escrita.
- [x] docs/ESTADO.md y docs/DECISIONES.md.

Pendiente:
- [x] Solución creada (Core, App, Tests), compila sin advertencias, 1 prueba en verde y se ve "Aurum Palace 2.0" en el emulador.
- [x] git inicializado y commit "fase-0: estructura inicial".
- [x] PC4 de la Fase 0: el usuario vio la pantalla en el emulador (aprobado el 19 nov).

## Pendientes abiertos (no bloquean la Fase 0)
- PC0: Matos pregunta al profesor si acepta .NET MAUI (si exige Xamarin → Plan B, traspaso sección 8).
- Datos de Integrantes: matrícula de David Matos, profesor, universidad y asignatura exactas.
- PC2: crear el proyecto de Firebase (no existe todavía).

## Siguiente paso
Fase 1 Núcleo: empieza con PC2 (consola de Firebase, guiado clic por clic) y PC3 (aprobar nombre, colores, pantallas).

## Notas para la Fase 1
- La pantalla de arranque (splash) y el ícono aún muestran el logo ".NET" de la plantilla: reemplazar por el logo del hotel.
- Colors.xaml y Styles.xaml todavía tienen los colores de la plantilla además de Navy/Oro/Marfil: rehacer el tema completo.
- Falta agregar CommunityToolkit.Maui y las fuentes Cinzel/Playfair.
