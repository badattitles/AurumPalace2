# Último resumen — viernes 20 de noviembre de 2026

## Tarea: cierre del PC3 y preparación del PC4 de la Fase 1

### Qué cambió
- El logo A "Corona" está en la pantalla de bienvenida y es el icono de la app (fondo azul, corona dorada).
- Iconos con tus 3 ajustes: Habitaciones = ic_bed, Tipo de habitación = ic_door, ic_settings = Mantenimiento,
  y uno nuevo, ic_group, para Integrantes.
- Quité la pantalla de muestra. La app vuelve a abrir en la bienvenida, que ahora dice "Fase 1 · Núcleo listo".
- 43 pruebas en verde. Una nueva comprueba que existen el logo, el icono de la app y los 12 iconos.
- Documentación (sin cambiar código por esto):
  - Entrega confirmada: 10 de diciembre de 2026.
  - Integrantes y teléfono de prueba de Matos (Android 13).
  - D28: `usuario.clave` guarda siempre "gestionada por Firebase Auth".
  - D29: las reservas las crean clientes y administradores (reemplaza D21 punto 4).
  - El plan se ajustó: Fase 4 gana un día para "Mis reservas" y la Fase 6 pasa de 3 a 2 días.

### Impacto de D29 en el plan
- Unos 1 a 1,5 días: "Mis reservas" (1 día) y las reglas de reserva para clientes (medio día).
- La entrega no se mueve. Sale del margen de la Fase 6.
- Si el cliente puede modificar o cancelar: medio día más.

### Cómo probarlo en el emulador (PC4 de la Fase 1)
1. Abre el emulador AurumPalace_API34 desde Visual Studio (Administrador de dispositivos).
2. En PowerShell, dentro de C:\Proyectos\AurumPalace2, ejecuta `.\ejecutar.ps1`.
3. Revisa la bienvenida: corona dorada arriba, estrellas, "AURUM PALACE 2.0", lema y "Fase 1 · Núcleo listo".
4. Sal al escritorio del emulador y busca la app "Aurum Palace": el icono debe ser la corona sobre fondo azul.

### Qué sigue
- Tú: dime si el PC4 de la Fase 1 está aprobado.
- Yo: tomo las capturas de la Fase 1 para el informe y empiezo la Fase 2 (bienvenida animada, login y registro, menú).
