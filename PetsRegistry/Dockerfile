# Build stage - context is repo root, structure: /src/PetsRegistry/, /src/src/
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["PetsRegistry/src/PetsRegistry.Api/PetsRegistry.Api.csproj", "PetsRegistry/src/PetsRegistry.Api/"]
COPY ["PetsRegistry/src/PetsRegistry.Application/PetsRegistry.Application.csproj", "PetsRegistry/src/PetsRegistry.Application/"]
COPY ["PetsRegistry/src/PetsRegistry.Domain/PetsRegistry.Domain.csproj", "PetsRegistry/src/PetsRegistry.Domain/"]
COPY ["PetsRegistry/src/PetsRegistry.Infrastructure/PetsRegistry.Infrastructure.csproj", "PetsRegistry/src/PetsRegistry.Infrastructure/"]
COPY ["src/PetShelter.Contracts/PetShelter.Contracts.csproj", "src/PetShelter.Contracts/"]
RUN dotnet restore PetsRegistry/src/PetsRegistry.Api/PetsRegistry.Api.csproj

COPY PetsRegistry/ PetsRegistry/
COPY src/ src/
RUN dotnet publish PetsRegistry/src/PetsRegistry.Api/PetsRegistry.Api.csproj -c Release -o /app/publish --no-restore

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "PetsRegistry.Api.dll"]
