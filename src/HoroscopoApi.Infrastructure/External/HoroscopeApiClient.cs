using System.Net.Http.Json;
using System.Text.Json.Serialization;
using HoroscopoApi.Application.Common.Interfaces;
using HoroscopoApi.Domain.Exceptions;
using Microsoft.Extensions.Logging;

namespace HoroscopoApi.Infrastructure.External;

public class HoroscopeApiClient : IHoroscopeApiClient
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<HoroscopeApiClient> _logger;

    public HoroscopeApiClient(HttpClient httpClient, ILogger<HoroscopeApiClient> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<string> GetHoroscopeAsync(string sign, DateOnly date, CancellationToken cancellationToken = default)
    {
        var payload = new
        {
            date = date.ToString("yyyy-MM-dd"),
            lang = "es",
            sign
        };

        _logger.LogInformation("Calling horoscope API for sign={Sign} date={Date}", sign, date);

        using var client = new HttpClient { Timeout = TimeSpan.FromSeconds(30) };
        var body = System.Text.Json.JsonSerializer.Serialize(payload);
        var content = new StringContent(body, System.Text.Encoding.UTF8, "application/json");
        var response = await client.PostAsync(_httpClient.BaseAddress, content, cancellationToken);

        var responseBody = await response.Content.ReadAsStringAsync(cancellationToken);
        _logger.LogDebug("Horoscope API status={Status}", response.StatusCode);

        if (!response.IsSuccessStatusCode)
            throw new ExternalServiceException($"La API de horóscopo devolvió un error: {(int)response.StatusCode}");

        var result = System.Text.Json.JsonSerializer.Deserialize<NewAstroResponse>(responseBody)
            ?? throw new ExternalServiceException("La respuesta de la API de horóscopo estaba vacía.");

        return result.Horoscope
            ?? throw new ExternalServiceException("El contenido del horóscopo estaba ausente en la respuesta.");
    }

    private sealed class NewAstroResponse
    {
        [JsonPropertyName("horoscope")]
        public string? Horoscope { get; init; }

        [JsonPropertyName("date")]
        public string? Date { get; init; }

        [JsonPropertyName("sign")]
        public string? Sign { get; init; }

        [JsonPropertyName("id")]
        public int? Id { get; init; }

        [JsonPropertyName("icon")]
        public string? Icon { get; init; }
    }
}
