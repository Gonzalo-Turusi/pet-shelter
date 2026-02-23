# Docker — Containers for Reproducible Environments

---

## What is Docker?

Docker packages an application and its dependencies into an **image** that runs inside an isolated **container**. The same image runs consistently on any machine (dev, CI, production), avoiding "works on my machine" issues.

---

## Key Concepts

### Image
- A read-only template: OS layer + app + dependencies
- Built from a **Dockerfile**
- Stored in a registry (Docker Hub, Azure ACR, etc.)
- Example: `petsregistry-api:1.0`

### Container
- A running instance of an image
- Isolated from the host (CPU, memory, network)
- Ephemeral: data is lost when the container is removed unless you use volumes

### Dockerfile
- Recipe to build an image
- Commands: `FROM`, `COPY`, `RUN`, `WORKDIR`, `EXPOSE`, `ENTRYPOINT`/`CMD`

### Volume
- Persistent storage for containers
- Data survives container restarts
- Example: MongoDB data directory

---

## Dockerfile Best Practices (PetsRegistry Example)

### Multi-stage Build
Use a build stage to compile, then a smaller runtime stage to run the app. Reduces image size and attack surface.

```dockerfile
# Build stage
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["PetsRegistry.Api/PetsRegistry.Api.csproj", "PetsRegistry.Api/"]
COPY ["PetsRegistry.Application/PetsRegistry.Application.csproj", "PetsRegistry.Application/"]
# ... copy all projects
RUN dotnet restore
COPY . .
RUN dotnet publish PetsRegistry.Api/PetsRegistry.Api.csproj -c Release -o /app/publish

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "PetsRegistry.Api.dll"]
```

### Why Multi-stage?
- Final image contains only the runtime + published app, not the SDK
- Smaller images = faster pulls, less storage, fewer vulnerabilities

---

## docker-compose

Orchestrates multiple containers with a single command. Ideal for local development.

**Example: MongoDB + PetsRegistry API**

```yaml
version: '3.8'
services:
  mongodb:
    image: mongo:7
    ports:
      - "27017:27017"
    volumes:
      - mongodb_data:/data/db
    environment:
      MONGO_INITDB_DATABASE: petsregistry

  petsregistry-api:
    build:
      context: .
      dockerfile: PetsRegistry/Dockerfile
    ports:
      - "5000:8080"
    environment:
      MongoDB__ConnectionString: "mongodb://mongodb:27017"
    depends_on:
      - mongodb

volumes:
  mongodb_data:
```

### Commands
- `docker-compose up -d` — Start all services in background
- `docker-compose down` — Stop and remove containers
- `docker-compose logs -f petsregistry-api` — Follow logs

---

## Common Issues and Solutions

### Port already in use
- Change host port in `docker-compose`: `"5001:8080"` instead of `"5000:8080"`
- Or stop the process using the port

### Container exits immediately
- Check logs: `docker logs <container_id>`
- Often: wrong `ENTRYPOINT`, missing env vars, or app crash on startup

### Data loss after restart
- Use **named volumes** (as in the example) so MongoDB data persists across `docker-compose down` / `up`

### Network: "Cannot connect to MongoDB"
- From host: `localhost:27017`
- From another container in same compose: use **service name** as hostname, e.g. `mongodb:27017`

---

## Applied to Pet Shelter

- **PetsRegistry**: Dockerfile for the API; docker-compose for API + MongoDB
- **Future**: Each bounded context gets its own Dockerfile; shared `docker-compose` for full stack local dev
