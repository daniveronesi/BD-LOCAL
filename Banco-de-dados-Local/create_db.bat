@echo off
REM Script para criar o banco de dados MeuBancoDeDados.mdf dentro da pasta Data usando LocalDB
SETLOCAL ENABLEDELAYEDEXPANSION

REM Determine script and data folder
SET BASEDIR=%~dp0
SET DATAFOLDER=%BASEDIR%Data
IF NOT EXIST "%DATAFOLDER%" (
    mkdir "%DATAFOLDER%"
)

REM Paths for files
SET MDFPATH=%DATAFOLDER%\MeuBancoDeDados.mdf
SET LOGPATH=%DATAFOLDER%\MeuBancoDeDados_log.ldf

REM Prepare SQL script by replacing placeholders
SET SQLFILE=%BASEDIR%_tmp_create.sql
powershell -Command "(Get-Content -Raw '%BASEDIR%create_db.sql') -replace 'REPLACE_PATH_HERE', '%MDFPATH%' -replace 'REPLACE_PATH_LOG', '%LOGPATH%' | Set-Content -Encoding UTF8 '%SQLFILE%'"

echo Criando banco no caminho: %MDFPATH%
sqlcmd -S "(localdb)\MSSQLLocalDB" -i "%SQLFILE%"

IF EXIST "%SQLFILE%" del "%SQLFILE%"

echo Pronto. Verifique a pasta Data.
pause
