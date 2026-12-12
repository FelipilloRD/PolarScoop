@echo off
setlocal
title PolarScoop
cd /d "%~dp0"

echo ============================================================
echo    POLARSCOOP - Control de Ventas de Helados
echo ============================================================
echo.

echo [1/2] Compilando el proyecto...
dotnet build -v q --nologo >nul 2>&1
if errorlevel 1 (
    echo.
    echo ERROR: no se pudo compilar. Abre una terminal y corre "dotnet build" para ver el detalle.
    pause
    exit /b 1
)
echo       Listo.

set "APP=src\IceCreamShop.Desktop\bin\Debug\net10.0-windows\IceCreamShop.Desktop.exe"
if not exist "%APP%" (
    echo.
    echo ERROR: no se encontro la aplicacion de escritorio en %APP%
    pause
    exit /b 1
)

echo [2/2] Abriendo la aplicacion de escritorio...
echo.
echo ------------------------------------------------------------
echo   Usuario: admin  / cajero        Clave: admin123 / cajero123
echo   La aplicacion inicia el servidor sola.
echo ------------------------------------------------------------
echo.

start "" "%APP%"

echo La ventana ya esta abierta. Al cerrarla, el servidor se apaga solo.
timeout /t 5 /nobreak >nul
goto :eof
