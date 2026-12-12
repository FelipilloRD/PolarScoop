@echo off
rem Levanta el servidor REST. La primera vez crea la base y siembra los datos.
cd /d "%~dp0"
dotnet run --project src\IceCreamShop.Api
