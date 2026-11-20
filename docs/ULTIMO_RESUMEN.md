# Último resumen — viernes 20 de noviembre de 2026

## Tarea: Fase 2 cerrada y Fase 3 (Mantenimientos I) lista para tu PC4

### Qué cambió
- Fase 2 cerrada (PC4 aprobado). Profesor y cuentas reales anotados en D33, sin contraseñas.
- Menú "Mantenimiento" con 6 mosaicos. Funcionan: Usuarios, Administradores, Hoteles y Habitaciones.
  Tipo de habitación y Reservas dicen "llega en la Fase 4".
- Cada lista tiene buscador (no importan acentos ni mayúsculas), conteo de registros y "+ Agregar".
  Tocar una fila abre su formulario.
- Formularios con GRABAR (nuevo), ACTUALIZAR y ELIMINAR (al editar) y CANCELAR. Los errores salen debajo de cada campo.
- Reglas:
  - No se repiten nombres de hotel, de habitación ni de usuario.
  - Hotel: de 1 a 5 estrellas, teléfono de 7 a 15 dígitos y un administrador activo.
  - Habitación: capacidad de 1 a 10 personas.
  - No se elimina un administrador que tiene hoteles, ni un hotel o una habitación que ya se usan.
  - Tampoco puedes eliminarte, desactivarte ni quitarte el permiso de administrador a ti mismo.
- Usuarios no tiene "+ Agregar": las cuentas nuevas se crean con "Regístrate".
  Eliminar un usuario borra sus datos y ya no podrá entrar. Mejor desactivarlo.
- 139 pruebas en verde, todas con Firebase simulado. NO escribí nada en la base real.

### Cómo probarlo en el emulador (PC4 de la Fase 3)
1. Abre la app y entra con tu cuenta de administrador.
2. Menú (☰) > Mantenimiento.
3. Administradores > "+ Agregar": escribe un nombre y toca GRABAR. Debe decir "Administrador guardado." y volver a la lista.
4. Habitaciones > "+ Agregar": "Doble", capacidad 2, GRABAR. Prueba grabar otra "doble": debe decir que ya existe.
5. Hoteles > "+ Agregar": llena los datos, elige el administrador y las estrellas, GRABAR.
   Prueba un teléfono corto (por ejemplo "123"): debe salir el error debajo.
6. En la lista de Hoteles, escribe parte del nombre en el buscador: debe filtrar.
7. Abre el administrador del paso 3 y toca ELIMINAR: no debe dejarte (tiene un hotel).
8. Usuarios: abre tu cuenta e intenta apagar "Cuenta activa" y ACTUALIZAR: no debe dejarte.
   El botón ELIMINAR no aparece en tu cuenta.
9. Opcional: edita un hotel o una habitación (ACTUALIZAR) y elimina algo que no se use.

### Qué sigue
- Tú: dime qué viste (o el mensaje exacto si algo falla). Los datos que crees quedan en la base real.
- Yo: con tu aprobación cierro el PC4, tomo capturas y sigo con la Fase 4
  (Tipo de habitación, Reservas y "Mis reservas").
