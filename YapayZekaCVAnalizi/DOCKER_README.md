# Docker Kurulum ve Çalıştırma Rehberi

## Gereksinimler
- Docker Desktop yüklü
- Docker Compose yüklü (Docker Desktop'ta dahil)

## Yapılandırma

### 1. Ortam Değişkenlerini Ayarla

`docker-compose.yml` içinde `SA_PASSWORD` ve veritabanı bağlantı stringini güvenli şekilde ayarla:
- `YourPassword123!` yerine güçlü bir şifre kullan
- Production ortamında `.env` dosyası kullan

### 2. Docker Image'i Build Et

```bash
docker-compose build
```

### 3. Tüm Servisleri Başlat

```bash
docker-compose up -d
```

### 4. Servislerin Durumunu Kontrol Et

```bash
docker-compose ps
```

Beklenen çıktı:
```
NAME                           STATUS
yapay-zeka-cv-sqlserver       Up (healthy)
yapay-zeka-cv-ollama          Up (healthy)
yapay-zeka-cv-webapi          Up (healthy)
```

## URL'ler

- **Web API**: http://localhost:5193
- **Swagger UI**: http://localhost:5193/swagger
- **SQL Server**: localhost:1433 (User: sa | Password: YourPassword123!)
- **Ollama API**: http://localhost:11434

## Sık Kullanılan Komutlar

### Logları Takip Et
```bash
docker-compose logs -f webapi
docker-compose logs -f ollama
docker-compose logs -f sqlserver
```

### Tüm Servisleri Durdur
```bash
docker-compose down
```

### Verileri Temizle ve Tüm Servisleri Kaldır
```bash
docker-compose down -v
```

### Belirli Servisi Yeniden Başlat
```bash
docker-compose restart webapi
```

### Servise SSH Bağlan (Debug)
```bash
docker exec -it yapay-zeka-cv-webapi bash
docker exec -it yapay-zeka-cv-sqlserver bash
```

## Sorun Giderme

### Ollama Modeli İndir
```bash
docker exec yapay-zeka-cv-ollama ollama pull llama3.2
```

### Veritabanı Bağlantısı Kontrol Et
```bash
docker exec yapay-zeka-cv-sqlserver /opt/mssql-tools/bin/sqlcmd -S localhost -U sa -P YourPassword123! -Q "SELECT @@VERSION"
```

### Container Loglarını Kontrol Et
```bash
docker logs --tail 50 yapay-zeka-cv-webapi
```

## Production İçin Notlar

1. **Şifreleri Güvenli Tutma**: `.env` dosyası ve secrets management sistemi kullan
2. **Volume Backups**: SQL Server volume'ünü düzenli olarak backup al
3. **Network Security**: Production'da private network kullan
4. **Resource Limits**: CPU ve memory limitlerini ayarla
5. **Ollama Model**: Production'da model boyutunu ve timeout ayarlarını optimize et
