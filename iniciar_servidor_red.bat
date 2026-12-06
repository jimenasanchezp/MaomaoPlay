@echo off
chcp 65001 >nul
title Servidor Web Maomao Play - Multi-Red LAN (Puerto 5273)
echo ============================================================================
echo   MAOMAO PLAY GAMING CENTER - SERVIDOR MULTI-RED (SQL SERVER + POSTGRESQL)
echo ============================================================================
echo.
echo Direcciones disponibles para abrir desde OTROS DISPOSITIVOS en la misma red:
for /f "tokens=2 delims=:" %%a in ('ipconfig ^| findstr /c:"IPv4"') do (
    for /f "tokens=* delims= " %%b in ("%%a") do (
        echo   -^> http://%%b:5273
    )
)
echo.
echo Direccion en este servidor:
echo   -^> http://localhost:5273
echo ============================================================================
echo.
cd /d "%~dp0App\MaomaoPlay.Web"
"%~dp0App\MaomaoPlay.Web\bin\Debug\net10.0\MaomaoPlay.Web.exe"
pause
