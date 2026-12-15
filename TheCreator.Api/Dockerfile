# Fase 1: bouw de applicatie
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /src

# Kopieer eerst het projectbestand en herstel de NuGet-packages
COPY *.csproj ./
RUN dotnet restore

# Kopieer de overige broncode en publiceer de applicatie
COPY . ./
RUN dotnet publish -c Release -o /app/publish

# Fase 2: start de applicatie met de kleinere runtime-image
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
# Stel de werkdirectory in op /app
WORKDIR /app
# Stel de poort in waarop de applicatie luistert
ENV ASPNETCORE_HTTP_PORTS=8080

EXPOSE 8080
# Kopieer de gepubliceerde bestanden van de buildfase naar de runtime-image
COPY --from=build /app/publish .
# Start de applicatie
ENTRYPOINT ["dotnet", "TheCreator.Api.dll"]
