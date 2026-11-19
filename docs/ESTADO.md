# Estado del proyecto — Aurum Palace 2.0 (Sistema de Reservación Hotelera)

> Última actualización: jueves 19 de noviembre de 2026.
> Una sesión nueva empieza leyendo este archivo. Mandan la sección 14 del traspaso y `docs/Reservacion_Hotelera.docx`.

## Cambio de rumbo (19 nov)
El profesor asignó el proyecto "Sistema de Reservación Hotelera" en **Xamarin.Forms** con un modelo de
datos propio (6 nodos). La Fase 0 en MAUI se guardó en git (etiqueta `maui-fase0-respaldo`) y la Fase 0
se rehace en Xamarin.

## Fase actual
**Fase 0 — Base Xamarin: EN CURSO** (jueves 19 nov). Falta el PC4 (el usuario ve la pantalla).

## Plan hasta el 10 de diciembre
| Fechas | Fase | Resultado | Usuario | Estado |
|---|---|---|---|---|
| jue 19 nov | Fase 0 Base Xamarin | Especificación nueva, solución Xamarin, pantalla "Aurum Palace 2.0" en el emulador, ejecutar.ps1, pruebas | PC4 | **En curso** |
| vie 20 – sáb 21 nov | Fase 1 Núcleo | Respuestas a preguntas abiertas; 6 modelos; servicios REST de Auth y Database; sesión; navegación; tema, fuentes e iconos | PC2 Firebase, PC3 diseño y datos, PC4 | Pendiente |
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
- [ ] PC4: el usuario ve la pantalla en el emulador.

Notas:
- En el emulador sigue instalada la app MAUI vieja (`com.aurumpalace.hotel`, también se llama "Aurum Palace").
  La nueva es `com.aurumpalace.reservas` (icono de corona dorada). Se puede desinstalar la vieja con permiso del usuario.
- El icono y el logo son provisionales; el logo definitivo y los iconos ic_* van en la Fase 1 (PC3).

## Pendientes abiertos
- Preguntas abiertas de la sección 9 de ESPECIFICACION.md (uid vs idusuario, ids, administrador vs is_admin,
  reservas de clientes, ocupacion/cantidad, primer administrador).
- Confirmar que la entrega es el 10 de diciembre.
- PC2: crear el proyecto de Firebase (base "ReservasHotel"); todavía no existe.
- Integrantes: matrícula de David Matos, profesor, universidad y asignatura exactas.

## Siguiente paso
Cerrar la Fase 0 (PC4) y empezar la Fase 1 con PC2 (consola de Firebase, guiado clic por clic).
