# Etapa de compilación
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copiar archivos de proyecto primero para aprovechar la caché de capas
COPY ["core/OpenClient.Web/OpenClient.Web.csproj", "core/OpenClient.Web/"]
RUN dotnet restore "core/OpenClient.Web/OpenClient.Web.csproj"

# Copiar todo el código fuente
COPY . .

# Publicar
WORKDIR "/src/core/OpenClient.Web"
RUN dotnet publish "OpenClient.Web.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Etapa de ejecución
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
ENTRYPOINT ["dotnet", "OpenClient.Web.dll"]