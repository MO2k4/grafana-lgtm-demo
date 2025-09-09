using System.Text.Json;

namespace OpenTelemetryDemo.Services;

public class ExternalApiService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<ExternalApiService> _logger;

    public ExternalApiService(HttpClient httpClient, ILogger<ExternalApiService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<string> GetRandomJokeAsync()
    {
        try
        {
            _logger.LogInformation("Fetching random joke from external API");

            var response = await _httpClient.GetAsync(
                "https://official-joke-api.appspot.com/random_joke"
            );
            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();
            _logger.LogInformation("Successfully fetched joke");

            return content;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to fetch joke from external API");
            return JsonSerializer.Serialize(
                new
                {
                    setup = "Why did the developer go broke?",
                    punchline = "Because they used up all their cache!",
                }
            );
        }
    }

    public async Task<string> GetRandomFactAsync()
    {
        try
        {
            _logger.LogInformation("Fetching random fact from external API");

            var response = await _httpClient.GetAsync(
                "https://uselessfacts.jsph.pl/api/v2/facts/random?language=en"
            );
            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();
            _logger.LogInformation("Successfully fetched fact");

            return content;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to fetch fact from external API");
            return JsonSerializer.Serialize(
                new
                {
                    text = "OpenTelemetry is an observability framework for cloud-native software.",
                }
            );
        }
    }
}
