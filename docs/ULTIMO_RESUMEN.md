# Último resumen (20 nov 2026) — Fase 5, corrección del PC4

## Qué cambió
- **Corregido:** Reportes se cerraba al desactivar "Filtrar por fechas" (y al cambiar de hotel después de no
  encontrar nada). Causa: la lista pasaba de vacía a llena agregando filas una por una, y la CollectionView de
  Android (con su "vista de lista vacía") fallaba en ese cambio. Ahora la lista se reemplaza entera de una vez y el
  mensaje de lista vacía es una etiqueta propia (D37).
- **Mismo arreglo** en todas las listas de Mantenimiento y en "Mis reservas" (tenían el mismo patrón con el buscador).
- **Mensajes nuevos:** "No hay reservas en esas fechas.", "No hay reservas con esos filtros.", "Todavía no hay
  reservas." y, en los mantenimientos, "Nada coincide con «...»." al buscar.
- **Fase 6 (nota 7):** al pulsar ENTRAR o REGISTRARME, ocultar el teclado y mostrar el error encima del botón.
- 227 pruebas en verde, todas simuladas.

## Cómo probarlo
1. Entra como administrador > Menú > **Reportes**.
2. Activa "Filtrar por fechas" (el mes actual no tiene reservas): debe decir "No hay reservas en esas fechas.".
3. Desactívalo: vuelven las reservas y la app NO se cierra. Repite 3 o 4 veces.
4. Elige un hotel sin reservas y luego "Todos los hoteles": tampoco se cierra.
5. Mantenimiento > Hoteles: busca "zzz" (dice "Nada coincide con «zzz».") y borra la búsqueda: vuelven todos.
6. Sigue con los pasos del PC4 de la Fase 5 (CSV, Respaldo, Integrantes, cuenta del profesor).

## Qué sigue
Terminar el PC4 de la Fase 5 y decidir "Restaurar respaldo" (a: no hacerlo, recomendado; b: sin tocar usuarios).
Luego Fase 6.
