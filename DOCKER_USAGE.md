# Docker Usage Guide

## Quick Start

### Build and Run

```bash
# Build the Docker image
docker-compose build

# Run the default demo (interactive mode)
docker-compose run --rm namesearch

# Run benchmarks
docker-compose --profile benchmark run --rm namesearch-benchmark

# Run tests
docker-compose --profile test run --rm namesearch-test
```

## Detailed Usage

### 1. Building the Image

```bash
# Build with docker-compose
docker-compose build

# Or build directly with Docker
docker build -t name-search-engine:latest .
```

### 2. Running Different Modes

#### Default Demo Mode (Interactive)
This generates test data, creates a 50MB test file, and performs the search:

```bash
docker-compose run --rm namesearch
```

#### Benchmark Mode
Runs BenchmarkDotNet performance tests:

```bash
docker-compose --profile benchmark run --rm namesearch-benchmark
```

#### Test Mode
Runs unit tests for the Aho-Corasick algorithm:

```bash
docker-compose --profile test run --rm namesearch-test
```

### 3. Advanced Options

#### Custom Resource Limits

Edit `docker-compose.yml` to adjust CPU and memory limits:

```yaml
deploy:
  resources:
    limits:
      cpus: '8'      # Maximum CPUs
      memory: 8G     # Maximum memory
    reservations:
      cpus: '4'      # Reserved CPUs
      memory: 2G     # Reserved memory
```

#### Run with Custom Command

```bash
# Run specific benchmark configuration
docker run --rm -it name-search-engine:latest benchmark

# Run with shell access for debugging
docker run --rm -it --entrypoint /bin/bash name-search-engine:latest
```

### 4. Volume Mounts

The docker-compose configuration mounts the following directories:

- `./TestData` - Contains generated test data (names.txt, test_text.txt)
- `./BenchmarkDotNet.Artifacts` - Contains benchmark results

This allows you to access generated data and results on your host machine.

### 5. Cleanup

```bash
# Remove containers
docker-compose down

# Remove containers and volumes
docker-compose down -v

# Remove images
docker rmi name-search-engine:latest
```

## Performance Considerations

### Memory Requirements

The application requires significant memory for processing 1M names:
- **Minimum**: 1GB
- **Recommended**: 4GB for demo mode
- **Benchmark mode**: 8GB for best performance

### CPU Utilization

The application uses parallel processing:
- **Minimum**: 2 CPUs
- **Recommended**: 4-8 CPUs for optimal throughput

### Disk Space

- Docker image: ~250MB
- Generated test data: ~50-100MB
- Benchmark results: ~10MB

## Troubleshooting

### Out of Memory Errors

If you encounter out-of-memory errors, increase the memory limit in `docker-compose.yml`:

```yaml
deploy:
  resources:
    limits:
      memory: 8G  # Increase this value
```

### Slow Performance

1. Increase CPU allocation
2. Ensure Docker has adequate resources allocated in Docker Desktop settings
3. Use Release configuration (already configured in Dockerfile)

### File Permission Issues (Linux/Mac)

If you encounter permission issues with mounted volumes:

```bash
# Create directories with proper permissions
mkdir -p TestData BenchmarkDotNet.Artifacts
chmod 777 TestData BenchmarkDotNet.Artifacts
```

## Production Deployment

For production deployment, consider:

1. **Multi-stage builds**: Already implemented in Dockerfile
2. **Health checks**: Add health check endpoint if running as a service
3. **Logging**: Configure logging to external systems
4. **Monitoring**: Add Prometheus metrics or similar
5. **Security**: Run as non-root user (add to Dockerfile if needed)

## Example: Running with Docker Compose Override

Create `docker-compose.override.yml` for local customizations:

```yaml
version: '3.8'

services:
  namesearch:
    deploy:
      resources:
        limits:
          cpus: '16'
          memory: 16G
```

Then run:

```bash
docker-compose up
```

The override file will automatically merge with the base configuration.


