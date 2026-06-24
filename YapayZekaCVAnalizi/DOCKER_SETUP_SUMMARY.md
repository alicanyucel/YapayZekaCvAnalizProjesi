# 🐳 Docker Dosyaları Özeti

Bu projektte Docker konfigürasyonları için aşağıdaki dosyalar oluşturulmuştur:

## 📋 Dosyalar

### 1. **Dockerfile**
- Multi-stage build (Build → Publish → Runtime)
- .NET 8 SDK ile derleme
- .NET 8 ASP.NET Core runtime ile çalıştırma
- Health check yapılandırması
- Ports: 5193 (HTTP), 7054 (HTTPS)

### 2. **docker-compose.yml** (Development)
- SQL Server 2022 (port 1433)
- Ollama AI (port 11434)
- ASP.NET Core WebAPI (port 5193, 7054)
- Health checks ve automatic restart
- Shared network: `yapay-zeka-network`

### 3. **docker-compose.prod.yml** (Production)
- Enterprise-grade konfigürasyon
- Resource limits (CPU, Memory)
- Enhanced health checks
- Replica management
- Optimized logging

### 4. **docker-compose.nginx.yml** (Nginx Reverse Proxy)
- Nginx reverse proxy setup
- SSL/TLS termination
- Load balancing
- Rate limiting
- Security headers

### 5. **nginx.conf**
- Nginx konfigürasyonu
- SSL/TLS ayarları
- Security headers (HSTS, X-Frame-Options, vb.)
- Gzip compression
- Rate limiting
- Proxy settings

### 6. **.dockerignore**
- Build sırasında göz ardı edilecek dosyalar
- Git history, node_modules, build artifacts, vb.

### 7. **.env.example**
- Örnek ortam değişkenleri
- Database, Ollama, JWT konfigürasyonu
- Production'da kopyalayıp özelleştir

## 🚀 Hızlı Başlangıç

```bash
cd YapayZekaCVAnalizi

# Development
docker-compose up -d

# Production (env file ile)
docker-compose -f docker-compose.prod.yml --env-file .env.prod up -d

# Nginx ile Production
docker-compose -f docker-compose.nginx.yml up -d
```

## 📖 Dosya Referanslar

- **[QUICK_START.md](./QUICK_START.md)** - 30 saniyede başlangıç
- **[DOCKER_README.md](./DOCKER_README.md)** - Detaylı kurulum rehberi
- **[DOCKER_COMMANDS.md](./DOCKER_COMMANDS.md)** - Tüm Docker komutları

## 🔧 Konfigürasyon

### Development (.env)
```
MSSQL_SA_PASSWORD=YourPassword123!
OLLAMA_BASE_URL=http://ollama:11434
OLLAMA_MODEL=llama3.2
```

### Production (.env.prod)
```
DB_SA_PASSWORD=<secure-password>
DATABASE_CONNECTION_STRING=Server=sqlserver,1433;...
JWT_SECRET_KEY=<secure-jwt-key>
```

## 🏗️ Mimari

```
┌─────────────┐
│   Nginx     │ (Optional Reverse Proxy & SSL/TLS)
└──────┬──────┘
	   │
┌──────▼───────────────────┐
│  PostgreSQL / MSSQL      │ (Database)
│  Ollama                  │ (AI Model)
│  ASP.NET Core WebAPI     │ (Application)
└──────────────────────────┘
```

## 📊 Services

| Service | Port | Image | Status |
|---------|------|-------|--------|
| SQL Server | 1433 | mssql/server:2022 | Health Check |
| Ollama | 11434 | ollama/ollama:latest | Health Check |
| WebAPI | 5193/7054 | build/Dockerfile | Health Check |
| Nginx | 80/443 | nginx:latest | (Optional) |

## ✅ Health Checks

Tüm services automatic health check'leri içerir:

- **SQL Server**: SQL query testi (10s interval)
- **Ollama**: API endpoint testi (30s interval)
- **WebAPI**: HTTP endpoint testi (30s interval)

## 🔐 Güvenlik

- SSL/TLS encryption (nginx.conf)
- Security headers (HSTS, X-Frame-Options, vb.)
- Rate limiting
- Password management (.env)
- Network isolation

## 🧹 Temizlik

```bash
# Stop all services
docker-compose down

# Remove volumes
docker-compose down -v

# Remove all
docker system prune -a --volumes
```

## 📝 Notlar

1. Production'da `.env` dosyasını güvenli tutun
2. SQL Server şifresini değiştir
3. JWT secret key'i güvenli hale getir
4. SSL sertifikalarını kur (Nginx)
5. Backups'ı düzenli al

## 🆘 Sorun Giderme

```bash
# Logları kontrol et
docker-compose logs -f

# Container'e erişim
docker exec -it yapay-zeka-cv-webapi bash

# Network kontrol
docker network inspect yapay-zeka-network
```
