# Último resumen (20 nov 2026) — Fase 5

## Qué cambió
- **Inicio:** 3 números en tarjetas: hoteles activos, reservas vigentes y llegadas de hoy. El cliente ve solo los suyos.
- **Reportes** (administrador): filtros por hotel, fechas de estadía (interruptor) y cliente; lista de reservas;
  totales (reservas, noches, monto RD$); botón "Exportar CSV" que guarda el archivo y abre Compartir.
- **Respaldo** (administrador): "Crear respaldo" descarga toda la base (solo lee) y guarda
  ReservasHotel_aaaammdd_hhmm.json en la carpeta privada de la app; muestra cuántos registros tiene cada nodo;
  "Compartir" lo envía. Avisa que lleva los correos. Nunca entra al repositorio (.gitignore).
- **Integrantes:** proyecto, universidad y asignatura ("Pendiente de confirmar"), sección 707, profesor,
  integrantes y tecnologías.
- **Error corregido:** sin internet la app se cerraba; ahora muestra "No hay conexión a internet".
- **Restaurar respaldo: no implementado.** Escribiría en la base real; espera la decisión del usuario.
- 220 pruebas en verde, todas simuladas. Nada escrito en la base real.

## Cómo probarlo (PC4)
0. El emulador debe tener internet (hoy a las 6:26 p.m. lo perdió). Si no conecta: cierra el emulador y ábrelo
   de nuevo desde Device Manager con "Cold Boot Now".
1. Entra como administrador. En **Inicio** deben salir los 3 números.
2. Menú > **Reportes**: debe salir la lista y los totales. Cambia el hotel, activa "Filtrar por fechas" y
   escribe parte del nombre de un cliente: la lista y los totales cambian al momento.
3. Toca **Exportar CSV**: se abre Compartir. Envíatelo a ti (correo o Drive) y ábrelo en Excel.
4. Menú > **Respaldo** > **Crear respaldo**: debe salir el nombre del archivo y cuántos registros hay por nodo.
   Toca **Compartir** y envíatelo a un lugar privado.
5. Menú > **Integrantes**: revisa los datos.
6. Entra con la cuenta del profesor: Inicio muestra "Tus reservas vigentes" y el menú no tiene Reportes ni Respaldo.
7. Opcional: activa el modo avión del emulador y abre una lista: debe decir "No hay conexión" sin cerrarse.

## Qué sigue
El usuario decide sobre "Restaurar respaldo" (a: no hacerlo, recomendado; b: hacerlo sin tocar usuarios).
Luego Fase 6: pulido, reglas `.validate`, sesión guardada (D32) y las notas de pulido.
