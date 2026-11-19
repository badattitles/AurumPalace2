# CLAUDE.md — Aurum Palace 2.0

## Usuario y comunicación
- El usuario es estudiante y NO programa. Tú escribes todo el código, las pruebas y la documentación.
- Responde en español, con frases cortas. Si usas un término técnico, explícalo en una línea.
- Nunca le pidas que edite código. Pídele solo lo de "Puntos de control".
- Al cerrar cada tarea dile: qué cambió, cómo probarlo en el emulador (pasos numerados) y qué sigue.
- Entrega el 25 de noviembre de 2026. Prioriza lo que la sección 5 de docs/TRASPASO_AurumPalace2.md marca como "nunca se recorta".

## Qué construimos
App Android para gestionar un hotel de lujo. Especificación: docs/ESPECIFICACION.md
(se escribe en la Fase 0 a partir de referencia-v1/ y de la sección 2 del traspaso).
referencia-v1/ es solo lectura: inspírate, no copies.

## Stack (no cambiar sin una decisión aprobada en docs/DECISIONES.md)
- .NET 10 + .NET MAUI 10, C#, XAML. Solo Android: net10.0-android.
- MVVM con CommunityToolkit.Mvvm ([ObservableProperty], [RelayCommand]) y CommunityToolkit.Maui.
- Navegación con Shell. Inyección de dependencias en MauiProgram.cs.
- Firebase Authentication + Realtime Database por API REST con HttpClient (sin SDK).
- Pruebas: xUnit sobre AurumPalace.Core.

## Estructura
- src/AurumPalace.Core: Modelos, Reglas, Calculos, Validaciones, Servicios (Firebase REST), interfaces. Sin MAUI.
- src/AurumPalace.App: Views, ViewModels, Resources/Styles (Colors.xaml, Styles.xaml), Fonts, Images, MauiProgram.cs.
- tests/AurumPalace.Core.Tests: xUnit.
- docs/: TRASPASO_AurumPalace2.md, ESPECIFICACION.md, ESTADO.md, DECISIONES.md, GUIA-ESTUDIO.md.

## Comandos
- Compilar: dotnet build src/AurumPalace.App -f net10.0-android
- Ejecutar: dotnet build src/AurumPalace.App -t:Run -f net10.0-android
- Pruebas: dotnet test
- Dispositivos conectados: adb devices

## Reglas de código
- Toda regla de negocio o cálculo vive en Core y tiene al menos una prueba. Los ViewModels solo orquestan.
- Colores, tamaños y textos de marca solo en Resources/Styles. Ningún color escrito en C# ni en una vista.
- Cada pantalla = Page.xaml + Page.xaml.cs (solo InitializeComponent y animaciones) + ViewModel.
- La sesión vive en ISesionService inyectado; nada de estáticos globales.
- Errores de Firebase traducidos a mensajes claros en español.
- Dominio en español (Habitacion, Reservacion); sufijos técnicos estándar (ViewModel, Service, Page).
- Comentarios /// en español en clases públicas, explicando el porqué: sirven para la exposición.
- Documenta por clase y método, nunca por número de línea.

## Secretos
- ApiKey y DatabaseUrl de Firebase en src/AurumPalace.App/Secrets.cs, listado en .gitignore; plantilla en Secrets.example.cs.
- Nunca pidas, muestres ni guardes contraseñas. Nunca hagas commit de Secrets.cs.

## Ciclo de cada tarea
1. Lee docs/ESTADO.md para saber la fase y el siguiente paso.
2. Escribe un plan corto (archivos y resultado visible). Ejecútalo sin esperar, salvo que toque un punto de control.
3. Implementa en pasos pequeños; compila tras cada paso; corre dotnet test.
4. Si algo falla, diagnostica y corrige tú (hasta 3 intentos con hipótesis distintas); después explica el bloqueo en lenguaje simple.
5. Commit en español: "fase-N: qué se hizo".
6. Actualiza docs/ESTADO.md (hecho / pendiente / siguiente) y anota las decisiones en docs/DECISIONES.md.

## Puntos de control: detente y pide al usuario
PC0 requisitos del curso · PC1 entorno · PC2 consola de Firebase · PC3 aprobación de diseño y datos
· PC4 prueba al cierre de cada fase · PC5 entrega.
También antes de: borrar archivos, cambiar el stack, publicar reglas de Firebase o cargar datos demo en la base real.

## Terminado (por fase)
Compila sin errores, dotnet test en verde, el usuario probó el flujo en el emulador,
ESTADO.md al día y commit hecho.

## Entorno
- SDK: usar .NET SDK 10.0.404, fijado por global.json en la raíz. No borrar global.json (sin él, dotnet usa el SDK 11.0.100 y falla).
- Android SDK: C:\Program Files (x86)\Android\android-sdk
- JDK: C:\Program Files (x86)\Android\openjdk\jdk-17.0.14 (JAVA_HOME vacío; java fuera del PATH)
- adb: "C:\Program Files (x86)\Android\android-sdk\platform-tools\adb.exe" (fuera del PATH)
- Si dotnet build no encuentra el SDK de Android o el JDK, pasar -p:AndroidSdkDirectory=... y -p:JavaSdkDirectory=... con las rutas de arriba.
- Emulador: AVD AurumPalace_API34 (Pixel 6, Android 14, API 34). Lo abre el usuario desde Visual Studio.
- Trabajar SOLO dentro de C:\Proyectos\AurumPalace2. No leer ni tocar otras carpetas del equipo.
