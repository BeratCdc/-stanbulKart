# --- 1. AŞAMA: DERLEME (Build) ---
# .NET SDK imajını alıyoruz (Bu imaj ağırdır ama derleme için şarttır)
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Sadece csproj dosyasını kopyalayıp kütüphaneleri indiriyoruz (Cache avantajı sağlar)
COPY ["WebApi.csproj", "./"]
RUN dotnet restore "WebApi.csproj"

# Projenin tüm dosyalarını kopyalıyoruz
COPY . .

# Projeyi Release modunda derleyip "app/publish" klasörüne çıkartıyoruz
RUN dotnet publish "WebApi.csproj" -c Release -o /app/publish

# --- 2. AŞAMA: ÇALIŞTIRMA (Runtime) ---
# SDK'yı bırakıp sadece hafif olan "Runtime" imajına geçiyoruz
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app

# Sadece derlenmiş dosyaları build aşamasından buraya alıyoruz
COPY --from=build /app/publish .

# Portu dışarı açıyoruz
EXPOSE 80

# Uygulamayı başlatan komut
ENTRYPOINT ["dotnet", "WebApi.dll"]