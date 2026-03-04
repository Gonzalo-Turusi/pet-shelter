# Build from repo root: docker build -f ShelterAdoption/src/ShelterAdoption.Api/Dockerfile .
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["ShelterAdoption/", "ShelterAdoption/"]
COPY ["src/PetShelter.Contracts/", "src/PetShelter.Contracts/"]
RUN dotnet restore "ShelterAdoption/ShelterAdoption.sln"
RUN dotnet build "ShelterAdoption/ShelterAdoption.sln" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "ShelterAdoption/src/ShelterAdoption.Api/ShelterAdoption.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "ShelterAdoption.Api.dll"]
