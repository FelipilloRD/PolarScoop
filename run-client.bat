@echo off
rem Abre el cliente de consola. El servidor debe estar corriendo en otra ventana.
cd /d "%~dp0"
dotnet run --project src\IceCreamShop.ConsoleClient
