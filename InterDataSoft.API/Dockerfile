# Stage 1: Build
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

COPY ["InterDataSoft.Domain/InterDataSoft.Domain.csproj", "InterDataSoft.Domain/"]
COPY ["InterDataSoft.Infrastructure/InterDataSoft.Infrastructure.csproj", "InterDataSoft.Infrastructure/"]
COPY ["InterDataSoft.Application/InterDataSoft.Application.csproj", "InterDataSoft.Application/"]
COPY ["InterDataSoft.API/InterDataSoft.API.csproj", "InterDataSoft.API/"]

RUN dotnet restore "InterDataSoft.API/InterDataSoft.API.csproj"

COPY . .
WORKDIR "/src/InterDataSoft.API"
RUN dotnet build "InterDataSoft.API.csproj" -c Release -o /app/build

# Stage 2: Publish
FROM build AS publish
RUN dotnet publish "InterDataSoft.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Stage 3: Runtime
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app
COPY --from=publish /app/publish .

EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080

ENTRYPOINT ["dotnet", "InterDataSoft.API.dll"]