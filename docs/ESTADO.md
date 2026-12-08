# Estado del proyecto — Aurum Palace 2.0 (Sistema de Reservación Hotelera)

> Última actualización: martes 8 de diciembre de 2026.
> Una sesión nueva empieza leyendo este archivo. Mandan la sección 14 del traspaso y `docs/Reservacion_Hotelera.docx`.

## Cambio de rumbo (19 nov)
El profesor asignó el proyecto "Sistema de Reservación Hotelera" en **Xamarin.Forms** con un modelo de
datos propio (6 nodos). La Fase 0 en MAUI se guardó en git (etiqueta `maui-fase0-respaldo`) y la Fase 0
se rehace en Xamarin.

## Fase actual
**Fase 0 — Base Xamarin: TERMINADA** (jueves 19 nov; PC4 aprobado).
**Fase 1 — Núcleo: TERMINADA** (viernes 20 nov; PC4 aprobado).
**Fase 2 — Acceso: TERMINADA** (viernes 20 nov; PC4 aprobado).
**Fase 3 — Mantenimientos I: TERMINADA** (vie 20 nov; PC4 aprobado).
**Fase 4 — Mantenimientos II: TERMINADA** (vie 20 nov; PC4 aprobado).
**Fase 5 — Reportes y respaldo: TERMINADA** (mar 8 dic; PC4 aprobado).
**Fase 6 — Pulido: CANCELADA** (8 dic). No se tocan las reglas de Firebase; sus notas quedan como mejoras futuras.
**Fase 7 — Entrega: EN CURSO** (8 dic). Funciones congeladas (D38).

## Fechas de entrega (ADELANTADAS, 8 dic)
- **Portal: cierra hoy martes 8 de diciembre a las 11:59 p.m. Permite UN SOLO envío.**
- **Evaluación presencial: miércoles 9 de diciembre.**
- El portal pide: (1) código fuente + JSON del proyecto comprimidos en WinRAR (.rar); (2) hoja de presentación en PDF.
  El informe técnico con portada lo preparó el usuario aparte (PDF). Formato del .rar: D38.
- La fecha del 10 de diciembre (D14) queda reemplazada.

## Plan original (historial; las fechas de abajo ya no aplican)
Ajustado el 20 nov por D29 (reservas de clientes): Fase 4 gana 1 día y Fase 6 pierde 1.

| Fechas | Fase | Resultado | Usuario | Estado |
|---|---|---|---|---|
| jue 19 nov | Fase 0 Base Xamarin | Especificación nueva, solución Xamarin, pantalla "Aurum Palace 2.0" en el emulador, ejecutar.ps1, pruebas | PC4 | Hecho |
| jue 19 – sáb 21 nov | Fase 1 Núcleo | Respuestas a preguntas abiertas; 6 modelos; servicios REST de Auth y Database; sesión; tema, fuentes, logo e iconos | PC2, PC3, PC4 | Hecho |
| dom 22 – mar 24 nov | Fase 2 Acceso | StartPage animada, LoginRegisterPage con transición, recuperación, roles (is_admin, is_active), menú FlyoutPage, navegación | PC4 | Hecho |
| mié 25 – vie 27 nov | Fase 3 Mantenimientos I | CRUD genérico + Usuarios, Administradores, Hoteles, Habitaciones | PC4 | Hecho (adelantada) |
| sáb 28 nov – mar 1 dic | Fase 4 Mantenimientos II | Tipo de Habitación y Reservas: disponibilidad, ocupación, calculadora de precio, con pruebas. **"Mis reservas" para clientes** (D29) | PC4 | Hecho (adelantada) |
| mié 2 – vie 4 dic | Fase 5 Reportes y respaldo | Reporte con filtros (hotel, fechas, cliente), CSV, backup JSON; pantalla Inicio con indicadores; Integrantes | PC4 | Hecho (PC4 aprobado el 8 dic) |
| sáb 5 – dom 6 dic | Fase 6 Pulido | Reglas de Firebase por rol (incluye `reserva` de clientes, D29), `.validate`, datos demo, revisión de MVVM, pruebas. **Congelar funciones el 6** | PC4, permiso para reglas y datos demo | **Cancelada** (8 dic) |
| lun 7 – mar 8 dic | Fase 7 Entrega | Informe técnico (hecho por el usuario), .rar con código + JSON, hoja de presentación, repositorio GitHub público | PC5 | En curso |
| ~~jue 10 dic~~ mar 8 dic 11:59 p.m. | Entrega en el portal (un solo envío); evaluación presencial el mié 9 | — | — | — |

- Nunca se recortan (lo que evalúa el documento y lo confirmado por el profesor): login y registro con Firebase,
  StartPage y LoginRegisterPage animadas, menú estático, los 6 CRUD, reglas de reserva y calculadora,
  reporte con filtros y backup, **"Mis reservas" para clientes**.
- Si hay retraso, se recorta en este orden: restaurar backup → exportar CSV → indicadores de Inicio →
  sesión guardada al reabrir (D32).

### Impacto de D29 (reservas de clientes), estimado el 20 nov
- Pantalla "Mis reservas": lista filtrada por `cliente_id` y alta de reserva con el cliente fijo; reutiliza el
  formulario y las reglas de Reservas. Unos **1 día**.
- (a) Reglas del nodo `reserva`: un cliente solo escribe reservas con su propio `cliente_id`
  (comparando con `usuario/<uid>/idusuario`). Propuesta + verificación por REST: **medio día**.
  **Checkpoint: se prepara en la Fase 6 y NO se publica sin aprobación.**
- Total: **1 a 1,5 días**. La entrega no se mueve: sale del margen de la Fase 6 (pasa de 3 a 2 días) y de la
  lista de recortes (queda un recorte menos de reserva).
- Decidido (20 nov): el cliente solo crea y consulta; modificar y cancelar es solo del administrador. No hay medio día extra.

## Fase 1 — detalle
Hecho:
- [x] PC2: proyecto Firebase aurumpalace2, Auth correo/contraseña, base us-central1; clave y URL en Secrets.cs.
- [x] 6 modelos, servicios REST de Auth y Database, sesión, registro de servicios.
- [x] Reglas publicadas y verificadas por REST (19 nov): sin sesión → 401; con sesión ReservasHotel.json → 200;
      escribir hotel sin ser admin → 401. Cuentas temporales de prueba borradas.
- [x] PC3 (20 nov): logo A "Corona" confirmado con Matos; iconos aprobados con 3 ajustes (D26).
- [x] Logo en la bienvenida e icono de la app (adaptable en Android 8+). 12 iconos ic_* (nuevo ic_group).
- [x] Pantalla temporal de muestra retirada. 43 pruebas en verde.
- [x] Captura del PC3 para el informe: docs/capturas/pc3-muestra-diseno.png (muestra el reparto viejo de
      ic_bed/ic_door y "Ajustes"; la tabla correcta está en ESPECIFICACION.md, sección 6).

Pendiente:
- [x] PC4 (20 nov): el usuario vio la bienvenida y el icono en el emulador.
- [x] Capturas de la Fase 1: docs/capturas/fase1-bienvenida.png y docs/capturas/fase1-icono-app.png (20 nov).

Notas:
- La app MAUI vieja (`com.aurumpalace.hotel`) se desinstaló del emulador.
- Zona horaria del emulador: República Dominicana (UTC-4). Las fechas de reserva se manejan en hora local.
- Teléfono de prueba de David Matos: Android 13 (API 33). Coincide con el máximo del proyecto.
- Logos B y C borrados con permiso del usuario (20 nov); quedan en el historial de git.

## Fase 2 — detalle (vie 20 nov)
Hecho:
- [x] StartPage animada con Behavior (logo crece y aparece; texto sube; luego aparece COMENZAR).
- [x] LoginRegisterPage: login y registro en la misma vista; transición con DataTrigger + TriggerAction (giro en Y y fundido).
      Mostrar contraseña, recordar correo (Preferences), "¿Olvidaste tu contraseña?" (correo de Firebase).
- [x] Validaciones (ValidadorAcceso) con mensajes debajo de cada campo.
- [x] AccesoService: registro en dos pasos con "deshacer" (D30); primer usuario = administrador; is_active = false no entra.
- [x] Menú FlyoutPage por rol (admin: Mantenimiento, Reportes, Respaldo; cliente: Mis reservas), Inicio con saludo,
      Integrantes, Cerrar sesión con confirmación. Secciones futuras abren una pantalla provisional (D31).
- [x] 83 pruebas en verde, TODAS con Firebase simulado (AuthFalso, BaseDatosFalsa). Ninguna cuenta real creada.
- [x] Revisado en el emulador SIN registrar a nadie: bienvenida, login, registro y errores de validación.
      Capturas: docs/capturas/fase2-bienvenida.png, fase2-login.png, fase2-registro.png, fase2-registro-validacion.png.

- [x] PC4 (20 nov) probado por el usuario en el emulador:
      administrador (el usuario): is_admin true, idusuario 1, menú de administrador;
      cliente de prueba para el profesor: is_admin false, idusuario 2, menú de cliente (Inicio, Mis reservas, Integrantes, Cerrar sesión);
      contraseña incorrecta en ambas: "Correo o contraseña incorrectos.".
- [x] Cuentas reales: 2 (ver D33). Las credenciales van en el informe técnico (Fase 7), nunca en el repo.

## Fase 3 — Mantenimientos I (desde vie 20 nov)
Reglas del usuario para esta fase:
- NO escribir datos en la base real (hoteles, habitaciones, etc.). Las pruebas automáticas van con Firebase simulado.
- Las pruebas contra la base real las hace el usuario en el emulador en el PC4.
- Commit y git push al cerrar cada punto de control.

Hecho (vie 20 nov):
- [x] CRUD genérico: ListaMantenimientoViewModel (buscador sin acentos, conteo, + Agregar, tocar para editar) y
      FormularioMantenimientoViewModel (GRABAR / ACTUALIZAR / ELIMINAR con confirmación / CANCELAR, errores por campo,
      aviso de éxito). Una sola ListaMantenimientoPage para todos y la barra BotonesFormulario reutilizable (D34).
- [x] Menú de Mantenimiento con 6 mosaicos. Usuarios, Administradores, Hoteles y Habitaciones funcionan;
      Tipo de habitación y Reservas muestran "llega en la Fase 4".
- [x] Reglas: ValidadorMantenimientos (unicidad de nombres, categoría 1-5, capacidad 1-10, teléfono 7-15 dígitos,
      código postal opcional de 5 dígitos, administrador activo; no desactivarse ni quitarse is_admin a sí mismo) y
      ReglasEliminacion (admin con hoteles, hotel o habitación con tipos/reservas, usuario propio o con reservas).
- [x] Corregido antes de que fallara: Firebase devuelve un ARREGLO cuando las claves son 1, 2, 3...; JsonFirebase.LeerNodo acepta las dos formas (D34).
- [x] 139 pruebas en verde, todas con Firebase simulado. NO se escribió nada en la base real.
- [x] App instalada en el emulador; abre sin errores. Las pantallas de Mantenimiento no se revisaron por dentro: hace falta iniciar sesión (lo hace el usuario).

Pendiente:
- [x] PC4 (20 nov) aprobado por el usuario: crear administrador, habitación y hotel; habitación repetida, teléfono "123", buscador; eliminar administrador con hotel bloqueado; desactivarse a sí mismo bloqueado.
- [x] Datos creados por el usuario en la base real (Jaime Jorge, Aurum Palace Punta Cana...) se quedan como datos de demostración.
- [x] Capturas: docs/capturas/fase3-mantenimiento.png y fase3-lista-hoteles.png. Faltan el formulario de hotel y las listas de Habitaciones y Administradores (la sesión se cerró al tomarlas; se toman en el PC4 de la Fase 4). La lista de Usuarios no se captura para el repo porque muestra los correos de acceso.


## Fase 4 — Mantenimientos II (desde vie 20 nov)
Hecho:
- [x] Tipo de habitación: hotel + habitación en Picker (clave compuesta; no se cambian al editar), precio por noche
      (acepta "4500.50" o "4500,50"), cantidad 1-255. No se repite el par ni se pisa uno existente. No se elimina con reservas.
- [x] Reservas (administrador): lista de todas (la más reciente primero, con estado Próxima / En curso / Terminada),
      crear, editar y eliminar. El formulario muestra en vivo noches, habitaciones libres y el precio calculado.
- [x] "Mis reservas" (cliente, D29): solo sus reservas; puede crear (a su nombre, sin elegir cliente); no edita ni elimina.
- [x] ReglasReserva: noches, cruce de fechas (el día de salida queda libre), disponibilidad, ocupación ≤ capacidad,
      calculadora (noches × precio × habitaciones, 2 decimales), entrada no en el pasado. Se valida con las reservas
      recién leídas y el precio se recalcula con el precio vigente al grabar.
- [x] 182 pruebas en verde, todas con Firebase simulado. Nada escrito en la base real.
- [x] App instalada en el emulador; abre sin errores.

- [x] **Regla de Firebase para "Mis reservas"** (D29, CAMBIO 9): publicada por el usuario el 20 nov a las 4:51 p.m.
      tras 4 simulaciones (D35). docs/reglas-firebase.json actualizado con lo publicado. El profesor creó la reserva #2.
- [x] PC4 aprobado (20 nov): tipo repetido y eliminar tipo con reservas, bloqueados; recuadro de precio y
      disponibilidad OK; "No quedan habitaciones" OK; editar fechas recalcula (4 noches = RD$ 18,000). El usuario
      borró las reservas de prueba #2 a #5.
- [x] Calendario y Picker con tema propio (pedido para el inicio de la Fase 5): fondo Marfil, números oscuros,
      cabecera y selección en Oro, botones Navy. Solo recursos Android (styles.xml, colors.xml).

Pendiente:
- [ ] Capturas pendientes de la Fase 3 y de la Fase 4 (se toman cuando el usuario deje la sesión abierta).

## Fase 5 — Reportes y respaldo (desde vie 20 nov)
Hecho (D36):
- [x] Inicio: 3 indicadores (hoteles activos, reservas vigentes, llegadas de hoy); el cliente ve solo los suyos.
- [x] Reportes (administrador): filtros por hotel, rango de fechas (interruptor) y cliente; lista y totales
      (reservas, noches, monto RD$); "Exportar CSV" guarda Reporte_aaaammdd_hhmm.csv y abre Compartir.
- [x] Respaldo (administrador): "Crear respaldo" lee los 6 nodos y guarda ReservasHotel_aaaammdd_hhmm.json en la
      carpeta privada de la app (/data/user/0/com.aurumpalace.reservas/files/Respaldos/); muestra cuántos registros
      trae cada nodo; "Compartir" lo envía. Aviso en pantalla: lleva los correos. .gitignore bloquea esos archivos.
- [x] Integrantes: proyecto, universidad y asignatura ("Pendiente de confirmar" hasta el 8 dic), sección, profesor,
      integrantes con matrícula y tecnologías.
- [x] Corregido: sin internet la app se cerraba (excepción de Android no atrapada). Ahora muestra "No hay conexión".
- [x] Corregido en el PC4 (D37): Reportes se cerraba al desactivar "Filtrar por fechas" (CollectionView con
      EmptyView rellenada fila por fila). Mismo arreglo en todas las listas de mantenimiento y "Mis reservas".
      Si el filtro no encuentra nada, dice "No hay reservas en esas fechas.".
- [x] 227 pruebas en verde (Firebase y archivos simulados). Nada escrito en la base real.

- [x] **PC4 aprobado por el usuario (mar 8 dic) en el emulador:** Reportes sin cierres (filtro de fechas activado y
      desactivado más de 10 veces, cambio de hotel); Respaldo crea el JSON; la cuenta del profesor no ve
      Mantenimiento, Reportes ni Respaldo.
- [x] Integrantes con los datos oficiales (8 dic): "Universidad Organización & Método (O&M)",
      "Programación de Dispositivos Móviles [506146]", sección "0707". Prueba actualizada; 227 pruebas en verde.

No implementado (funciones congeladas el 8 dic, D38):
- Restaurar respaldo: no se hace. La especificación permite recortarlo; se explica en el informe como mejora futura.

Informe:
- El informe técnico con portada (y sus capturas) lo preparó el usuario aparte, en PDF (8 dic).

## Mejoras futuras (antes "Notas para la Fase 6"; la Fase 6 se canceló el 8 dic)
Nada de esta sección se hizo. Las reglas de Firebase publicadas quedan como están (las del 20 nov, D35).
- Reglas `.validate` básicas: tipos y rangos (categoria 1-5, capacidad 1-10, precio > 0, fechas ISO,
  is_active/is_admin booleanos). Mostrarlas y publicar solo con aprobación.
- Informe técnico: documentar que cualquier usuario con sesión puede leer el nodo `usuario` (incluidos los correos)
  y las reservas de otros; y justificar el marcador de `usuario.clave` (D28).
- Informe técnico (D35): los ids se reutilizan tras borrar (mayor + 1); un cliente que escriba directo a Firebase
  podría poner precio o cantidad falsos (las reglas no lo validan; la app sí).
- Evaluar si exigir la verificación del correo al registrarse (Firebase no la verifica). **Decidir con el usuario** (D33).
- Pulido visual pedido en el PC4 de la Fase 3: (1) botones - / + del Stepper de estrellas sin estilo (grises): darles el estilo de la app; (2) el Picker muestra "CANCEL" en inglés (texto de Android; revisar en un teléfono en español); (3) desactivar el corrector ortográfico en Descripción del hotel.
- Pulido visual pedido al aprobar el calendario y el Picker (20 nov): (4) el año "2026" de la cabecera del calendario sale
  oro claro sobre oro (casi invisible) y se puede tocar (cambia de año): darle color Navy; (5) el título del Picker
  ("Elige el hotel") sale gris claro: oscurecerlo un poco; (6) CANCEL / OK en inglés en el calendario y el Picker
  (texto de Android): se revisa junto con la nota (2).
- Pulido pedido en el PC4 de la Fase 5: (7) al pulsar ENTRAR o REGISTRARME, ocultar el teclado y mostrar el mensaje
  de error encima del botón (hoy queda al final de la pantalla y el teclado lo tapa).
- Restaurar desde un respaldo (ver D36).
- Sesión guardada al reabrir la app (D32).

## Pendientes abiertos
- Con el profesor: D21 punto 3 (administrador vs is_admin) y punto 5 (ocupacion/cantidad).
- Integrantes: Oliver Tejeda 24-SISN-1-042; David Matos 23-EIST-1-062. Profesor: Daniel Germán C. Elvin.
  Universidad Organización & Método (O&M); Programación de Dispositivos Móviles [506146]; sección 0707.

## Siguiente paso
Fase 7 (entrega, D38):
1. Carpeta `Entrega\` (fuera de git): `Entrega\AurumPalace2\` con el código de HEAD (git archive) + `Secrets.cs`,
   compilada aparte para comprobar que funciona sola y sin bin/obj.
2. El usuario agrega a `Entrega\` el JSON exportado de Firebase y el PDF del informe.
3. Claude crea el .rar solo cuando el usuario lo pida. El usuario lo sube al portal (un solo envío, antes de las
   11:59 p.m. del 8 dic) junto con la hoja de presentación en PDF.
4. El usuario pasa el repositorio de GitHub a público (no lleva Secrets.cs).
Repositorio: https://github.com/badattitles/AurumPalace2 (rama main y etiqueta maui-fase0-respaldo).
