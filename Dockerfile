FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["src/Uvoluntapp.Backend/Uvoluntapp.Backend.csproj", "src/Uvoluntapp.Backend/"]
RUN dotnet restore "src/Uvoluntapp.Backend/Uvoluntapp.Backend.csproj"

COPY . .
RUN dotnet publish "src/Uvoluntapp.Backend/Uvoluntapp.Backend.csproj" -c Release --no-restore -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

# Parches de seguridad del sistema base publicados después de la imagen (escaneo Trivy del CI).
RUN apt-get update \
    && apt-get upgrade -y --no-install-recommends \
    && rm -rf /var/lib/apt/lists/*

COPY --from=build /app/publish .
RUN chown -R app:app /app

USER app

ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production

EXPOSE 8080

ENTRYPOINT ["dotnet", "Uvoluntapp.Backend.dll"]
