# Docker ile Hızlı Başlangıç

## ⚡ 30 Saniyede Başlat

```bash
# 1. Repository'ye git
cd YapayZekaCVAnalizi

# 2. Docker Compose çalıştır
docker-compose up -d

# 3. Hazır! Aşağıdaki adrese git
# http://localhost:5193
```

## 🔍 Servislerin Hazır Olup Olmadığını Kontrol Et

```bash
docker-compose ps
```

Tüm servislerin `Status` sütununda `(healthy)` yazması gerekir.

## 📝 İlk Kez Çalıştırılırken

### SQL Server Veritabanı Oluştur

```bash
# WebAPI container'ine gir
docker exec -it yapay-zeka-cv-webapi bash

# Migration çalıştır (container içinde)
dotnet ef database update --project YapayZekaCVAnalizi.Infrastructure

# Container'den çık
exit
```

### Ollama Model İndir

```bash
docker exec yapay-zeka-cv-ollama ollama pull llama3.2
```

## 🧪 Test Et

```bash
# 1. Swagger UI aç
curl http://localhost:5193/swagger

# 2. API Sağlıklı mı?
curl http://localhost:5193/health

# 3. Ollama Hazır mı?
curl http://localhost:11434/api/tags
```

## 🛑 Temiz Kapatış

```bash
# Tüm servisleri durdur
docker-compose down

# Verileri de temizle
docker-compose down -v
```

## 📚 Daha Fazla Bilgi

Detaylı kurulum ve sorun giderme için [DOCKER_README.md](./DOCKER_README.md) dosyasını oku.
