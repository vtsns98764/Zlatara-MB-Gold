using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;

namespace MBGold.Infrastructure.Services;

public class ReplicateApiClient
{
    private const string PredictionsEndpoint = "/predictions";
    private readonly HttpClient _httpClient;

    public ReplicateApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<ReplicatePredictionResponse?> CreatePredictionAsync(
        ReplicatePredictionRequest request,
        string apiToken,
        CancellationToken cancellationToken = default)
    {
        var httpRequest = new HttpRequestMessage(HttpMethod.Post, PredictionsEndpoint)
        {
            Content = JsonContent.Create(request)
        };

        httpRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", apiToken);
        httpRequest.Headers.TryAddWithoutValidation("Prefer", "wait=30");

        using var response = await _httpClient.SendAsync(httpRequest, cancellationToken);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<ReplicatePredictionResponse>(cancellationToken);
    }

    public async Task<ReplicatePredictionResponse?> GetPredictionAsync(
        string predictionUrl,
        string apiToken,
        CancellationToken cancellationToken = default)
    {
        using var httpRequest = new HttpRequestMessage(HttpMethod.Get, predictionUrl);
        httpRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", apiToken);

        using var response = await _httpClient.SendAsync(httpRequest, cancellationToken);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<ReplicatePredictionResponse>(cancellationToken);
    }
}

public sealed class ReplicatePredictionRequest
{
    [JsonPropertyName("version")]
    public string Version { get; set; } = string.Empty;

    [JsonPropertyName("input")]
    public Dictionary<string, object?> Input { get; set; } = new();
}

public sealed class ReplicatePredictionResponse
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("status")]
    public string Status { get; set; } = string.Empty;

    [JsonPropertyName("output")]
    public object? Output { get; set; }

    [JsonPropertyName("error")]
    public string? Error { get; set; }

    [JsonPropertyName("urls")]
    public ReplicatePredictionUrls? Urls { get; set; }
}

public sealed class ReplicatePredictionUrls
{
    [JsonPropertyName("get")]
    public string? Get { get; set; }
}