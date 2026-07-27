# Stage 1: Build
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copie des fichiers .csproj dépendants pour le restore
COPY ["InterDataSoft.Domain/InterDataSoft.Domain.csproj", "InterDataSoft.Domain/"]
COPY ["InterDataSoft.Application/InterDataSoft.Application.csproj", "InterDataSoft.Application/"]
COPY ["InterDataSoft.Infrastructure/InterDataSoft.Infrastructure.csproj", "InterDataSoft.Infrastructure/"]
COPY ["InterDataSoft.Web/InterDataSoft.Web.csproj", "InterDataSoft.Web/"]

RUN dotnet restore "InterDataSoft.Web/InterDataSoft.Web.csproj"

# Copie du code source complet
COPY . .
WORKDIR "/src/InterDataSoft.Web"
RUN dotnet build "InterDataSoft.Web.csproj" -c Release -o /app/build

# Stage 2: Publish
FROM build AS publish
RUN dotnet publish "InterDataSoft.Web.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Stage 3: Runtime
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app
COPY --from=publish /app/publish .

EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080

ENTRYPOINT ["dotnet", "InterDataSoft.Web.dll"]