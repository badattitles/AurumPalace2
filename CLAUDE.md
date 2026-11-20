# CLAUDE.md — Aurum Palace 2.0 (Sistema de Reservacion Hotelera)

## Usuario y comunicacion
- El usuario es estudiante y NO programa. Tu escribes todo el codigo, las pruebas y la documentacion.
- Responde en espanol, con frases cortas. Si usas un termino tecnico, explicalo en una linea.
- Nunca le pidas que edite codigo. Pidele solo lo de "Puntos de control".
- Al cerrar cada tarea dile: que cambio, como probarlo en el emulador (pasos numerados) y que sigue.
- Entrega el 10 de diciembre de 2026. Manda la seccion 14 de docs/TRASPASO_AurumPalace2.md y el
  documento docs/Reservacion_Hotelera.docx sobre cualquier otra instruccion.

## Que construimos
App Android "Sistema de Reservacion Hotelera" (multihotel) segun docs/Reservacion_Hotelera.docx.
Especificacion: docs/ESPECIFICACION.md. referencia-v1/ es solo lectura: inspirate, no copies.

## Stack (no cambiar sin una decision aprobada en docs/DECISIONES.md)
- Xamarin.Forms 5.0 + Xamarin.Essentials, C#, XAML. Solo Android (iOS fuera).
- Proyecto compartido .NET Standard 2.0 + proyecto Xamarin.Android (maximo API 33).
- MVVM estricto: CommunityToolkit.Mvvm ([ObservableProperty], [RelayCommand]) o INotifyPropertyChanged
  e ICommand propios. Data Binding en todo.
- Firebase Authentication + Realtime Database por API REST con HttpClient (sin SDK).
- Pruebas: xUnit con dotnet test sobre la logica (modelos, validaciones, calculos, reglas).

## Estructura (obligatoria por el documento)
- Proyecto compartido con las carpetas: Models/, ViewModels/, Views/, Services/
  (mas Behaviors/ o Views/Behaviors/ para animaciones, Resources/ para estilos).
- Proyecto Android: recursos, iconos (ic_hotel, ic_bed, ic_calendar, ic_user, ic_report...).
- tests/: xUnit.
- docs/: TRASPASO_AurumPalace2.md, Reservacion_Hotelera.docx, ESPECIFICACION.md, ESTADO.md,
  DECISIONES.md, GUIA-ESTUDIO.md.

## Comandos
- Compilar y ejecutar en el emulador: .\ejecutar.ps1
- MSBuild de VS 2022: C:\Program Files\Microsoft Visual Studio\2022\Community\MSBuild\Current\Bin\MSBuild.exe
- Pruebas: dotnet test tests/...
- adb: C:\Program Files (x86)\Android\android-sdk\platform-tools\adb.exe

## Reglas de codigo
- NINGUNA logica en el code-behind: cada .xaml.cs solo contiene InitializeComponent.
  Animaciones con Behaviors, Triggers o TriggerActions; navegacion y eventos por comandos.
- Toda regla de negocio o calculo vive en clases testeables y tiene al menos una prueba.
- Colores, tamanos y textos de marca solo en recursos/estilos. Ningun color escrito en C# ni en una vista.
- Modelos con los nombres y campos EXACTOS del documento (usuario, administrador, hotel, habitacion,
  TipoHabitacion, reserva). Si hace falta un campo extra (por ejemplo el uid de Firebase), detente,
  explicalo y pide aprobacion; luego anotalo en DECISIONES.md.
- usuario.clave nunca guarda la contrasena real (marcador o hash; ver seccion 14).
- La sesion vive en un servicio inyectado o unico; nada de variables estaticas globales sueltas.
- Errores de Firebase traducidos a mensajes claros en espanol.
- Comentarios /// en espanol en clases publicas, explicando el porque: sirven para la exposicion.
- Documenta por clase y metodo, nunca por numero de linea.

## Secretos
- ApiKey y DatabaseUrl de Firebase en un Secrets.cs listado en .gitignore; plantilla Secrets.example.cs.
- Nunca pidas, muestres ni guardes contrasenas. Nunca hagas commit de Secrets.cs.

## Entorno
- Equipo GBH-0580. Trabaja SOLO dentro de C:\Proyectos\AurumPalace2.
- VS 2022 17.14 con Xamarin: no actualizar ni reparar. Lo que necesite administrador, pideselo al usuario.
- Si usas global.json, fijalo en 9.0.321 (VS 2022 17.14 no soporta el SDK 10).
- Rutas: Android SDK C:\Program Files (x86)\Android\android-sdk ; JDK C:\Program Files (x86)\Android\openjdk\jdk-17.0.14.
- Emulador AurumPalace_API34 (Android 14). Si adb no ve dispositivos, detente y pide que lo abran.
- En el emulador solo navegas y miras. No pulses botones que envien, graben o borren algo (incluido 'Olvidaste tu contrasena') sin permiso del usuario.

## Ciclo de cada tarea
1. Lee docs/ESTADO.md para saber la fase y el siguiente paso.
2. Escribe un plan corto (archivos y resultado visible). Ejecutalo sin esperar, salvo que toque un punto de control.
3. Implementa en pasos pequenos; compila tras cada paso; corre las pruebas.
4. Si algo falla, diagnostica y corrige tu (hasta 3 intentos con hipotesis distintas); despues explica el bloqueo en lenguaje simple.
5. Commit en espanol: "fase-N: que se hizo".
6. Actualiza docs/ESTADO.md (hecho / pendiente / siguiente) y anota las decisiones en docs/DECISIONES.md.
7. Escribe el resumen final de la tarea (que cambio, como probarlo, que sigue) tambien en
   docs/ULTIMO_RESUMEN.md, reemplazando el anterior.

## Puntos de control: detente y pide al usuario
PC2 consola de Firebase · PC3 aprobacion de diseno y datos · PC4 prueba al cierre de cada fase · PC5 entrega.
Tambien antes de: borrar archivos, cambiar el stack, agregar campos al modelo, publicar reglas de Firebase
o cargar datos demo en la base real.

## Terminado (por fase)
Compila sin errores, pruebas en verde, el usuario probo el flujo en el emulador, ESTADO.md al dia y commit hecho.
