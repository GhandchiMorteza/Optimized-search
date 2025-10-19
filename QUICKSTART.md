# Quick Start Guide

## Prerequisites
- .NET 8.0 SDK or later
- Windows, Linux, or macOS

## Build & Run

### Windows (PowerShell)
```powershell
# Build and run the application
.\build.ps1 -Run

# Run tests
.\build.ps1 -Test

# Run benchmarks
.\build.ps1 -Benchmark

# Clean build artifacts
.\build.ps1 -Clean
```

### Windows (Command Prompt)
```cmd
# Build and run
build.bat run

# Run tests
build.bat test

# Run benchmarks
build.bat benchmark

# Clean
build.bat clean
```

### Cross-Platform (dotnet CLI)
```bash
# Build
dotnet build NameSearchEngine/NameSearchEngine.csproj -c Release

# Run main application
dotnet run --project NameSearchEngine/NameSearchEngine.csproj -c Release

# Run tests
dotnet run --project NameSearchEngine/NameSearchEngine.csproj -c Release -- test

# Run benchmarks
dotnet run --project NameSearchEngine/NameSearchEngine.csproj -c Release -- benchmark
```

## What the Application Does

1. **Generates Test Data**:
   - 1,000+ unique first names
   - 1,000+ unique last names
   - 1,000,000 full name combinations
   - 50MB test text file with embedded names

2. **Performs High-Speed Search**:
   - Initializes Aho-Corasick search structure
   - Searches for all 1M names in the test text
   - Reports performance metrics

3. **Displays Results**:
   - Number of unique names found
   - Search time and throughput
   - Memory usage statistics
   - Sample of found names

## Expected Output

```
=== Name Search Engine ===

Step 1: Preparing name data...
Generated 1,000 first names and 1,000 last names
Generated 1,000,000 full names

Step 2: Generating test text file (50MB)...
Generated test file in 3,245ms

Step 3: Initializing search engine...
Built search structure for 1,000,000 names in 487ms
Search engine initialized in 512ms

Step 4: Searching for names in text file...

=== SEARCH RESULTS ===
File size: 50.00 MB
Search time: 152.34ms
Names found: 9,847
Throughput: 328.35 MB/s
```

## Performance Notes

- First run generates test data (one-time cost)
- Subsequent runs reuse existing test data
- Search performance scales linearly with file size
- Memory usage is approximately 180MB for 1M names
