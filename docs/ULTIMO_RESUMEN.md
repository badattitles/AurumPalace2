# Último resumen — viernes 20 de noviembre de 2026

## Tarea: Fase 2 (acceso) — registro listo, esperando tu primer registro real

### Qué cambió
- Bienvenida animada: el logo crece y aparece, el texto sube y al final aparece el botón COMENZAR.
- Login y registro en la misma pantalla. Al cambiar de uno a otro, el formulario gira y se desvanece.
- Login: mostrar contraseña, recordar correo y "¿Olvidaste tu contraseña?".
- Registro: usuario, nombres, apellidos, correo, contraseña y confirmación, con mensajes debajo de cada campo.
- El PRIMER usuario que se registre queda como administrador. Los siguientes quedan como clientes.
- Si el registro falla a medias, la app borra la cuenta recién creada (no quedan cuentas sin datos).
- Un usuario desactivado no puede entrar.
- Menú lateral según el rol, Inicio con saludo y Cerrar sesión con confirmación.
  Las secciones de fases futuras muestran "Esta sección llega en la Fase N".
- 83 pruebas en verde, todas con Firebase simulado. NO se creó ninguna cuenta real.
- Capturas: docs/capturas/fase2-bienvenida.png, fase2-login.png, fase2-registro.png, fase2-registro-validacion.png.

### Cómo probarlo en el emulador (tu primer registro real)
1. Abre la app "Aurum Palace" en el emulador (ya está instalada).
2. Espera la animación y toca COMENZAR.
3. Toca "¿No tienes cuenta? Regístrate".
4. Llena tus datos reales: usuario, nombres, apellidos, correo y una contraseña de al menos 8 caracteres (dos veces).
5. Toca REGISTRARME. Debe abrirse el menú con tu nombre y el rol "Administrador".
6. Abre el menú (☰): verás Inicio, Mantenimiento, Reportes, Respaldo, Integrantes y Cerrar sesión.
7. Toca "Cerrar sesión", confirma y vuelve a entrar con tu correo y contraseña.

### Qué sigue
- Tú: haz el registro y dime qué viste (o el mensaje de error, si sale alguno).
- Yo: después reviso que tu registro quedó bien en la base y cerramos el PC4 de la Fase 2.
