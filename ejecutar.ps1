# ejecutar.ps1 - Aurum Palace 2.0
# Compila la app con el MSBuild de Visual Studio 2022, la instala con adb y la abre en el emulador.
# Uso (desde la carpeta del proyecto, con el emulador ya abierto):
#   .\ejecutar.ps1
#   .\ejecutar.ps1 -Configuracion Release
# Si Windows bloquea el script:  powershell -ExecutionPolicy Bypass -File .\ejecutar.ps1

param(
    [ValidateSet("Debug", "Release")]
    [string]$Configuracion = "Debug"
)

$ErrorActionPreference = "Stop"

$raiz      = $PSScriptRoot
$msbuild   = "C:\Program Files\Microsoft Visual Studio\2022\Community\MSBuild\Current\Bin\MSBuild.exe"
$sdkAndroid = "C:\Program Files (x86)\Android\android-sdk"
$jdk       = "C:\Program Files (x86)\Android\openjdk\jdk-17.0.14"
$adb       = Join-Path $sdkAndroid "platform-tools\adb.exe"
$proyecto  = Join-Path $raiz "src\AurumPalace.Android\AurumPalace.Android.csproj"
$paquete   = "com.aurumpalace.reservas"
$actividad = "$paquete/$paquete.MainActivity"
$apk       = Join-Path $raiz "src\AurumPalace.Android\bin\$Configuracion\$paquete-Signed.apk"

function Show-Paso([string]$texto) {
    Write-Host ""
    Write-Host "==> $texto" -ForegroundColor Yellow
}

function Stop-ConError([string]$texto) {
    Write-Host ""
    Write-Host "ERROR: $texto" -ForegroundColor Red
    exit 1
}

# 1. Herramientas
Show-Paso "Revisando herramientas"
if (-not (Test-Path $msbuild)) { Stop-ConError "No encuentro MSBuild de Visual Studio 2022 en: $msbuild" }
if (-not (Test-Path $adb))     { Stop-ConError "No encuentro adb en: $adb" }
if (-not (Test-Path $jdk))     { Stop-ConError "No encuentro el JDK en: $jdk" }

# 2. Emulador o telefono conectado
Show-Paso "Buscando el emulador"
$lineas = & $adb devices
$dispositivos = @($lineas | Where-Object { $_ -match "^\S+\s+device$" } | ForEach-Object { ($_ -split "\s+")[0] })
if ($dispositivos.Count -eq 0) {
    Stop-ConError "No hay emulador abierto. Abre AurumPalace_API34 desde Visual Studio (Administrador de dispositivos) y vuelve a ejecutar."
}
$dispositivo = $dispositivos[0]
Write-Host "Dispositivo: $dispositivo"

# 3. Compilar y firmar el APK
Show-Paso "Compilando ($Configuracion). La primera vez tarda varios minutos..."
& $msbuild $proyecto /restore /t:SignAndroidPackage /p:Configuration=$Configuracion `
    "/p:AndroidSdkDirectory=$sdkAndroid" "/p:JavaSdkDirectory=$jdk" /v:minimal /nologo
if ($LASTEXITCODE -ne 0) { Stop-ConError "La compilacion fallo. Revisa los mensajes de arriba." }
if (-not (Test-Path $apk)) { Stop-ConError "No se genero el APK esperado: $apk" }

# 4. Instalar
Show-Paso "Instalando en $dispositivo"
& $adb -s $dispositivo install -r $apk
if ($LASTEXITCODE -ne 0) { Stop-ConError "No se pudo instalar el APK." }

# 5. Abrir la app
Show-Paso "Abriendo Aurum Palace"
& $adb -s $dispositivo shell am start -n $actividad
if ($LASTEXITCODE -ne 0) { Stop-ConError "No se pudo abrir la app." }

Write-Host ""
Write-Host "Listo. Mira el emulador." -ForegroundColor Green
