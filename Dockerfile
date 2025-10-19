# Use the .NET 8.0 SDK for building
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy solution and project files
COPY NameSearchEngine.sln ./
COPY NameSearchEngine/NameSearchEngine.csproj NameSearchEngine/

# Restore dependencies
RUN dotnet restore NameSearchEngine/NameSearchEngine.csproj

# Copy the rest of the source code
COPY NameSearchEngine/ NameSearchEngine/

# Build the application in Release mode
WORKDIR /src/NameSearchEngine
RUN dotnet build -c Release -o /app/build

# Publish the application
RUN dotnet publish -c Release -o /app/publish

# Use the .NET 8.0 runtime for the final image
FROM mcr.microsoft.com/dotnet/runtime:8.0 AS runtime
WORKDIR /app

# Copy the published application
COPY --from=build /app/publish .

# Copy TestData directory if it exists (optional)
COPY TestData/ ./TestData/ 2>/dev/null || true

# Create directories for data and results
RUN mkdir -p /app/TestData /app/BenchmarkDotNet.Artifacts

# Set the entry point
ENTRYPOINT ["dotnet", "NameSearchEngine.dll"]


