@echo off
setlocal
title PolarScoop
cd /d "%~dp0"

echo ============================================================
echo    POLARSCOOP - Control de Ventas de Helados
echo ============================================================
echo.

echo [1/3] Cerrando instancias anteriores...
taskkill /f /im IceCreamShop.Desktop.exe >nul 2>&1
taskkill /f /im IceCreamShop.Api.exe >nul 2>&1
powershell -NoProfile -Command "Get-CimInstance Win32_Process | Where-Object { $_.Name -eq 'dotnet.exe' -and $_.CommandLine -match 'IceCreamShop' } | ForEach-Object { Stop-Process -Id $_.ProcessId -Force }" >nul 2>&1
echo       Listo.

echo.
echo [2/3] Compilando el proyecto...
dotnet build --nologo -v m
if errorlevel 1 (
    echo.
    echo ERROR: no se pudo compilar. El mensaje de arriba dice que archivo falla.
    pause
    exit /b 1
)

set "APP=src\IceCreamShop.Desktop\bin\Debug\net10.0-windows\IceCreamShop.Desktop.exe"
if not exist "%APP%" (
    echo.
    echo ERROR: no se encontro la aplicacion de escritorio en %APP%
    pause
    exit /b 1
)

echo.
echo [3/3] Abriendo la aplicacion de escritorio...
echo.
echo ------------------------------------------------------------
echo   Usuario: admin  /  cajero       Clave: admin123 / cajero123
echo   La aplicacion inicia el servidor sola.
echo ------------------------------------------------------------
echo.

start "" "%APP%"

echo La ventana ya esta abierta. Al cerrarla, el servidor se apaga solo.
ping -n 6 127.0.0.1 >nul
goto :eof
