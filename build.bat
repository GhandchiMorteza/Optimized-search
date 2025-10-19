@echo off
echo === Name Search Engine Build Script ===
echo.

if "%1"=="clean" goto clean
if "%1"=="test" goto test
if "%1"=="benchmark" goto benchmark
if "%1"=="run" goto run

:build
echo Building in Release mode...
dotnet build NameSearchEngine/NameSearchEngine.csproj -c Release
if errorlevel 1 goto error
echo Build completed successfully!
goto end

:clean
echo Cleaning build artifacts...
dotnet clean NameSearchEngine/NameSearchEngine.csproj -c Release
rmdir /s /q TestData 2>nul
rmdir /s /q BenchmarkDotNet.Artifacts 2>nul
echo Clean completed!
goto end

:test
call :build
echo.
echo Running tests...
dotnet run --project NameSearchEngine/NameSearchEngine.csproj -c Release -- test
goto end

:benchmark
call :build
echo.
echo Running benchmarks...
dotnet run --project NameSearchEngine/NameSearchEngine.csproj -c Release -- benchmark
goto end

:run
call :build
echo.
echo Running application...
dotnet run --project NameSearchEngine/NameSearchEngine.csproj -c Release
goto end

:error
echo Build failed!
exit /b 1

:end
echo.
echo Done!
