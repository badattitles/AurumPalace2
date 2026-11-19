# Decisiones — Aurum Palace 2.0

> Cada decisión: fecha, qué se decidió y por qué. Cambiar el stack requiere una entrada nueva aprobada.

## D1 — Abandonar Xamarin.Forms (18 nov 2026)
- Xamarin.Forms no tiene soporte desde el 1 de mayo de 2024.
- Visual Studio 2026 ya no abre proyectos Xamarin; solo VS 2022 17.14.

## D2 — Stack: .NET 10 (LTS) + .NET MAUI 10 (18 nov 2026; confirmada 19 nov)
- C#, XAML, MVVM con CommunityToolkit.Mvvm y CommunityToolkit.Maui, Shell, inyección de dependencias.
- Firebase Authentication + Realtime Database por API REST con HttpClient (sin SDK).
- Solo Android (`net10.0-android`). Pruebas con xUnit.
- MAUI 10 tiene soporte hasta el 11 de mayo de 2027.

## D3 — Descartar .NET 11 / MAUI 11 (18 nov 2026)
- Salió el 10 de noviembre de 2026 (soporte hasta mayo de 2028): demasiado nuevo, las librerías aún se ajustan.

## D4 — Arquitectura (18 nov 2026)
- `src/AurumPalace.Core` (lógica testeable, sin MAUI) + `src/AurumPalace.App` (MAUI) + `tests/AurumPalace.Core.Tests` + `docs/` + `referencia-v1/` (solo lectura).

## D5 — IDE (18 nov 2026)
- Visual Studio 2026 Community con la carga ".NET Multi-platform App UI development". Claude Code en la terminal.

## D6 — Fijar el SDK 10.0.404 con global.json (19 nov 2026)
- VS 2026 (18.12) trae por defecto el SDK 11.0.100 y la carga MAUI de .NET 11 no está instalada.
- `global.json` en la raíz: `{ "sdk": { "version": "10.0.404", "rollForward": "latestFeature" } }`. No borrarlo.

## D7 — Emulador Android 14 (API 34) (19 nov 2026)
- AVD `AurumPalace_API34` (Pixel 6, Google APIs, x86_64). Sirve tanto para MAUI 10 como para el Plan B.

## D8 — Plan B sigue disponible (19 nov 2026)
- PC0 pendiente. Si el profesor exige Xamarin.Forms: VS 2022 17.14 (no desinstalar ni actualizar), sección 8 del traspaso.

## D9 — Calendario comprimido (19 nov 2026)
- El arranque se retrasó un día: la Fase 0 se hace el jueves 19. Se comprimen las fases 1 y 2; se respeta la lista de recortes.

## D10 — Git solo local por ahora (19 nov 2026)
- Sin repositorio remoto. `user.name` / `user.email` se configuran solo en este repositorio (sin `--global`).

## D11 — referencia-v1/ fuera de git (19 nov 2026)
- La v1 trae su ApiKey y URL de Firebase escritas en el código. Para no versionar claves, `referencia-v1/` va en `.gitignore`.
- Sigue en el disco como referencia de solo lectura.
