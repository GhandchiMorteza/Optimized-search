# Build script for Name Search Engine

param(
    [string]$Configuration = "Release",
    [switch]$Run,
    [switch]$Test,
    [switch]$Benchmark,
    [switch]$Clean
)

$ProjectPath = "NameSearchEngine/NameSearchEngine.csproj"

if ($Clean) {
    Write-Host "Cleaning build artifacts..." -ForegroundColor Yellow
    dotnet clean $ProjectPath -c $Configuration
    Remove-Item -Path "TestData" -Recurse -Force -ErrorAction SilentlyContinue
    Remove-Item -Path "BenchmarkDotNet.Artifacts" -Recurse -Force -ErrorAction SilentlyContinue
}

Write-Host "Building Name Search Engine..." -ForegroundColor Green
dotnet build $ProjectPath -c $Configuration

if ($LASTEXITCODE -ne 0) {
    Write-Host "Build failed!" -ForegroundColor Red
    exit 1
}

if ($Test) {
    Write-Host "`nRunning tests..." -ForegroundColor Green
    dotnet run --project $ProjectPath -c $Configuration -- test
}
elseif ($Benchmark) {
    Write-Host "`nRunning benchmarks..." -ForegroundColor Green
    dotnet run --project $ProjectPath -c $Configuration -- benchmark
}
elseif ($Run) {
    Write-Host "`nRunning application..." -ForegroundColor Green
    dotnet run --project $ProjectPath -c $Configuration
}
