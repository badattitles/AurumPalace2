# Último resumen (8 dic 2026) — Cierre de la Fase 5 y plan de entrega

## Qué cambió
- **Fase 5 terminada:** PC4 aprobado por el usuario hoy en el emulador (Reportes sin cierres tras más de 10 cambios
  del filtro de fechas y de hotel; Respaldo crea el JSON; la cuenta del profesor no ve Mantenimiento, Reportes ni
  Respaldo).
- **Integrantes con datos oficiales:** "Universidad Organización & Método (O&M)", "Programación de Dispositivos
  Móviles [506146]", sección "0707". La prueba se actualizó; 227 pruebas en verde y la app compila.
- **Fase 6 cancelada:** funciones congeladas. Las reglas de Firebase no se tocan; el pulido queda como mejora futura.
- **Plan de entrega (D38):** .rar con el código + Secrets.cs (solo en el .rar) + JSON exportado de Firebase.
  `Entrega/` agregado al `.gitignore`.
- Fechas nuevas: el portal cierra hoy 8 dic a las 11:59 p.m. (un solo envío); evaluación presencial el 9 dic.

## Cómo probarlo
1. Abre la app en el emulador e inicia sesión.
2. Menú > **Integrantes**.
3. Debe decir: Universidad Organización & Método (O&M); Programación de Dispositivos Móviles [506146]; sección 0707.

## Qué sigue
1. Claude prepara `Entrega\AurumPalace2\` (código limpio + Secrets.cs) y comprueba que compila sola.
2. El usuario pone en `Entrega\` el JSON exportado de Firebase y el PDF del informe.
3. Claude crea el .rar cuando el usuario lo pida; el usuario lo sube al portal con la hoja de presentación en PDF.
4. El usuario pasa el repositorio de GitHub a público.
