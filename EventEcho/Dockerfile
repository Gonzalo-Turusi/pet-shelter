FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["EventEcho/src/EventEcho.Api/EventEcho.Api.csproj", "EventEcho/src/EventEcho.Api/"]
COPY ["src/PetShelter.Contracts/PetShelter.Contracts.csproj", "src/PetShelter.Contracts/"]
RUN dotnet restore EventEcho/src/EventEcho.Api/EventEcho.Api.csproj

COPY EventEcho/ EventEcho/
COPY src/ src/
RUN dotnet publish EventEcho/src/EventEcho.Api/EventEcho.Api.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "EventEcho.Api.dll"]
