@echo off
setlocal
title PolarScoop - Consola
cd /d "%~dp0"

echo ============================================================
echo    POLARSCOOP - Version de consola
echo ============================================================
echo.

echo [1/3] Compilando el proyecto...
dotnet build -v q --nologo >nul 2>&1
if errorlevel 1 (
    echo.
    echo ERROR: no se pudo compilar. Abre una terminal y corre "dotnet build" para ver el detalle.
    pause
    exit /b 1
)
echo       Listo.

echo [2/3] Iniciando el servidor...
start "IceCreamShop API" /min dotnet run --project src\IceCreamShop.Api --no-build

set /a tries=0
:wait
powershell -NoProfile -Command "try { $c=New-Object Net.Sockets.TcpClient; $c.Connect('127.0.0.1',5199); $c.Close(); exit 0 } catch { exit 1 }" >nul 2>&1
if %errorlevel%==0 goto ready
set /a tries+=1
if %tries% GEQ 40 goto fail
timeout /t 1 /nobreak >nul
goto wait

:ready
echo       Servidor listo en http://localhost:5199
echo [3/3] Abriendo la caja...
echo.
echo ------------------------------------------------------------
echo   Usuario: admin  / cajero        Clave: admin123 / cajero123
echo ------------------------------------------------------------
echo.
dotnet run --project src\IceCreamShop.ConsoleClient --no-build

echo.
echo Cerrando el servidor...
taskkill /FI "WINDOWTITLE eq IceCreamShop API*" /T /F >nul 2>&1
taskkill /IM IceCreamShop.Api.exe /F >nul 2>&1
timeout /t 3 /nobreak >nul
goto :eof

:fail
echo.
echo ERROR: el servidor no respondio en 40 segundos.
echo Revisa que SQL Server LocalDB este activo:  sqllocaldb start MSSQLLocalDB
taskkill /FI "WINDOWTITLE eq IceCreamShop API*" /T /F >nul 2>&1
pause
exit /b 1
