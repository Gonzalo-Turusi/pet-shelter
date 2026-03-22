# Build stage - context is repo root
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["Identity/src/Identity.Api/Identity.Api.csproj", "Identity/src/Identity.Api/"]
COPY ["Identity/src/Identity.Application/Identity.Application.csproj", "Identity/src/Identity.Application/"]
COPY ["Identity/src/Identity.Domain/Identity.Domain.csproj", "Identity/src/Identity.Domain/"]
COPY ["Identity/src/Identity.Infrastructure/Identity.Infrastructure.csproj", "Identity/src/Identity.Infrastructure/"]
COPY ["src/PetShelter.Contracts/PetShelter.Contracts.csproj", "src/PetShelter.Contracts/"]
RUN dotnet restore Identity/src/Identity.Api/Identity.Api.csproj

COPY Identity/ Identity/
COPY src/ src/
RUN dotnet publish Identity/src/Identity.Api/Identity.Api.csproj -c Release -o /app/publish --no-restore

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "Identity.Api.dll"]
