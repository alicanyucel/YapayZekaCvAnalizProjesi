using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace YapayZekaCVAnalizi.Application.Services
{
    public sealed class OllamaInitializationService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;
        private readonly ILogger<OllamaInitializationService> _logger;

        public OllamaInitializationService(HttpClient httpClient, IConfiguration configuration, ILogger<OllamaInitializationService> logger)
        {
            _httpClient = httpClient;
            _configuration = configuration;
            _logger = logger;
        }

        public async Task InitializeAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                var baseUrl = _configuration["Ollama:BaseUrl"] ?? "http://localhost:11434";
                var model = _configuration["Ollama:Model"] ?? "llama3.2";
                var timeoutSeconds = int.TryParse(_configuration["Ollama:TimeoutSeconds"], out var timeout) ? timeout : 40;

                _httpClient.Timeout = TimeSpan.FromSeconds(Math.Max(timeoutSeconds, 120));

                _logger.LogInformation("Checking Ollama connection at {BaseUrl}...", baseUrl);

                using var response = await _httpClient.GetAsync($"{baseUrl.TrimEnd('/')}/api/tags", cancellationToken);

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning("Ollama server not responding with success. Status: {StatusCode}", response.StatusCode);
                    return;
                }

                var content = await response.Content.ReadAsStringAsync(cancellationToken);
                using var document = JsonDocument.Parse(content);
                var root = document.RootElement;

                if (root.TryGetProperty("models", out var modelsArray))
                {
                    var hasModel = false;
                    foreach (var modelElement in modelsArray.EnumerateArray())
                    {
                        if (modelElement.TryGetProperty("name", out var nameProperty))
                        {
                            var modelName = nameProperty.GetString();
                            if (modelName?.Contains(model) == true)
                            {
                                hasModel = true;
                                _logger.LogInformation("Model {Model} is already loaded in Ollama.", model);
                                break;
                            }
                        }
                    }

                    if (!hasModel)
                    {
                        _logger.LogInformation("Model {Model} not found. Attempting to pull from Ollama...", model);
                        await PullModelAsync(baseUrl, model, cancellationToken);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Ollama initialization failed. AI-powered analysis will not be available. Falling back to keyword-based scoring.");
            }
        }

        private async Task PullModelAsync(string baseUrl, string model, CancellationToken cancellationToken)
        {
            try
            {
                _logger.LogInformation("Pulling model {Model}...", model);

                var payload = new { name = model };

                using var response = await _httpClient.PostAsJsonAsync(
                    $"{baseUrl.TrimEnd('/')}/api/pull",
                    payload,
                    cancellationToken);

                if (response.IsSuccessStatusCode)
                {
                    _logger.LogInformation("Model {Model} pulled successfully.", model);
                }
                else
                {
                    _logger.LogWarning("Failed to pull model {Model}. Status: {StatusCode}", model, response.StatusCode);
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to pull model {Model}.", model);
            }
        }
    }
}
