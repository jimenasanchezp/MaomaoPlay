@echo off
chcp 65001 >nul
echo ============================================================================
echo   CARGADOR AUTOMATICO DE BASE DE DATOS POSTGRESQL 18 - MAOMAO PLAY
echo ============================================================================
echo.
set /p PGPASS="Ingresa la contrasena que pusiste al usuario 'postgres' al instalar PostgreSQL: "
set PGPASSWORD=%PGPASS%
set PGCLIENTENCODING=UTF8

echo.
echo [1/2] Creando base de datos 'maomaoplaydb' en PostgreSQL 18...
"C:\Program Files\PostgreSQL\18\bin\psql.exe" -h localhost -p 5432 -U postgres -d postgres -c "CREATE DATABASE maomaoplaydb;"

echo.
echo [2/2] Cargando las 22 tablas y datos desde maomao_postgresql_v2.sql...
"C:\Program Files\PostgreSQL\18\bin\psql.exe" -h localhost -p 5432 -U postgres -d maomaoplaydb -f "%~dp0maomao_postgresql_v2.sql"

echo.
echo ============================================================================
echo   PROCESO TERMINADO. Si viste la tabla con las 22 tablas al final,
echo   recuerda poner esa misma contrasena en appsettings.json en PostgreSQL.
echo ============================================================================
pause
