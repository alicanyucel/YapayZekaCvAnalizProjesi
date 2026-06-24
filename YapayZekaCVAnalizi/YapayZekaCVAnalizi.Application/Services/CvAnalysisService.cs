using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.Extensions.Configuration;
using UglyToad.PdfPig;
using YapayZekaCVAnalizi.Application.Models;

namespace YapayZekaCVAnalizi.Application.Services
{
    public sealed class CvAnalysisService : ICvAnalysisService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;

        public CvAnalysisService(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _configuration = configuration;
        }

        public async Task<CvAnalysisResponse> AnalyzeAsync(IEnumerable<CvAnalysisInputFile> files, CancellationToken cancellationToken = default)
        {
            var items = files?.Where(static file => file is not null && file.Content is { Length: > 0 }).ToList() ?? [];

            if (items.Count == 0)
            {
                return new CvAnalysisResponse
                {
                    Status = "error",
                    ProcessedCVCount = 0,
                    TopCandidates = []
                };
            }

            var analyzedCandidates = new List<CvCandidateResult>();

            foreach (var file in items)
            {
                try
                {
                    var extractedText = await ExtractTextFromPdfAsync(file.Content, cancellationToken);
                    if (string.IsNullOrWhiteSpace(extractedText))
                    {
                        continue;
                    }

                    var detailedScores = await TryAnalyzeWithOllamaAsync(extractedText, file.FileName, cancellationToken)
                        ?? CreateFallbackScores(extractedText);

                    var averageScore = Math.Round((detailedScores.UniversityAndDepartment + detailedScores.ForeignLanguages + detailedScores.Projects + detailedScores.Internships + detailedScores.AiCompetency) / 5.0, 1);
                    var shortEvaluation = CreateShortEvaluation(detailedScores);
                    var candidateName = InferCandidateName(file.FileName, extractedText);

                    analyzedCandidates.Add(new CvCandidateResult
                    {
                        CandidateName = candidateName,
                        PdfFileName = file.FileName,
                        DetailedScores = detailedScores,
                        AverageScore = averageScore,
                        ShortEvaluation = shortEvaluation
                    });
                }
                catch
                {
                    var fallbackScores = CreateFallbackScores(string.Empty);
                    var averageScore = Math.Round((fallbackScores.UniversityAndDepartment + fallbackScores.ForeignLanguages + fallbackScores.Projects + fallbackScores.Internships + fallbackScores.AiCompetency) / 5.0, 1);

                    analyzedCandidates.Add(new CvCandidateResult
                    {
                        CandidateName = InferCandidateName(file.FileName, string.Empty),
                        PdfFileName = file.FileName,
                        DetailedScores = fallbackScores,
                        AverageScore = averageScore,
                        ShortEvaluation = "PDF içeriği okunamadı; sistem varsayılan değerlendirme kullandı."
                    });
                }
            }

            var rankedCandidates = analyzedCandidates
                .OrderByDescending(candidate => candidate.AverageScore)
                .ThenBy(candidate => candidate.CandidateName, StringComparer.OrdinalIgnoreCase)
                .Select((candidate, index) => new CvCandidateResult
                {
                    Rank = index + 1,
                    CandidateName = candidate.CandidateName,
                    PdfFileName = candidate.PdfFileName,
                    DetailedScores = candidate.DetailedScores,
                    AverageScore = candidate.AverageScore,
                    ShortEvaluation = candidate.ShortEvaluation
                })
                .ToList();

            return new CvAnalysisResponse
            {
                Status = "success",
                ProcessedCVCount = analyzedCandidates.Count,
                TopCandidates = rankedCandidates
            };
        }

        public async Task<CvAnalysisResponse> AnalyzeMockAsync(int count = 10, CancellationToken cancellationToken = default)
        {
            var mockFiles = (count >= 10)
                ? await GenerateMockCvsWithOllamaAsync(count, cancellationToken) ?? GenerateMockCvFiles(count).ToList()
                : GenerateMockCvFiles(count).ToList();

            return await AnalyzeAsync(mockFiles, cancellationToken);
        }

        private async Task<List<CvAnalysisInputFile>?> GenerateMockCvsWithOllamaAsync(int count, CancellationToken cancellationToken)
        {
            try
            {
                var baseUrl = _configuration["Ollama:BaseUrl"] ?? "http://localhost:11434";
                var model = _configuration["Ollama:Model"] ?? "llama3.2";
                var timeoutSeconds = int.TryParse(_configuration["Ollama:TimeoutSeconds"], out var timeout) ? timeout : 40;
                _httpClient.Timeout = TimeSpan.FromSeconds(timeoutSeconds);

                var prompt = BuildMockCvGenerationPrompt(count);
                var payload = new
                {
                    model,
                    prompt,
                    stream = false,
                    format = "json"
                };

                using var response = await _httpClient.PostAsJsonAsync($"{baseUrl.TrimEnd('/')}/api/generate", payload, cancellationToken);
                response.EnsureSuccessStatusCode();

                var responseContent = await response.Content.ReadAsStringAsync(cancellationToken);
                if (string.IsNullOrWhiteSpace(responseContent))
                {
                    return null;
                }

                using var document = JsonDocument.Parse(responseContent);
                var root = document.RootElement;

                if (root.TryGetProperty("response", out var responseProperty))
                {
                    var responseText = responseProperty.GetString();
                    if (!string.IsNullOrWhiteSpace(responseText))
                    {
                        var cleanedJson = CleanJsonPayload(responseText);
                        if (!string.IsNullOrWhiteSpace(cleanedJson))
                        {
                            try
                            {
                                var cvs = JsonSerializer.Deserialize<List<MockCvProfile>>(cleanedJson, new JsonSerializerOptions
                                {
                                    PropertyNameCaseInsensitive = true
                                });

                                if (cvs is not null && cvs.Count > 0)
                                {
                                    var mockFiles = new List<CvAnalysisInputFile>();
                                    for (var index = 0; index < cvs.Count; index++)
                                    {
                                        var cv = cvs[index];
                                        if (string.IsNullOrWhiteSpace(cv.Name))
                                        {
                                            cv.Name = $"Candidate {index + 1}";
                                        }
                                        var fileName = $"ai_cv_{index + 1:00}_{cv.Name.Replace(" ", "_").ToLowerInvariant()}.pdf";
                                        var cvContent = FormatMockCvContent(cv);
                                        var pdfContent = BuildMockPdfContent(cvContent);
                                        mockFiles.Add(new CvAnalysisInputFile(fileName, pdfContent));
                                    }
                                    return mockFiles;
                                }
                            }
                            catch (JsonException)
                            {
                                return null;
                            }
                        }
                    }
                }
            }
            catch
            {
                
            }

            return null;
        }

        private static string BuildMockCvGenerationPrompt(int count)
        {
            var prompt = new StringBuilder();
            prompt.AppendLine("İnsan Kaynakları uzmanı olarak, değişen tecrübe seviyelerindeki yazılım geliştirme adayları için gerçekçi özgeçmiş profilleri üretiyor.");
            prompt.AppendLine($"Tam olarak {count} ÇEŞITLÜ özgeçmiş profili geçerli JSON formatında oluştur. Tecrübe seviyesi, yetenekler, diller, eğitim ve geçmişte çeşitlilik sağla.");
            prompt.AppendLine();
            prompt.AppendLine("Each profile MUST include:");
            prompt.AppendLine("- name: Turkish or international first and last name (realistic)");
            prompt.AppendLine("- university: Real Turkish or international university name (e.g., Istanbul Technical University, METU, Boğaziçi, Bilkent, KOÇ, MIT, Stanford)");
            prompt.AppendLine("- degree: Technical degree (Computer Engineering, Software Engineering, Computer Science, Information Technology, Data Science, Mathematical Engineering)");
            prompt.AppendLine("- graduationYear: Between 2015 and 2024 (mix recent graduates with experienced developers)");
            prompt.AppendLine("- languages: Dil yetkinliklerinin göstergesi. Format: 'Dil Seviye' (örn., 'Türkçe Anadil', 'İngilizce C2', 'İngilizce B2', 'Almanca B1')");
            prompt.AppendLine("  İçer: Türkçe (Türkçe anadil olmadıkça), İngilizce (her zaman İngilizce seviyesini ekle) ve isteğe bağlı diğer diller");
            prompt.AppendLine("- experience: İLGİLİ iş deneyimi veya staj açıklayan 25-50 kelimelik metin (iş unvanı, şirket, süresi, sorumluluklar)");
            prompt.AppendLine("  Örnekler: 'Microsoft'te Backend Geliştirici 2+ yıl. .NET, Azure, Microservices kullandı.'");
            prompt.AppendLine("  Şirket itibarını, yılları ve teknik sorumlulukları ekle. Bazı profiller mezun düzeyinde olabilir.");
            prompt.AppendLine("- skills: Virgülle ayrılmış 8-15 teknik beceri listesi (örn., 'C#, .NET Core, SQL Server, Azure, Docker, Kubernetes, Git, REST APIs')");
            prompt.AppendLine("  İçer: Programlama dilleri, çatılar, veritabanları, bulut platformları, DevOps araçları, yumuşak beceriler karışımı");
            prompt.AppendLine("- projects: GERÇEK SES VERİCİ üniversite projeleri, açık kaynak katkıları veya kişisel projeleri açıklayan 2-3 satır");
            prompt.AppendLine("  Örnek: 'Üniversite mezuniyet projesi için React ve Node.js ile e-ticaret platformu inşa et. Heroku'ya deploy et. Kimlik doğrulamalı RESTful API geliştir.'");
            prompt.AppendLine("  İçer: proje türü, kullanılan teknolojiler, öğrenilen beceriler veya etki");
            prompt.AppendLine("- certifications: İsteğe bağlı (string veya null). Örnekler: 'Azure Administrator Sertifikalı', 'AWS Solutions Architect', 'Kubernetes CKA', 'Google Cloud Associate Engineer'");
            prompt.AppendLine();
            prompt.AppendLine("ÇEŞİTLİLİK GEREKSİNİMLERİ:");
            prompt.AppendLine("- Tecrübe seviyelerinin karışımını oluştur: yeni mezunlar (2023-2024), junior (1-3 yıl), orta seviye (3-7 yıl), kıdemli (7+ yıl)");
            prompt.AppendLine("- Eğitim kalitesini değiştir: üst düzey üniversiteler (İTÜ, ODTÜ, Boğaziçi vb.), iyi üniversiteler, uluslararası üniversiteler, karışım");
            prompt.AppendLine("- Dil yetkinliğini değiştir: bazıları akıcı İngilizce, bazıları B2/B1, bazıları birden fazla dile sahip");
            prompt.AppendLine("- Teknik odağı değiştir: backend, frontend, full-stack, DevOps, veri bilimi, mobil, bulut mühendisleri");
            prompt.AppendLine("- Yapay Zeka/ML maruziyetini değiştir: bazıları YZ/ML projeleriyle, bazıları olmadan, bazıları sadece meraklı");
            prompt.AppendLine("- Bazı profiller güçlü (yüksek potansiyel), bazıları orta, bazıları ortanın altı ama gerçekçi");
            prompt.AppendLine();
            prompt.AppendLine("KRİTİK KURALLAR:");
            prompt.AppendLine("1. SADECE geçerli JSON dizisini döndür, markdown yok, açıklama yok, fazladan metin yok");
            prompt.AppendLine("2. Yanıtın GEÇERLİ, ayrıştırılabilir JSON olduğundan emin ol");
            prompt.AppendLine("3. Her profil BAŞLICA gerekli alanları içermeli (name, university, degree, graduationYear, languages, experience, skills, projects, isteğe bağlı certifications)");
            prompt.AppendLine("4. 'languages' dizi dizisi olmalı");
            prompt.AppendLine("5. Sertifikalar boşsa null veya boş dize kullan");
            prompt.AppendLine("6. Deneyim, yetenekler, projelerin gerçekçi ve ayrıntılı olduğundan emin ol (genel yer tutucu değil)");
            prompt.AppendLine("7. Teknoloji seçimlerinin tecrübe seviyesiyle uyumlu olduğundan emin ol (juniorlar çatıları bahseder, kıdemliler mimari bahseder)");
            prompt.AppendLine();
            prompt.AppendLine("SADECE GEÇERLİ JSON DİZİSİ İLE YANIT VER, [ İLE BAŞLAŞTIRIR VE ] İLE BİTER, BAŞKA METİN YOK:");
            return prompt.ToString();
        }

        private static string FormatMockCvContent(MockCvProfile cv)
        {
            var content = new StringBuilder();
            content.AppendLine($"Ad: {cv.Name}");
            content.AppendLine($"Üniversite: {cv.University}");
            content.AppendLine($"Derece: {cv.Degree}");
            content.AppendLine($"Mezuniyet Yılı: {cv.GraduationYear}");
            content.AppendLine("Diller:");
            if (cv.Languages is not null)
            {
                foreach (var lang in cv.Languages)
                {
                    content.AppendLine($"  - {lang}");
                }
            }
            content.AppendLine($"İş Deneyimi: {cv.Experience}");
            content.AppendLine($"Yetenekler: {cv.Skills}");
            content.AppendLine($"Projeler: {cv.Projects}");
            if (!string.IsNullOrWhiteSpace(cv.Certifications))
            {
                content.AppendLine($"Sertifikalar: {cv.Certifications}");
            }
            return content.ToString();
        }

        private sealed class MockCvProfile
        {
            public string? Name { get; set; }
            public string? University { get; set; }
            public string? Degree { get; set; }
            public int GraduationYear { get; set; } = 2023;
            public List<string>? Languages { get; set; }
            public string? Experience { get; set; }
            public string? Skills { get; set; }
            public string? Projects { get; set; }
            public string? Certifications { get; set; }
        }

        private static IEnumerable<CvAnalysisInputFile> GenerateMockCvFiles(int count)
        {
            var random = Random.Shared;

            var firstNames = new[] { "Ahmet", "Mehmet", "Fatih", "Emre", "Ozgur", "Burak", "Kaan", "Caner", "Deniz", "Ayse", "Simge", "Elif", "Nisa", "Zeynep", "Seda", "Yasmin", "Tugba", "Hande", "Ilker", "Serhan" };
            var lastNames = new[] { "Yilmaz", "Karaca", "Ozdemir", "Arslan", "Demir", "Sahin", "Aktas", "Cakir", "Bas", "Gunes", "Turkmen", "Kaya", "Turker", "Yildirim", "Ozturk", "Gumus", "Ucar", "Dinc", "Tunc", "Aydin" };

            var universities = new[] { "Istanbul Technical University", "Middle East Technical University", "Bogazici University", "Ankara University", "Ege University", "Marmara University", "Istanbul University", "Sabanci University", "Bilkent University", "Koç University" };
            var departments = new[] { "Computer Engineering", "Software Engineering", "Computer Science", "Information Technology", "Data Science", "Electrical Engineering", "Automation Engineering", "Electronics Engineering", "Industrial Engineering", "Mathematical Engineering" };
            var graduationYears = new[] { 2018, 2019, 2020, 2021, 2022, 2023, 2024 };

            var companies = new[] { "Microsoft", "Google", "Amazon", "Apple", "Meta", "Netflix", "Spotify", "Uber", "Airbnb", "GitHub", "GitLab", "JetBrains", "Red Hat", "IBM", "Intel", "NVIDIA", "Accenture", "Deloitte", "EY", "PwC", "Fintech Startup", "E-commerce Company", "SaaS Platform", "Consulting Firm", "Tech Unicorn" };

            var skills = new[] {
                "C#", "Java", "Python", "JavaScript", "TypeScript", "Go", "Rust", "PHP", "Ruby", "Kotlin",
                ".NET", ".NET Core", "Spring Boot", "Django", "Flask", "React", "Angular", "Vue.js", "Node.js", "Express",
                "Docker", "Kubernetes", "AWS", "Azure", "GCP", "Linux", "Git", "CI/CD", "Jenkins", "GitHub Actions",
                "SQL", "PostgreSQL", "MongoDB", "Redis", "Elasticsearch", "GraphQL", "REST APIs", "Microservices", "SOA", "Message Queues",
                "Machine Learning", "Deep Learning", "TensorFlow", "PyTorch", "NLP", "Computer Vision", "LLM", "Data Analysis", "ETL", "Analytics",
                "UI/UX Design", "Figma", "Web Design", "Mobile Design", "Responsive Design", "Accessibility", "SEO", "A/B Testing"
            };

            var languages = new[] { "Turkish Native", "English C2", "English C1", "English B2", "English B1", "German B1", "Spanish B1", "French A2", "Chinese A1", "Japanese A1" };

            var internshipTypes = new[] { "Backend Dev Internship", "Frontend Dev Internship", "Full-stack Internship", "DevOps Internship", "Data Science Internship", "ML Engineering Internship", "QA Internship", "Security Internship", "Cloud Engineering Internship" };

            var experienceLevels = new[] { "Intern", "Junior Developer", "Mid-level Developer", "Senior Developer", "Tech Lead", "Architect" };
            var projectTypes = new[] { "E-commerce Platform", "Social Media App", "Analytics Dashboard", "Mobile App", "Web Application", "CLI Tool", "Library/SDK", "Microservice", "Data Pipeline", "Real-time Chat System" };

            for (var index = 0; index < count; index++)
            {
                var firstName = firstNames[random.Next(firstNames.Length)];
                var lastName = lastNames[random.Next(lastNames.Length)];
                var name = $"{firstName} {lastName}";

                var university = universities[random.Next(universities.Length)];
                var department = departments[random.Next(departments.Length)];
                var graduationYear = graduationYears[random.Next(graduationYears.Length)];

                var selectedSkills = new List<string>();
                for (var i = 0; i < random.Next(4, 9); i++)
                {
                    var skill = skills[random.Next(skills.Length)];
                    if (!selectedSkills.Contains(skill))
                        selectedSkills.Add(skill);
                }

                var selectedLanguages = new List<string>();
                for (var i = 0; i < random.Next(1, 3); i++)
                {
                    var lang = languages[random.Next(languages.Length)];
                    if (!selectedLanguages.Contains(lang))
                        selectedLanguages.Add(lang);
                }

                var hasExperience = random.Next(2) == 0;
                var experienceText = "";
                if (hasExperience)
                {
                    var company = companies[random.Next(companies.Length)];
                    var level = experienceLevels[random.Next(experienceLevels.Length)];
                    var years = random.Next(1, 6);
                    experienceText = $"Worked as {level} at {company} for {years} year(s). ";
                }

                var internship = internshipTypes[random.Next(internshipTypes.Length)];
                var project1 = projectTypes[random.Next(projectTypes.Length)];
                var project2 = projectTypes[random.Next(projectTypes.Length)];

                var cvContent = $@"ÖZGEÇMIŞ

Ad: {name}
Üniversite: {university}
Bölüm: {department}
Mezuniyet Yılı: {graduationYear}

Yetenekler: {string.Join(", ", selectedSkills)}

Diller: {string.Join(", ", selectedLanguages)}

Deneyim:
{experienceText}Lider teknoloji şirketinde {internship} tamamlandı.

Projeler:
- {project1}: Geliştirip üretime yayımlandı
- {project2}: Ekip işbirliğiyle geliştirildi

Sertifikalar:
- Bulut Bilişim Temelleri
- Çevik Yazılım Geliştirme Uygulamaları
- Veri Bilimi Temeleri

GitHub Profili:
Açık kaynak projelere {random.Next(10, 500)} yıldız toplamıyla katkı sağlayan katılımcı.

Özet:
{department.ToLower()} alanında odaklanmış tutkulu yazılım geliştirici. {selectedSkills[0]} ve {selectedSkills[1]} konularında güçlü temel. {(random.Next(2) == 0 ? "Yapay Zeka/Makine Öğrenmesi" : "Bulut tabanlı geliştirme")} alanında büyümek için çaba göstermekte.";

                var fileName = $"cv_{index + 1:00}_{name.Replace(" ", "_").ToLowerInvariant()}.pdf";
                var pdfContent = BuildMockPdfContent(cvContent);
                yield return new CvAnalysisInputFile(fileName, pdfContent);
            }
        }

        private static byte[] BuildMockPdfContent(string text)
        {

            return Encoding.UTF8.GetBytes(text);
        }

        private Task<string> ExtractTextFromPdfAsync(byte[] content, CancellationToken cancellationToken)
        {
            try
            {

                try
                {
                    var text = Encoding.UTF8.GetString(content);
                    if (text.StartsWith("ÖZGEÇMIŞ") || text.StartsWith("Ad:"))
                    {
                        return Task.FromResult(text);
                    }
                }
                catch
                {

                }
                using var stream = new MemoryStream(content);
                using var document = PdfDocument.Open(stream);
                var builder = new StringBuilder();

                foreach (var page in document.GetPages())
                {
                    builder.AppendLine(page.Text);
                }

                return Task.FromResult(builder.ToString());
            }
            catch
            {
                return Task.FromResult(string.Empty);
            }
        }

        private async Task<DetailedScores?> TryAnalyzeWithOllamaAsync(string cvText, string fileName, CancellationToken cancellationToken)
        {
            try
            {
                var baseUrl = _configuration["Ollama:BaseUrl"] ?? "http://localhost:11434";
                var model = _configuration["Ollama:Model"] ?? "llama3.2";
                var timeoutSeconds = int.TryParse(_configuration["Ollama:TimeoutSeconds"], out var timeout) ? timeout : 40;
                _httpClient.Timeout = TimeSpan.FromSeconds(timeoutSeconds);

                var prompt = BuildPrompt(cvText, fileName);
                var payload = new
                {
                    model,
                    prompt,
                    stream = false,
                    format = "json"
                };

                using var response = await _httpClient.PostAsJsonAsync($"{baseUrl.TrimEnd('/')}/api/generate", payload, cancellationToken);
                response.EnsureSuccessStatusCode();

                var responseContent = await response.Content.ReadAsStringAsync(cancellationToken);
                using var document = JsonDocument.Parse(responseContent);
                var root = document.RootElement;

                if (root.TryGetProperty("response", out var responseProperty))
                {
                    var responseText = responseProperty.GetString();
                    if (!string.IsNullOrWhiteSpace(responseText))
                    {
                        var cleanedJson = CleanJsonPayload(responseText);
                        if (!string.IsNullOrWhiteSpace(cleanedJson))
                        {
                            var scores = JsonSerializer.Deserialize<DetailedScores>(cleanedJson, new JsonSerializerOptions
                            {
                                PropertyNameCaseInsensitive = true
                            });

                            if (scores is not null)
                            {
                                return NormalizeScores(scores);
                            }
                        }
                    }
                }
            }
            catch
            {

            }

            return null;
        }

        private static DetailedScores CreateFallbackScores(string cvText)
        {
            var normalizedText = cvText.ToLowerInvariant();

            var universityScore = 40; 
            if (ContainsKeywords(normalizedText, new[] { "istanbul technical", "metu", "boğaziçi", "sabanci", "bilkent", "koç university" }))
                universityScore = 85; 
            else if (ContainsKeywords(normalizedText, new[] { "stanford", "mit", "berkeley", "caltech", "harvard", "oxford", "cambridge" }))
                universityScore = 90; 
            else if (ContainsKeywords(normalizedText, new[] { "university", "üniversite", "bachelor", "master", "degree", "diploma" }))
                universityScore += 20;

            if (ContainsKeywords(normalizedText, new[] { "computer", "software", "engineering", "computer science", "information technology", "data science", "automation" }))
                universityScore += 25;

            var languageScore = 35; 
            if (ContainsKeywords(normalizedText, new[] { "english c2", "fluent english", "native english" }))
                languageScore = 95;
            else if (ContainsKeywords(normalizedText, new[] { "english c1", "professional english" }))
                languageScore = 85;
            else if (ContainsKeywords(normalizedText, new[] { "english b2", "upper intermediate" }))
                languageScore = 75;
            else if (ContainsKeywords(normalizedText, new[] { "english b1", "business english", "intermediate english" }))
                languageScore = 65;
            else if (ContainsKeywords(normalizedText, new[] { "english", "c1", "c2", "b1", "b2" }))
                languageScore = 55;

            if (ContainsKeywords(normalizedText, new[] { "german", "french", "spanish", "chinese", "russian", "japanese", "arabic" }))
                languageScore = Math.Min(languageScore + 10, 100);
            var projectScore = 30;
            var projectKeywords = new[] { "project", "github", "open source", "repository", "gitlab", "bitbucket", 
                                  "microservice", "api", "backend", "frontend", "full-stack", "deployment", 
                                  "docker", "kubernetes", "devops", "architecture", "rest api", "graphql", 
                                  "web application", "mobile app", "react", "angular", "vue", "node", "express",
                                  ".net", "java", "python", "golang", "rust", "aws", "azure", "gcp" };

            var projectCount = CountKeywordOccurrences(normalizedText, projectKeywords);
            if (projectCount > 15) projectScore = 90;
            else if (projectCount > 10) projectScore = 80;
            else if (projectCount > 7) projectScore = 70;
            else if (projectCount > 4) projectScore = 60;
            else if (projectCount > 2) projectScore = 50;

            var internshipScore = 35; 
            var experienceKeywords = new[] { "internship", "staj", "trainee", "praktik", "junior", "senior", "developer", 
                                     "engineer", "microsoft", "google", "amazon", "apple", "meta", "netflix", 
                                     "spotify", "uber", "work experience", "employed", "position", "role",
                                     "team lead", "contractor", "freelance" };

            if (ContainsKeywords(normalizedText, new[] { "microsoft", "google", "amazon", "apple", "meta" }))
                internshipScore = 85;
            else if (ContainsKeywords(normalizedText, new[] { "netflix", "spotify", "uber", "airbnb", "github", "jetbrains", "intern" }))
                internshipScore = 75;
            else
                internshipScore += CountKeywordOccurrences(normalizedText, experienceKeywords);

            var aiScore = 30; 
            var aiKeywords = new[] { "artificial intelligence", "ai", "machine learning", "deep learning", "llm", 
                             "ollama", "pytorch", "tensorflow", "keras", "nlp", "natural language", 
                             "computer vision", "opencv", "object detection", "neural network", 
                             "scikit-learn", "pandas", "numpy", "data science", "data analysis",
                             "classification", "regression", "model training", "ml pipeline", "ai model" };

            var aiCount = CountKeywordOccurrences(normalizedText, aiKeywords);
            if (aiCount > 15) aiScore = 90;
            else if (aiCount > 10) aiScore = 85;
            else if (aiCount > 6) aiScore = 75;
            else if (aiCount > 3) aiScore = 60;
            else if (aiCount > 0) aiScore = 45;

            return NormalizeScores(new DetailedScores
            {
                UniversityAndDepartment = Clamp(universityScore),
                ForeignLanguages = Clamp(languageScore),
                Projects = Clamp(projectScore),
                Internships = Clamp(internshipScore),
                AiCompetency = Clamp(aiScore)
            });
        }

        private static bool ContainsKeywords(string text, IEnumerable<string> keywords)
        {
            return keywords.Any(keyword => text.Contains(keyword, StringComparison.Ordinal));
        }

        private static int CountKeywordOccurrences(string text, IEnumerable<string> keywords)
        {
            var score = 0;
            foreach (var keyword in keywords)
            {
                if (text.Contains(keyword, StringComparison.Ordinal))
                    score += 5;
            }
            return score;
        }

        private static DetailedScores NormalizeScores(DetailedScores scores)
        {
            return new DetailedScores
            {
                UniversityAndDepartment = Clamp(scores.UniversityAndDepartment),
                ForeignLanguages = Clamp(scores.ForeignLanguages),
                Projects = Clamp(scores.Projects),
                Internships = Clamp(scores.Internships),
                AiCompetency = Clamp(scores.AiCompetency)
            };
        }

        private static int Clamp(int value) => Math.Max(1, Math.Min(100, value));

        private static string BuildPrompt(string cvText, string fileName)
        {
            var prompt = new StringBuilder();
            prompt.AppendLine("Yazılım geliştirme pozisyonları için uzman işe alım değerlendirmecisi olarak davran.");
            prompt.AppendLine("Sağlanan özgeçmiş metnini analiz et ve SADECE geçerli bir JSON nesnesi döndür (markdown yok, fazla metin yok).");
            prompt.AppendLine();
            prompt.AppendLine("JSON biçimi döndür:");
            prompt.AppendLine("{\"universityAndDepartment\": <skor>, \"foreignLanguages\": <skor>, \"projects\": <skor>, \"internships\": <skor>, \"aiCompetency\": <skor>}");
            prompt.AppendLine();
            prompt.AppendLine("PUANLAMA RUBRIK'İ (Her kriter 1-100):");
            prompt.AppendLine();
            prompt.AppendLine("1. universityAndDepartment (Üniversite & Eğitim İlgisi):");
            prompt.AppendLine("   Skor 90-100: En iyi Türk üniversitesi (İTÜ, ODTÜ, Boğaziçi, Sabancı, Bilkent) veya denği uluslararası üniversiteden Bilgisayar Bilimleri/Yazılım Mühendisliği/ilgili alandan mezun.");
            prompt.AppendLine("   Skor 75-89: İyi üniversite ve ilgili teknik derece; yazılım geliştirme için katı eğitim temeli.");
            prompt.AppendLine("   Skor 60-74: Orta eğitim geçmişi; kendi kendini yetiştirmiş unsurlar veya bootcamp-kazanılmış beceriler belirtilmiş.");
            prompt.AppendLine("   Skor 40-59: Daha az geleneksel eğitim yolu veya alakasız alan; sınırlı yazılım geliştirme temeli gösterilmiş.");
            prompt.AppendLine("   Skor 1-39: Resmi teknik eğitim yok; rol için ciddi eğitim kimliği eksikliği.");
            prompt.AppendLine();
            prompt.AppendLine("2. foreignLanguages (Yabancı Dil Yetkinliği):");
            prompt.AppendLine("   Skor 90-100: Akıcı İngilizce (C2/C1) veya yüksek yetkinlik düzeyinde birden fazla dil (B2+). Anadil seviyesinde veya yakın.");
            prompt.AppendLine("   Skor 75-89: Güçlü İngilizce (B2/C1) profesyonel kullanım kanıtı veya ek dil yetkinliği.");
            prompt.AppendLine("   Skor 60-74: Orta İngilizce (B1/B2) gösterilmiş; uluslararası ortamlarda çalışabilir.");
            prompt.AppendLine("   Skor 40-59: Temel İngilizce (A2/B1) belirtilmiş; yüksek basınçlı durumlarda iletişim sınırlı olabilir.");
            prompt.AppendLine("   Skor 1-39: Yabancı dil becerisi minimum veya belirtilmemiş; uluslararası bağlamda çalışamama ihtimali.");
            prompt.AppendLine();
            prompt.AppendLine("3. projects (Proje Deneyimi & Portfolio):");
            prompt.AppendLine("   Skor 90-100: Net teknik derinlikle birden fazla (3+) önemli proje (microservices, API'lar, full-stack uygulamalar). GitHub/portfolio 50+ yıldız veya güçlü katk‌ılar. Ger‌çek dünyadıa deploy edilen uygulamalar.");
            prompt.AppendLine("   Skor 75-89: 2-3 iyi belgelenmi‌ş proje makul teknik karmaşı‌klı‌kla. Baz‌ı açı‌k kaynak katk‌ılar‌ı veya görünür portfolio.");
            prompt.AppendLine("   Skor 60-74: 1-2 proje belirtilmi‌ş; orta karmaşı‌klı‌k (web/mobil uygulamalar); sı‌nı‌rlı‌ portfolio kan‌ıtı‌.");
            prompt.AppendLine("   Skor 40-59: Minimal proje deneyimi belirtilmiş; çoğunlukla akademik ödevler veya önemsiz uygulamalar.");
            prompt.AppendLine("   Skor 1-39: Proje veya portfolio yok; sadece kurslar belirtilmiş veya pratik geliştirme işinin kanıtı yok.");
            prompt.AppendLine();
            prompt.AppendLine("4. internships (Staj & Sektör Deneyimi):");
            prompt.AppendLine("   Skor 90-100: 2+ kurumsal staj sayg‌ında teknoloji şi‌rketlerinde (FAANG, Microsoft, vb.) veya önemli sektör rolleri‌. Net sorumluluk ve teknik büyüme gösterilmi‌ş.");
            prompt.AppendLine("   Skor 75-89: 1-2 kalitelli staj kurulu‌ş teknoloji/yazı‌lı‌m şi‌rketlerinde ilgili‌ sorumluluklar.");
            prompt.AppendLine("   Skor 60-74: 1 ilgili‌ staj veya junior rol; temel sektör maruziyeti‌ ve profesyonel süreçler anlay‌ı‌şı‌.");
            prompt.AppendLine("   Skor 40-59: Sı‌nı‌rlı‌ veya belirsiz staj deneyimi‌; yazı‌lı‌m geliştirme rolleriyle minimal ilgisi‌.");
            prompt.AppendLine("   Skor 1-39: Staj veya sektör deneyimi‌ belirtilmemi‌ş; tamamen akademik geçmi‌ş.");
            prompt.AppendLine();
            prompt.AppendLine("5. aiCompetency (Yapay Zeka/ML Bilgisi‌ & Deneyimi‌):");
            prompt.AppendLine("   Skor 90-100: Güçlü YZ/ML uzmanlı‌ğı‌ gösterilmi‌ş: TensorFlow/PyTorch projeleri‌, NLP, Bilgisayar Görü‌şü, LLM i‌şi‌ veya üretim YZ sistemleri‌. Yay‌ı‌nlanmı‌ş veya önemli‌ katk‌ılar.");
            prompt.AppendLine("   Skor 75-89: Kat‌ı‌ YZ/ML bilgisi‌: ML kütüphaneleri‌ni‌ kullanan 1-2 proje, YZ/ML kursları‌ veya popüler modellerle uygulamalı‌ deneyim.");
            prompt.AppendLine("   Skor 60-74: Orta YZ/ML i‌lgisi‌: Baz‌ı‌ kurs projeleri‌ veya ML kavramları‌ ve kütüphaneleriyle (scikit-learn, TensorFlow) temel tanı‌şı‌klı‌k.");
            prompt.AppendLine("   Skor 40-59: Temel veya teorik YZ bilgisi‌; minimal pratik deneyim; merakla i‌lgili‌ söylemler somut i‌şi‌ olmayan.");
            prompt.AppendLine("   Skor 1-39: YZ/ML deneyim veya bilgisi‌ yok; i‌lgili‌ teknoloji‌ veya projelerin belirtilmesi‌ yok.");
            prompt.AppendLine();
            prompt.AppendLine("KATI KURALLAR:");
            prompt.AppendLine("- SADECE ge‌çerli‌ JSON nesnesi‌ ile yan‌ıt ver, başka metin yok.");
            prompt.AppendLine("- Her skor 1'den 100'e bir tam sayı‌ olmalı‌dı‌r.");
            prompt.AppendLine("- Açı‌klamalar, markdown bi‌çimlendirme veya JSON nesnesi‌ dı‌şı‌nda herhangi bi‌r metin ekleme.");
            prompt.AppendLine($"- CV Kaynağı‌: {fileName}");
            prompt.AppendLine();
            prompt.AppendLine("ADAY ÖZGEÇMI‌ŞI‌:");
            prompt.AppendLine("---");
            prompt.AppendLine(cvText);
            prompt.AppendLine("---");
            prompt.AppendLine();
            prompt.AppendLine("SADECE JSON ile Yan‌ıt Ver (ge‌çerli‌ JSON nesnesi‌, başka hi‌ç bi‌r şey yok):");
            return prompt.ToString();
        }

        private static string CleanJsonPayload(string responseText)
        {
            if (string.IsNullOrWhiteSpace(responseText))
            {
                return string.Empty;
            }

            var trimmed = responseText.Trim();
            if (trimmed.StartsWith('"') && trimmed.EndsWith('"'))
            {
                trimmed = JsonSerializer.Deserialize<string>(trimmed) ?? string.Empty;
            }

            var start = trimmed.IndexOf('{');
            var end = trimmed.LastIndexOf('}');
            if (start >= 0 && end > start)
            {
                trimmed = trimmed[start..(end + 1)];
            }

            return trimmed;
        }

        private static string CreateShortEvaluation(DetailedScores scores)
        {
            var average = (scores.UniversityAndDepartment + scores.ForeignLanguages + scores.Projects + scores.Internships + scores.AiCompetency) / 5.0;
            var strengths = new List<string>();
            var weaknesses = new List<string>();
            if (scores.UniversityAndDepartment >= 80) strengths.Add("güçlü akademik geçmiş");
            if (scores.ForeignLanguages >= 80) strengths.Add("mükemmel dil yetkinliği");
            if (scores.Projects >= 80) strengths.Add("etkileyici proje portföyü");
            if (scores.Internships >= 80) strengths.Add("katı sektör deneyimi");
            if (scores.AiCompetency >= 80) strengths.Add("güçlü Yapay Zeka/ML uzmanlığı");
            if (scores.UniversityAndDepartment < 50) weaknesses.Add("sınırlı eğitim kimliği");
            if (scores.ForeignLanguages < 50) weaknesses.Add("dil engelleri olabilir");
            if (scores.Projects < 50) weaknesses.Add("daha fazla proje deneyimi gerekli");
            if (scores.Internships < 50) weaknesses.Add("sektör deneyimi eksik");
            if (scores.AiCompetency < 50) weaknesses.Add("YZ/ML bilgisi gelişim gerektiriyor");

            return average >= 85
                ? $"Aday olağanüstü potansiyel gösteriyor. {string.Join(", ", strengths.Count > 0 ? strengths.Take(2) : new[] { "Dengeli profil" })}. İleri düzey roller için hazır."
                : average >= 75
                    ? $"Güvenilir aday dengeli yetenekler sunuyor. {string.Join(", ", strengths.Count > 0 ? strengths.Take(2) : new[] { "İyi temeller" })}. Bazı gelişim alanları tespit edildi."
                    : average >= 65
                        ? $"Aday temel yeteneklere sahip. Ana güçlü yönler: {(strengths.Count > 0 ? strengths[0] : "temel yetkinlik")}. İyileştirilecek alanlar: {(weaknesses.Count > 0 ? weaknesses[0] : "teknik derinlik")}."
                        : average >= 50
                            ? $"Rol için sınırlı profil. {string.Join(", ", weaknesses.Count > 0 ? weaknesses.Take(2) : new[] { "Gelişim gerekli" })}."
                            : "Aday bu pozisyon için gerekli niteliklere sahip değil. Önemli beceri geliştirme gerekli.";
        }

        private static string InferCandidateName(string fileName, string cvText)
        {
            var text = string.IsNullOrWhiteSpace(cvText) ? string.Empty : cvText;
            var adMatch = Regex.Match(text, @"(?im)^Ad:\s*(.+?)$", RegexOptions.Multiline);
            if (adMatch.Success)
            {
                var name = adMatch.Groups[1].Value.Trim();
                if (!string.IsNullOrWhiteSpace(name))
                    return name;
            }
            var nameMatch = Regex.Match(text, @"(?im)^Name:\s*(.+?)$", RegexOptions.Multiline);
            if (nameMatch.Success)
            {
                var name = nameMatch.Groups[1].Value.Trim();
                if (!string.IsNullOrWhiteSpace(name))
                    return name;
            }

            var match = Regex.Match(text, @"(?im)\b([A-ZÇĞIÖŞÜ][a-zçğıöşü]+(?:\s+[A-ZÇĞIÖŞÜ][a-zçğıöşü]+){1,2})\b");
            if (match.Success)
            {
                return match.Groups[1].Value;
            }
            var candidateName = Path.GetFileNameWithoutExtension(fileName);
            return string.IsNullOrWhiteSpace(candidateName) ? "Aday" : candidateName.Replace("_", " ");
        }
    }
}
