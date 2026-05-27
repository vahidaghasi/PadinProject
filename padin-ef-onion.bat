@echo off
setlocal EnableExtensions EnableDelayedExpansion

REM ==========================================================
REM Padin Onion EF Core Helper - Dynamic Module Version
REM ----------------------------------------------------------
REM Put this file in the project root, beside module folders and WebHost.
REM
REM Works with projects like:
REM   Root\OrganizationManagement\src\2.Infra\Data\Sql.Commands\*.csproj
REM   Root\OrganizationManagement\src\3.Endpoints\API\*.csproj
REM   Root\WebHost\WebHost.csproj
REM
REM Examples:
REM   padin-ef-onion-dynamic.bat modules
REM   padin-ef-onion-dynamic.bat add OrganizationManagement Init
REM   padin-ef-onion-dynamic.bat update OrganizationManagement
REM   padin-ef-onion-dynamic.bat update all
REM   padin-ef-onion-dynamic.bat restore all
REM   padin-ef-onion-dynamic.bat list OrganizationManagement
REM   padin-ef-onion-dynamic.bat remove OrganizationManagement
REM   padin-ef-onion-dynamic.bat script OrganizationManagement organization.sql
REM ==========================================================

REM ===== Change these only if needed =========================
set "CONFIGURATION=Debug"

REM false = use each module API project as startup project.
REM true  = use WebHost / Padin.WebHost as startup project for all modules.
REM For your SamplePadinProjects both can work, but false is usually safer
REM because each module API project has its own design-time dependencies.
set "USE_WEBHOST_AS_STARTUP=false"

REM Best practice: restore before EF commands so project.assets.json exists.
set "RESTORE_BEFORE_EF=true"

REM Default EF migrations folder inside the Sql.Commands project.
REM You can override it before running:
REM   set MIGRATIONS_DIR=Migrations\Postgres
set "DEFAULT_MIGRATIONS_DIR=Migrations"

REM Keep empty for normal build.
REM Set to --no-build only when the projects are already built and restored.
set "NO_BUILD_ARG="
REM set "NO_BUILD_ARG=--no-build"

REM Add --verbose if you need detailed EF output.
set "VERBOSE_ARG="
REM set "VERBOSE_ARG=--verbose"

REM Optional restore flags. Keep empty normally.
set "RESTORE_EXTRA_ARGS="
REM Example:
REM set "RESTORE_EXTRA_ARGS=--no-cache"
REM ==========================================================

set "SCRIPT_DIR=%~dp0"
for %%I in ("%SCRIPT_DIR%.") do set "ONION_ROOT=%%~fI"

pushd "%ONION_ROOT%" >nul

call :ResolveWebHost

set "ACTION=%~1"
set "MODULE_ARG=%~2"
set "VALUE_ARG=%~3"

if "%ACTION%"=="" goto :Usage

if /I "%ACTION%"=="help" goto :Usage
if /I "%ACTION%"=="-h" goto :Usage
if /I "%ACTION%"=="--help" goto :Usage
if /I "%ACTION%"=="modules" goto :Modules

if /I "%ACTION%"=="restore" goto :RestoreCommand

call :CheckDotnetEf
if errorlevel 1 goto :Fail

if /I "%ACTION%"=="add" goto :AddMigration
if /I "%ACTION%"=="update" goto :UpdateDatabase
if /I "%ACTION%"=="list" goto :ListMigrations
if /I "%ACTION%"=="remove" goto :RemoveMigration
if /I "%ACTION%"=="script" goto :ScriptMigration

echo.
echo ERROR: Unknown action "%ACTION%".
goto :Usage


:RestoreCommand
if "%MODULE_ARG%"=="" goto :Usage

if /I "%MODULE_ARG%"=="all" (
    call :ForEachModule RestoreOne
    if errorlevel 1 goto :Fail
    echo.
    echo All detected modules restored successfully.
    goto :Success
)

call :RestoreOne "%MODULE_ARG%"
if errorlevel 1 goto :Fail
goto :Success


:AddMigration
if "%MODULE_ARG%"=="" goto :Usage

if /I "%MODULE_ARG%"=="all" (
    echo.
    echo ERROR: "add all" is blocked intentionally.
    echo Add migrations module by module with a meaningful migration name.
    echo Example:
    echo   %~nx0 add OrganizationManagement Init
    goto :Fail
)

if "%VALUE_ARG%"=="" (
    echo.
    echo ERROR: Migration name is required.
    echo Example:
    echo   %~nx0 add OrganizationManagement Init
    goto :Fail
)

call :ConfigureModule "%MODULE_ARG%"
if errorlevel 1 goto :Fail
call :ValidateModule
if errorlevel 1 goto :Fail
call :MaybeRestoreProjects
if errorlevel 1 goto :Fail

echo.
echo ==========================================================
echo Adding EF Core migration
echo Module:       %DISPLAY_NAME%
echo DbContext:    %DB_CONTEXT%
echo Migration:    %VALUE_ARG%
echo Output Dir:   %MIGRATIONS_DIR%
echo Startup:      %STARTUP_PROJECT%
echo Target:       %TARGET_PROJECT%
echo ==========================================================

dotnet ef migrations add "%VALUE_ARG%" ^
  --project "%TARGET_PROJECT%" ^
  --startup-project "%STARTUP_PROJECT%" ^
  --context "%DB_CONTEXT%" ^
  --configuration "%CONFIGURATION%" ^
  --output-dir "%MIGRATIONS_DIR%" ^
  %NO_BUILD_ARG% ^
  %VERBOSE_ARG%

if errorlevel 1 (
    echo.
    echo ERROR: Migration add failed for %DISPLAY_NAME%.
    goto :Fail
)

echo.
echo Migration added successfully for %DISPLAY_NAME%.
goto :Success


:UpdateDatabase
if "%MODULE_ARG%"=="" goto :Usage

if /I "%MODULE_ARG%"=="all" (
    if not "%VALUE_ARG%"=="" (
        echo.
        echo ERROR: Target migration with "update all" is blocked intentionally.
        echo Update all should move each module database to its latest migration.
        goto :Fail
    )

    call :ForEachModule UpdateOne
    if errorlevel 1 goto :Fail
    echo.
    echo All detected module databases updated successfully.
    goto :Success
)

call :UpdateOne "%MODULE_ARG%" "%VALUE_ARG%"
if errorlevel 1 goto :Fail
goto :Success


:ListMigrations
if "%MODULE_ARG%"=="" goto :Usage

if /I "%MODULE_ARG%"=="all" (
    call :ForEachModule ListOne
    if errorlevel 1 goto :Fail
    goto :Success
)

call :ListOne "%MODULE_ARG%"
if errorlevel 1 goto :Fail
goto :Success


:RemoveMigration
if "%MODULE_ARG%"=="" goto :Usage

if /I "%MODULE_ARG%"=="all" (
    echo.
    echo ERROR: "remove all" is blocked intentionally.
    echo Remove migrations module by module after checking the generated files.
    goto :Fail
)

call :ConfigureModule "%MODULE_ARG%"
if errorlevel 1 goto :Fail
call :ValidateModule
if errorlevel 1 goto :Fail
call :MaybeRestoreProjects
if errorlevel 1 goto :Fail

echo.
echo ==========================================================
echo Removing last migration
echo Module:    %DISPLAY_NAME%
echo DbContext: %DB_CONTEXT%
echo ==========================================================
echo WARNING: This removes only the last migration.
echo Press Ctrl+C to cancel, or any key to continue.
pause >nul

dotnet ef migrations remove ^
  --project "%TARGET_PROJECT%" ^
  --startup-project "%STARTUP_PROJECT%" ^
  --context "%DB_CONTEXT%" ^
  --configuration "%CONFIGURATION%" ^
  %NO_BUILD_ARG% ^
  %VERBOSE_ARG%

if errorlevel 1 goto :Fail
goto :Success


:ScriptMigration
if "%MODULE_ARG%"=="" goto :Usage

set "SCRIPT_FILE=%VALUE_ARG%"

call :ConfigureModule "%MODULE_ARG%"
if errorlevel 1 goto :Fail

if "%SCRIPT_FILE%"=="" (
    set "SCRIPT_FILE=%ONION_ROOT%\%CANONICAL_NAME%-migration.sql"
)

call :ValidateModule
if errorlevel 1 goto :Fail
call :MaybeRestoreProjects
if errorlevel 1 goto :Fail

echo.
echo ==========================================================
echo Generating idempotent SQL migration script
echo Module:    %DISPLAY_NAME%
echo DbContext: %DB_CONTEXT%
echo Output:    %SCRIPT_FILE%
echo ==========================================================

dotnet ef migrations script ^
  --idempotent ^
  --output "%SCRIPT_FILE%" ^
  --project "%TARGET_PROJECT%" ^
  --startup-project "%STARTUP_PROJECT%" ^
  --context "%DB_CONTEXT%" ^
  --configuration "%CONFIGURATION%" ^
  %NO_BUILD_ARG% ^
  %VERBOSE_ARG%

if errorlevel 1 (
    echo.
    echo ERROR: SQL script generation failed for %DISPLAY_NAME%.
    goto :Fail
)

echo.
echo SQL script created:
echo %SCRIPT_FILE%
goto :Success


:RestoreOne
call :ConfigureModule "%~1"
if errorlevel 1 exit /b 1
call :ValidateModule
if errorlevel 1 exit /b 1
call :RestoreProjects
exit /b %errorlevel%


:UpdateOne
set "TARGET_MIGRATION=%~2"
call :ConfigureModule "%~1"
if errorlevel 1 exit /b 1
call :ValidateModule
if errorlevel 1 exit /b 1
call :MaybeRestoreProjects
if errorlevel 1 exit /b 1

echo.
echo ==========================================================
echo Updating database
echo Module:       %DISPLAY_NAME%
echo DbContext:    %DB_CONTEXT%
if "%TARGET_MIGRATION%"=="" (
    echo Target:       latest migration
) else (
    echo Target:       %TARGET_MIGRATION%
)
echo Startup:      %STARTUP_PROJECT%
echo Target:       %TARGET_PROJECT%
echo ==========================================================

if "%TARGET_MIGRATION%"=="" (
    dotnet ef database update ^
      --project "%TARGET_PROJECT%" ^
      --startup-project "%STARTUP_PROJECT%" ^
      --context "%DB_CONTEXT%" ^
      --configuration "%CONFIGURATION%" ^
      %NO_BUILD_ARG% ^
      %VERBOSE_ARG%
) else (
    dotnet ef database update "%TARGET_MIGRATION%" ^
      --project "%TARGET_PROJECT%" ^
      --startup-project "%STARTUP_PROJECT%" ^
      --context "%DB_CONTEXT%" ^
      --configuration "%CONFIGURATION%" ^
      %NO_BUILD_ARG% ^
      %VERBOSE_ARG%
)

if errorlevel 1 (
    echo.
    echo ERROR: Database update failed for %DISPLAY_NAME%.
    exit /b 1
)

echo.
echo Database updated successfully for %DISPLAY_NAME%.
exit /b 0


:ListOne
call :ConfigureModule "%~1"
if errorlevel 1 exit /b 1
call :ValidateModule
if errorlevel 1 exit /b 1
call :MaybeRestoreProjects
if errorlevel 1 exit /b 1

echo.
echo ==========================================================
echo Listing migrations
echo Module:    %DISPLAY_NAME%
echo DbContext: %DB_CONTEXT%
echo ==========================================================

dotnet ef migrations list ^
  --project "%TARGET_PROJECT%" ^
  --startup-project "%STARTUP_PROJECT%" ^
  --context "%DB_CONTEXT%" ^
  --configuration "%CONFIGURATION%" ^
  %NO_BUILD_ARG% ^
  %VERBOSE_ARG%

exit /b %errorlevel%


:MaybeRestoreProjects
if /I "%RESTORE_BEFORE_EF%"=="true" (
    call :RestoreProjects
    exit /b %errorlevel%
)
exit /b 0


:RestoreProjects
echo.
echo ==========================================================
echo Restoring NuGet packages
echo Module:  %DISPLAY_NAME%
echo Target:  %TARGET_PROJECT%
echo Startup: %STARTUP_PROJECT%
echo ==========================================================

dotnet restore "%TARGET_PROJECT%" %RESTORE_EXTRA_ARGS%
if errorlevel 1 (
    echo.
    echo ERROR: Restore failed for target project:
    echo %TARGET_PROJECT%
    exit /b 1
)

if /I not "%TARGET_PROJECT%"=="%STARTUP_PROJECT%" (
    dotnet restore "%STARTUP_PROJECT%" %RESTORE_EXTRA_ARGS%
    if errorlevel 1 (
        echo.
        echo ERROR: Restore failed for startup project:
        echo %STARTUP_PROJECT%
        exit /b 1
    )
)

echo Restore completed successfully.
exit /b 0


:ConfigureModule
set "INPUT_MODULE=%~1"
set "CANONICAL_NAME="
set "DISPLAY_NAME="
set "MODULE_DIR="
set "TARGET_PROJECT="
set "MODULE_STARTUP_PROJECT="
set "STARTUP_PROJECT="
set "DB_CONTEXT="
set "MIGRATIONS_DIR=%DEFAULT_MIGRATIONS_DIR%"

if "%INPUT_MODULE%"=="" exit /b 1

call :ResolveModuleDir "%INPUT_MODULE%"
if errorlevel 1 exit /b 1

set "CANONICAL_NAME=%MODULE_DIR_NAME%"
set "DISPLAY_NAME=%MODULE_DIR_NAME%"

call :FindFirstFile "%MODULE_DIR%\src\2.Infra\Data\Sql.Commands" "*.csproj" TARGET_PROJECT
if errorlevel 1 (
    echo.
    echo ERROR: Could not find Sql.Commands project for module "%INPUT_MODULE%".
    echo Expected under:
    echo %MODULE_DIR%\src\2.Infra\Data\Sql.Commands
    exit /b 1
)

call :FindFirstFile "%MODULE_DIR%\src\3.Endpoints\API" "*.csproj" MODULE_STARTUP_PROJECT
if errorlevel 1 (
    echo.
    echo ERROR: Could not find API startup project for module "%INPUT_MODULE%".
    echo Expected under:
    echo %MODULE_DIR%\src\3.Endpoints\API
    exit /b 1
)

call :ResolveDbContext
if errorlevel 1 exit /b 1

if /I "%USE_WEBHOST_AS_STARTUP%"=="true" (
    if "%WEBHOST_PROJECT%"=="" (
        echo.
        echo ERROR: USE_WEBHOST_AS_STARTUP=true but no WebHost project was found.
        echo Expected one of:
        echo   %ONION_ROOT%\WebHost\WebHost.csproj
        echo   %ONION_ROOT%\Padin.WebHost\Padin.WebHost.csproj
        exit /b 1
    )
    set "STARTUP_PROJECT=%WEBHOST_PROJECT%"
) else (
    set "STARTUP_PROJECT=%MODULE_STARTUP_PROJECT%"
)

exit /b 0


:ResolveModuleDir
set "REQUESTED_MODULE=%~1"
set "MODULE_DIR="
set "MODULE_DIR_NAME="

REM Exact folder match first.
if exist "%ONION_ROOT%\%REQUESTED_MODULE%\src\2.Infra\Data\Sql.Commands" (
    set "MODULE_DIR=%ONION_ROOT%\%REQUESTED_MODULE%"
    set "MODULE_DIR_NAME=%REQUESTED_MODULE%"
    exit /b 0
)

REM Friendly aliases: UserManagement -> PadinUserManagement, BaseCatalog -> PadinBaseCatalog.
if exist "%ONION_ROOT%\Padin%REQUESTED_MODULE%\src\2.Infra\Data\Sql.Commands" (
    set "MODULE_DIR=%ONION_ROOT%\Padin%REQUESTED_MODULE%"
    set "MODULE_DIR_NAME=Padin%REQUESTED_MODULE%"
    exit /b 0
)

REM Case-insensitive fallback over root folders.
for /d %%D in ("%ONION_ROOT%\*") do (
    if /I "%%~nxD"=="%REQUESTED_MODULE%" (
        if exist "%%~fD\src\2.Infra\Data\Sql.Commands" (
            set "MODULE_DIR=%%~fD"
            set "MODULE_DIR_NAME=%%~nxD"
            exit /b 0
        )
    )
)

echo.
echo ERROR: Unknown module "%REQUESTED_MODULE%".
echo.
call :PrintDetectedModules
exit /b 1


:ResolveDbContext
set "DB_CONTEXT="

REM Prefer a real *CommandDbContext.cs file and exclude design-time factory files.
for /f "delims=" %%F in ('dir /b /s "%MODULE_DIR%\src\2.Infra\Data\Sql.Commands\*CommandDbContext.cs" 2^>nul ^| findstr /V /I "Factory.cs"') do (
    if not defined DB_CONTEXT (
        for %%N in ("%%~nF") do set "DB_CONTEXT=%%~nN"
    )
)

REM Fallback: inspect C# files for a class name ending with CommandDbContext.
if not defined DB_CONTEXT (
    for /f "usebackq delims=" %%C in (`powershell -NoProfile -ExecutionPolicy Bypass -Command "$root='%MODULE_DIR%\src\2.Infra\Data\Sql.Commands'; $m = Get-ChildItem $root -Recurse -Filter *.cs -ErrorAction SilentlyContinue ^| Select-String -Pattern 'class\s+([A-Za-z_][A-Za-z0-9_]*CommandDbContext)\b' ^| Select-Object -First 1; if($m){ [regex]::Match($m.Line, 'class\s+([A-Za-z_][A-Za-z0-9_]*CommandDbContext)\b').Groups[1].Value }"`) do (
        if not defined DB_CONTEXT set "DB_CONTEXT=%%C"
    )
)

if not defined DB_CONTEXT (
    echo.
    echo ERROR: Could not detect Command DbContext for module "%DISPLAY_NAME%".
    echo Expected a class/file like:
    echo   *CommandDbContext.cs
    echo under:
    echo   %MODULE_DIR%\src\2.Infra\Data\Sql.Commands
    exit /b 1
)

exit /b 0


:ValidateModule
if not exist "%TARGET_PROJECT%" (
    echo.
    echo ERROR: Target project was not found:
    echo %TARGET_PROJECT%
    exit /b 1
)

if not exist "%STARTUP_PROJECT%" (
    echo.
    echo ERROR: Startup project was not found:
    echo %STARTUP_PROJECT%
    echo.
    echo Check USE_WEBHOST_AS_STARTUP or the module path.
    exit /b 1
)

exit /b 0


:ResolveWebHost
set "WEBHOST_PROJECT="

if exist "%ONION_ROOT%\WebHost\WebHost.csproj" (
    set "WEBHOST_PROJECT=%ONION_ROOT%\WebHost\WebHost.csproj"
    exit /b 0
)

if exist "%ONION_ROOT%\Padin.WebHost\Padin.WebHost.csproj" (
    set "WEBHOST_PROJECT=%ONION_ROOT%\Padin.WebHost\Padin.WebHost.csproj"
    exit /b 0
)

REM Generic fallback: first csproj under a folder containing WebHost in the name.
for /d %%D in ("%ONION_ROOT%\*WebHost*") do (
    if not defined WEBHOST_PROJECT (
        for %%P in ("%%~fD\*.csproj") do (
            if exist "%%~fP" set "WEBHOST_PROJECT=%%~fP"
        )
    )
)

exit /b 0


:FindFirstFile
set "%~3="
for %%F in ("%~1\%~2") do (
    if exist "%%~fF" (
        set "%~3=%%~fF"
        exit /b 0
    )
)
exit /b 1


:ForEachModule
set "CALLBACK=%~1"
set "FOUND_MODULE=false"

for /d %%D in ("%ONION_ROOT%\*") do (
    if exist "%%~fD\src\2.Infra\Data\Sql.Commands" (
        if exist "%%~fD\src\3.Endpoints\API" (
            set "FOUND_MODULE=true"
            call :%CALLBACK% "%%~nxD"
            if errorlevel 1 exit /b 1
        )
    )
)

if /I "%FOUND_MODULE%"=="false" (
    echo.
    echo ERROR: No Padin Onion modules were detected under:
    echo %ONION_ROOT%
    exit /b 1
)

exit /b 0


:CheckDotnetEf
dotnet ef --version >nul 2>&1
if errorlevel 1 (
    echo.
    echo ERROR: dotnet-ef is not available.
    echo Install or update it with:
    echo   dotnet tool install --global dotnet-ef
    echo or:
    echo   dotnet tool update --global dotnet-ef
    exit /b 1
)
exit /b 0


:Modules
echo.
echo Detected modules:
call :PrintDetectedModules
echo.
if not "%WEBHOST_PROJECT%"=="" (
    echo Detected WebHost:
    echo   %WEBHOST_PROJECT%
) else (
    echo WebHost project was not detected. This is OK if USE_WEBHOST_AS_STARTUP=false.
)
goto :Success


:PrintDetectedModules
set "FOUND_MODULE=false"
for /d %%D in ("%ONION_ROOT%\*") do (
    if exist "%%~fD\src\2.Infra\Data\Sql.Commands" (
        if exist "%%~fD\src\3.Endpoints\API" (
            set "FOUND_MODULE=true"
            echo   %%~nxD
        )
    )
)
if /I "%FOUND_MODULE%"=="false" (
    echo   No modules detected.
    echo.
    echo Expected structure:
    echo   ModuleName\src\2.Infra\Data\Sql.Commands\*.csproj
    echo   ModuleName\src\3.Endpoints\API\*.csproj
)
exit /b 0


:Usage
echo.
echo Padin Onion EF Core Helper - Dynamic Module Version
echo.
echo Usage:
echo   %~nx0 add ModuleName MigrationName
echo   %~nx0 update ModuleName [TargetMigration]
echo   %~nx0 update all
echo   %~nx0 restore ModuleName
echo   %~nx0 restore all
echo   %~nx0 list ModuleName
echo   %~nx0 list all
echo   %~nx0 remove ModuleName
echo   %~nx0 script ModuleName [OutputSqlFile]
echo   %~nx0 modules
echo.
echo Examples for your sample project:
echo   %~nx0 modules
echo   %~nx0 add OrganizationManagement InitOrganizationManagement
echo   %~nx0 update OrganizationManagement
echo   %~nx0 list OrganizationManagement
echo   %~nx0 script OrganizationManagement organization-management.sql
echo.
echo Place this file in the root folder beside WebHost and module folders.
echo For your upload, place it beside:
echo   OrganizationManagement
echo   WebHost
echo.
goto :Fail


:Success
popd >nul
exit /b 0

:Fail
popd >nul
exit /b 1
