# Docker Komut Referansı

## 🚀 Temel Komutlar

### Hızlı Başlangıç
```bash
# İlk kez başlat
docker-compose up -d

# Durum kontrol
docker-compose ps

# Logları canlı izle
docker-compose logs -f
```

## 🛠️ Build İşlemleri

### Image Build
```bash
# Yeniden build et (değişiklik yapıldıysa)
docker-compose build

# Cache'siz build
docker-compose build --no-cache

# Spesifik servisi build et
docker-compose build webapi
```

## 📦 Container Yönetimi

### Servis Kontrolü
```bash
# Tüm servisleri başlat
docker-compose up -d

# Tüm servisleri durdur
docker-compose down

# Servis durumunu göster
docker-compose ps

# Tüm kaynakları temizle
docker-compose down -v
```

### Restart İşlemleri
```bash
# Tüm servisleri yeniden başlat
docker-compose restart

# Spesifik servisi yeniden başlat
docker-compose restart webapi
docker-compose restart ollama
docker-compose restart sqlserver
```

## 📋 Loglar

### Log Görüntüleme
```bash
# Tüm servislerin loglarını izle
docker-compose logs -f

# Spesifik servinin loglarını izle
docker-compose logs -f webapi
docker-compose logs -f ollama
docker-compose logs -f sqlserver

# Son 50 satırı göster
docker-compose logs --tail 50

# Zamanstamp'li loglar
docker-compose logs -f -t
```

## 🔍 Container İçine Erişim

### Shell Erişimi
```bash
# WebAPI container'ine bash bağlan
docker exec -it yapay-zeka-cv-webapi bash

# SQL Server'a bash bağlan
docker exec -it yapay-zeka-cv-sqlserver bash

# Ollama'ya bash bağlan
docker exec -it yapay-zeka-cv-ollama bash
```

### Komut Çalıştırma
```bash
# Container'de komut çalıştır
docker exec yapay-zeka-cv-webapi dotnet --version

# SQL Server komut çalıştır
docker exec yapay-zeka-cv-sqlserver /opt/mssql-tools/bin/sqlcmd -S . -U sa -P YourPassword123! -Q "SELECT @@VERSION"

# Ollama model listesi
docker exec yapay-zeka-cv-ollama ollama list
```

## 🗄️ Veritabanı İşlemleri

### Veritabanı Bağlantısı
```bash
# SQL Server'a bağlan
docker exec -it yapay-zeka-cv-sqlserver /opt/mssql-tools/bin/sqlcmd -S localhost -U sa -P YourPassword123!

# Sorgu çalıştır
docker exec yapay-zeka-cv-sqlserver /opt/mssql-tools/bin/sqlcmd -S localhost -U sa -P YourPassword123! -Q "SELECT name FROM sys.databases"
```

### Migration
```bash
# WebAPI container'inde migration çalıştır
docker exec yapay-zeka-cv-webapi dotnet ef database update --project YapayZekaCVAnalizi.Infrastructure
```

## 🤖 Ollama İşlemleri

### Modelleri Yönet
```bash
# Modelleri listele
docker exec yapay-zeka-cv-ollama ollama list

# Modeli indir
docker exec yapay-zeka-cv-ollama ollama pull llama3.2

# Modeli sil
docker exec yapay-zeka-cv-ollama ollama rm llama3.2

# Modeli çalıştır (test)
docker exec yapay-zeka-cv-ollama ollama run llama3.2
```

## 📊 İzleme

### System Kaynakları
```bash
# CPU, RAM, Network kullanımı
docker stats

# Specific container için
docker stats yapay-zeka-cv-webapi
```

### Event İzleme
```bash
# Docker olaylarını izle
docker events

# Container olaylarını fil trele
docker events --filter type=container
```

## 🧹 Temizlik

### Kullanılmayan Kaynakları Sil
```bash
# Dangling images sil
docker image prune -f

# Dangling volumes sil
docker volume prune -f

# Durdurulmuş containers sil
docker container prune -f

# Tüm sistem temizliği
docker system prune -a --volumes -f
```

## 🚨 Debug & Sorun Giderme

### Network Kontrol
```bash
# Network'ü incele
docker network inspect yapay-zeka-network

# Container'den diğerine ping (test)
docker exec yapay-zeka-cv-webapi ping ollama

# Port kontrolü
docker exec yapay-zeka-cv-webapi curl http://ollama:11434/api/tags
```

### Performance Monitoring
```bash
# Container resource kullanımı
docker inspect yapay-zeka-cv-webapi | grep Memory

# Log boyutu kontrol
docker exec yapay-zeka-cv-webapi du -sh /app

# Disk kullanımı
docker exec yapay-zeka-cv-sqlserver df -h
```

## 📝 Logları Dosyaya Kaydet
```bash
# Logları dosyaya yaz
docker-compose logs > docker-logs-$(date +%s).txt

# Spesifik servinin loglarını kaydet
docker-compose logs webapi > webapi-logs.txt
```
