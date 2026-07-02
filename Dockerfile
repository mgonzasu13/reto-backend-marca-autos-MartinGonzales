FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["src/MarcasAutos.Api/MarcasAutos.Api.csproj", "src/MarcasAutos.Api/"]
COPY ["src/MarcasAutos.Application/MarcasAutos.Application.csproj", "src/MarcasAutos.Application/"]
COPY ["src/MarcasAutos.Domain/MarcasAutos.Domain.csproj", "src/MarcasAutos.Domain/"]
COPY ["src/MarcasAutos.Infrastructure/MarcasAutos.Infrastructure.csproj", "src/MarcasAutos.Infrastructure/"]
RUN dotnet restore "src/MarcasAutos.Api/MarcasAutos.Api.csproj"

COPY . .
WORKDIR "/src/src/MarcasAutos.Api"
RUN dotnet publish "MarcasAutos.Api.csproj" \
    --configuration Release \
    --output /app/publish \
    --no-restore \
    /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
EXPOSE 8080

USER root
RUN apt-get update \
    && apt-get install --yes --no-install-recommends libgssapi-krb5-2 \
    && rm -rf /var/lib/apt/lists/*

COPY --from=build /app/publish .

USER app
ENTRYPOINT ["dotnet", "MarcasAutos.Api.dll"]
