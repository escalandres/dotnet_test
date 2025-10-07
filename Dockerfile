
# Etapa de build
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copiar archivo de proyecto y restaurar dependencias
COPY ["*.csproj", "./"]
RUN dotnet restore

# Copiar el resto de archivos y compilar
COPY . .
RUN dotnet build -c Release -o /app/build

# Etapa de publicación
FROM build AS publish
RUN dotnet publish -c Release -o /app/publish /p:UseAppHost=false

# Etapa final - imagen runtime
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app
EXPOSE 5052
EXPOSE 7208

COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "WebApplication1.dll"]