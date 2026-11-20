# Último resumen — viernes 20 de noviembre de 2026

## Tarea: Fase 3 cerrada y Fase 4 (Tipo de habitación, Reservas, Mis reservas) lista para tu PC4

### Qué cambió
- Fase 3 cerrada. Capturas: docs/capturas/fase3-mantenimiento.png y fase3-lista-hoteles.png.
  Faltan el formulario de hotel y las listas de Habitaciones y Administradores (se cerró la sesión al tomarlas).
- Tus 3 notas de pulido quedan anotadas para la Fase 6: botones del Stepper, "CANCEL" del Picker y el corrector en Descripción.
- Tipo de habitación: qué habitaciones tiene cada hotel, su precio por noche (en RD$) y cuántas hay.
- Reservas (administrador): crear, editar y eliminar.
  El formulario muestra en vivo las noches, cuántas habitaciones quedan libres y el precio calculado.
- Mis reservas (cliente): ve solo sus reservas y puede hacer una nueva a su nombre. No puede cambiarlas ni borrarlas.
- Reglas:
  - No se vende más de lo que queda en esas fechas. El día de salida queda libre para otra entrada.
  - Las personas por habitación no pasan de la capacidad.
  - La entrada no puede ser en el pasado.
  - Precio = noches × precio × habitaciones.
- 182 pruebas en verde, todas con Firebase simulado. NO escribí nada en la base real.

### Importante: regla de Firebase para "Mis reservas" (NO publicada)
Hoy Firebase solo deja grabar reservas al administrador.
Si el cliente intenta reservar, verá "No tienes permiso para esta operación.".
La regla propuesta está en docs/reglas-firebase-propuesta-d29.json. Agrega una sola cosa:
un usuario activo puede CREAR una reserva nueva solo con su propio cliente_id; no puede cambiarla ni borrarla.
Tú decides si la publico ahora (para probar el cliente en este PC4) o en la Fase 6.

### Cómo probarlo en el emulador (PC4 de la Fase 4), con tu cuenta de administrador
1. Mantenimiento > Tipo de habitación > "+ Agregar": elige hotel y habitación, precio 4500 y 5 habitaciones. GRABAR.
2. Intenta crear otra vez el mismo par hotel + habitación: debe decir que ya existe.
3. Mantenimiento > Reservas > "+ Agregar": elige hotel, tipo y fechas. Mira el recuadro azul: noches, precio y habitaciones libres.
4. Elige el cliente (Daniel Germán) y GRABAR. Debe decir "Reserva guardada.".
5. Haz otra reserva con las mismas fechas y más habitaciones de las que quedan: debe decir cuántas quedan.
6. Abre la reserva desde la lista, cambia la salida y ACTUALIZAR: el precio cambia.
7. Mantenimiento > Tipo de habitación: intenta eliminar el tipo que tiene reservas. No debe dejarte.
8. Opcional, con la cuenta del profesor: "Mis reservas" muestra solo sus reservas.
   Hacer una nueva solo funcionará si publicamos la regla.

### Qué sigue
- Tú: dime qué viste y si publico la regla de "Mis reservas" ahora o en la Fase 6.
- Yo: con tu aprobación cierro el PC4, tomo capturas y sigo con la Fase 5 (reportes, respaldo, indicadores e Integrantes).
