# Yapay Zeka Destekli Akilli CV Skorlama ve Filtreleme Sistemi

Yazilim gelistirme pozisyonlarina basvuran adaylarin ozgecmislerini (CV) yyklenen PDF dosyalarindan cikartarak, yerel yapay zeka modeli vasitasiyyla cok kriterli analiz saglayan tam yiginli bir sistem.

## Icerik Tablosu

1. Proje Aciklamasi
2. Ozellikler
3. Teknoloji Stack'i
4. Gereksinimler
5. Kurulum ve Baslatma
6. Kullanim
7. API Dokumantasyonu
8. Puanlama Kriterleri
9. Proje Mimarisi
10. Docker ile Kullanim
11. Katkida Bulunma
12. Lisans

## Proje Aciklamasi

Bu sistem, insan kaynakları profesyonelleri ve isletmelerin yazilim mühendisleri icin otomatik is yapi sagi hedefler. Adaylar tarafindan yuklenen CV'ler yapay zeka tarafindan 5 temel kritere gore analiz edilir, puanlanir ve en iyi adaylar siralı şekilde sunulur.

Sistem, insansal hata azaltir, değerlendirme suresi kisaltir ve objektif kriterlere dayanir.

## Ozellikler

- Toplu PDF CV yukleme ve işleme
- Yapay zeka tarafindan guclendirilen cok kriterli puanlama
- Gercekci mock CV verisi uretimi (test amaci icin)
- Temiz ve sik HTML5 arayuzu
- RESTful API ile tum islemler
- OpenAPI (Swagger) dokumantasyonu
- Kolay dosya yonetimi (sürükle-bırak destegi)
- Canlı analiz durumu gosterimi
- Hata toleransi ve fallback mekanizmalari
- Docker ile containerized ortam
- Iki ortam desteği: Development ve Production

## Teknoloji Stack'i

Backend:
- .NET 8 ASP.NET Core
- EntityFramework Core (ORM)
- MediatR (CQRS ve komut islemesi)
- SQL Server 2022 (Veritabani)
- Ollama (Yerel AI modeli - Llama3.2)
- PdfPig (PDF metin cikartma)
- FluentValidation (Veri doğrulama)

Frontend:
- HTML5
- CSS3
- JavaScript (Vanilla - bagimsiz kutuphaneler)
- Responsive tasarim

Infrastructure:
- Docker ve Docker Compose
- Nginx (Reverse Proxy - opsiyonel)
- Clean Architecture mimarisi
- Katmanli yapı

## Gereksinimler

Yazilim:
- .NET 8 SDK veya uzeri
- SQL Server 2019 veya uzeri
- Ollama (Yerel AI modeli icin) - https://ollama.ai
- Docker Desktop (containerized caliştirma icin)


## Kurulum ve Baslatma

### Yontem 1: Kendi Makinanizda Kurmak (Development)

1. Depoyu klonlayin:
`ash
git clone https://github.com/alicanyucel06199206/YapayZekaCVAnalizi.git
cd YapayZekaCVAnalizi/YapayZekaCVAnalizi
`

2. appsettings.json dosyasini kontrol edin ve SQL Server baglantisinizi ayarlayin:
`json
"ConnectionStrings": {
  "SqlServer": "Server=DESKTOP-L6NJT48\\SQLEXPRESS;Initial Catalog=YapayZekaCVAnaliziDb;Integrated Security=True;..."
}
`

3. Veritabanini olusturun:
`ash
dotnet ef database update --project YapayZekaCVAnalizi.Infrastructure
`

4. Ollama'yi ayri bir pencerede baslatın (https://ollama.ai indir):
`ash
ollama serve
`

5. Ollama modelini indirun (ayri pencerede):
`ash
ollama pull llama3.2
`

6. Web API'yi baslatın:
`ash
cd YapayZekaCVAnalizi.WebAPI
dotnet run
`

7. Tarayicida aciniz:
- Web: http://localhost:5193
- Swagger: http://localhost:5193/swagger

### Yontem 2: Docker ile Kurmak (Onemlı)

1. Depoyu klonlayin:
`ash
git clone https://github.com/alicanyucel06199206/YapayZekaCVAnalizi.git
cd YapayZekaCVAnalizi/YapayZekaCVAnalizi
`

2. Docker Compose ile baslatın:
`ash
docker-compose up -d
`

3. Servislerin hazir olmasini bekleyin (env. 1-2 dakika):
`ash
docker-compose ps
`

Tüm servislerin STATUS stunu "Up (healthy)" olmali.

4. URL'leri aciniz:
- Web API: http://localhost:5193
- Swagger UI: http://localhost:5193/swagger
- SQL Server: localhost:1433 (sa / YourPassword123!)
- Ollama: http://localhost:11434/api/tags

3. (Opsiyonel) Ollama modeli indir:
`ash
docker exec yapay-zeka-cv-ollama ollama pull llama3.2
`

## Kullanim

### Web Arayuzunden CV Analizi

1. Tarayicida http://localhost:5193 adresini aciniz
2. Dosyalari surükle-bırak bölgesine PDF dosyalari tıkla veya surükle
3. Seçili Dosyalari Analiz Et butonuna tiklayiniz
4. Sistem CV'leri işler ve sonuçlari gosterir
5. Analiz bitince en iyi 5 adayi siralanmış şekilde goreceksiniz

### Mock Veri ile Test

1. 10 Mock CV Ürət ve Analiz Et butonuna tiklayin
2. Sistem otomatik olarak 10 adet gercekci CV profili olusturur ve analiz eder
3. Sonuçlari degerlendirin ve sistemi test edin

### API ile Kullanim (Programlama)

Swagger UI üzerinden veya curl komutlariyla API'yi kullabilirsiniz.

POST istemisi örneği:
`ash
curl -X POST "http://localhost:5193/api/cvanalysis/analyze" \
  -F "files=@cv1.pdf" \
  -F "files=@cv2.pdf"
`

## API Dokumantasyonu

### OpenAPI (Swagger)

Tüm API uç noktalarini görmek ve test etmek icin:
http://localhost:5193/swagger

### Temel Uç Noktalar

1. CV Analizi (Upload)

POST /api/cvanalysis/analyze

Istek:
- Content-Type: multipart/form-data
- Body: files adinda bir veya birden fazla PDF

2. Mock CV Analizi

POST /api/cvanalysis/mock

Parametre:
- count (Query): Analizlenecek CV sayisi (default: 10, max: 100)

## Puanlama Kriterleri

Sistem her CV'yi 5 ana kritere gore 1-100 arasinda puanlandir.

1. Egitim Gecmisi (universityAndDepartment)
2. Yabancs Dil Yetkinligi (foreignLanguages)
3. Proje Deneyimi (projects)
4. Staj ve Sektör Tecrübesi (internships)
5. Yapay Zeka Yetkinligi (aiCompetency)

Genel Skor = (Egitim + Dil + Proje + Staj + AI) / 5

## Proje Mimarisi

Proje Clean Architecture prensiplerine uygun olarak tasarlanmistir.

YapayZekaCVAnalizi.WebAPI - ASP.NET Core arayuz
YapayZekaCVAnalizi.Application - Business logic
YapayZekaCVAnalizi.Domain - Entity'ler ve interfaces
YapayZekaCVAnalizi.Infrastructure - Veritabani ve external services

## Docker ile Kullanim

### Development

`ash
docker-compose up -d
`

### Production

`ash
docker-compose -f docker-compose.prod.yml --env-file .env.prod up -d
`

Detaylar icin DOCKER_README.md dosyasini inceleyin.

## Katkida Bulunma

1. Repoyu Fork edin
2. Feature branch'i olusturun: git checkout -b feature/YeniOzellik
3. Değişiklikleri commit edin: git commit -m "Yeni özellik: ..."
4. Branch'e push edin: git push origin feature/YeniOzellik
5. Pull Request aciniz

## Lisans

Bu proje MIT Lisansi altında yayimlanmistir.

## Iletişim ve Destek

Sorulariniz veya hata raporlari icin GitHub Issues'u kullanin:
https://github.com/alicanyucel06199206/YapayZekaCVAnalizi/issues
