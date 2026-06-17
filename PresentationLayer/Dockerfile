# 1. Aşama: Build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# WebUI projesinin ismine dikkat (Seninkine göre güncelle)
COPY ["PresentationLayer/PresentationLayer.csproj", "PresentationLayer/"]
COPY ["BusinessLayer/BusinessLayer.csproj", "BusinessLayer/"]
COPY ["DataAccessLayer/DataAccessLayer.csproj", "DataAccessLayer/"]
COPY ["EntityLayer/EntityLayer.csproj", "EntityLayer/"]

RUN dotnet restore "PresentationLayer.csproj"

COPY . .
RUN dotnet publish "PresentationLayer.csproj" -c Release -o /app/publish

# 2. Aşama: Runtime
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app/publish .

EXPOSE 80
# Buradaki DLL ismi WebUI projenin çıktı ismi olmalı
ENTRYPOINT ["dotnet", "PresentationLayer.dll"]