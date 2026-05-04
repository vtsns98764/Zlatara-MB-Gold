using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using MBGold.Domain.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace MBGold.Infrastructure.Services;

public class AiService : IAiService
{
    private const int MaxRetries = 3;
    private const int InitialRetryDelayMs = 1000;
    private const string DefaultFallbackImageUrl = "https://via.placeholder.com/1024x1024?text=AI+Try-On+Unavailable";

    private readonly ReplicateApiClient _replicateApiClient;
    private readonly IImageStorageService _imageStorageService;
    private readonly IConfiguration _configuration;
    private readonly ILogger<AiService> _logger;

    public AiService(ReplicateApiClient replicateApiClient, IImageStorageService imageStorageService, IConfiguration configuration, ILogger<AiService> logger)
    {
        _replicateApiClient = replicateApiClient;
        _imageStorageService = imageStorageService;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task<string> GenerateJewelryImageAsync(string userImageUrl, string jewelryImageUrl, string jewelryModel)
    {
        if (string.IsNullOrWhiteSpace(userImageUrl) || string.IsNullOrWhiteSpace(jewelryImageUrl))
        {
            _logger.LogWarning("AI generation called with invalid image URLs.");
            return GetFallbackImage();
        }

        var apiToken = _configuration["Replicate:ApiToken"];
        var modelVersion = _configuration["Replicate:ModelVersion"];
        if (string.IsNullOrWhiteSpace(apiToken) || string.IsNullOrWhiteSpace(modelVersion))
        {
            _logger.LogError("Replicate configuration is missing ApiToken or ModelVersion.");
            return GetFallbackImage();
        }

        var prompt = BuildPrompt(jewelryModel, userImageUrl, jewelryImageUrl);
        var request = new ReplicatePredictionRequest
        {
            Version = modelVersion,
            Input = BuildInput(prompt, userImageUrl, jewelryImageUrl)
        };

        for (var attempt = 0; attempt < MaxRetries; attempt++)
        {
            try
            {
                var prediction = await _replicateApiClient.CreatePredictionAsync(request, apiToken);

                if (prediction is null)
                {
                    _logger.LogError("Replicate returned an empty prediction response.");
                    return GetFallbackImage();
                }

                if (string.Equals(prediction.Status, "succeeded", StringComparison.OrdinalIgnoreCase))
                {
                    var generatedUrl = ExtractImageUrl(prediction.Output);
                    if (!string.IsNullOrWhiteSpace(generatedUrl))
                    {
                        return await PersistGeneratedImageAsync(generatedUrl, jewelryModel, cancellationToken: default);
                    }

                    _logger.LogError("Replicate completed without a usable output URL.");
                    return GetFallbackImage();
                }

                if (string.Equals(prediction.Status, "starting", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(prediction.Status, "processing", StringComparison.OrdinalIgnoreCase))
                {
                    var pollUrl = prediction.Urls?.Get;
                    if (string.IsNullOrWhiteSpace(pollUrl))
                    {
                        _logger.LogError("Replicate prediction is pending but polling URL is missing.");
                        return GetFallbackImage();
                    }

                    var polledPrediction = await PollPredictionAsync(pollUrl, apiToken, attempt, cancellationToken: default);
                    var polledUrl = ExtractImageUrl(polledPrediction?.Output);
                    if (!string.IsNullOrWhiteSpace(polledUrl))
                    {
                        return await PersistGeneratedImageAsync(polledUrl, jewelryModel, cancellationToken: default);
                    }

                    if (polledPrediction is not null && string.Equals(polledPrediction.Status, "failed", StringComparison.OrdinalIgnoreCase))
                    {
                        _logger.LogError("Replicate prediction failed: {Error}", polledPrediction.Error);
                        return GetFallbackImage();
                    }

                    return GetFallbackImage();
                }

                if (string.Equals(prediction.Status, "failed", StringComparison.OrdinalIgnoreCase))
                {
                    _logger.LogError("Replicate prediction failed: {Error}", prediction.Error);
                    return GetFallbackImage();
                }

                _logger.LogError("Replicate returned unexpected status: {Status}", prediction.Status);
                return GetFallbackImage();
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "Network error while calling Replicate API (attempt {Attempt}/{MaxRetries}).", attempt + 1, MaxRetries);

                if (attempt == MaxRetries - 1)
                {
                    return GetFallbackImage();
                }

                var delay = TimeSpan.FromMilliseconds(InitialRetryDelayMs * Math.Pow(2, attempt));
                await Task.Delay(delay);
            }
            catch (TaskCanceledException ex)
            {
                _logger.LogError(ex, "Timeout while calling Replicate API.");
                return GetFallbackImage();
            }
        }

        return GetFallbackImage();
    }

    private async Task<ReplicatePredictionResponse?> PollPredictionAsync(string pollUrl, string apiToken, int attempt, CancellationToken cancellationToken)
    {
        for (var pollAttempt = 0; pollAttempt < MaxRetries; pollAttempt++)
        {
            var delay = TimeSpan.FromMilliseconds(InitialRetryDelayMs * Math.Pow(2, pollAttempt + attempt));
            await Task.Delay(delay, cancellationToken);

            var prediction = await _replicateApiClient.GetPredictionAsync(pollUrl, apiToken, cancellationToken);
            if (prediction is null)
            {
                return null;
            }

            if (string.Equals(prediction.Status, "succeeded", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(prediction.Status, "failed", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(prediction.Status, "canceled", StringComparison.OrdinalIgnoreCase))
            {
                return prediction;
            }
        }

        return await _replicateApiClient.GetPredictionAsync(pollUrl, apiToken, cancellationToken);
    }

    private static string BuildPrompt(string jewelryModel, string userImageUrl, string jewelryImageUrl)
    {
        var model = string.IsNullOrWhiteSpace(jewelryModel) ? "jewelry" : jewelryModel.Trim();
        return $"A person from the first image wearing {model} jewelry from the second image. Blend the jewelry onto the person naturally and realistically. High quality, professional photography. User image: {userImageUrl}. Jewelry image: {jewelryImageUrl}.";
    }

    private Dictionary<string, object?> BuildInput(string prompt, string userImageUrl, string jewelryImageUrl)
    {
        var promptInputName = _configuration["Replicate:PromptInputName"] ?? "prompt";
        var inputImagesName = _configuration["Replicate:InputImagesName"] ?? "input_images";
        var resolution = _configuration["Replicate:Resolution"] ?? "1 MP";
        var aspectRatio = _configuration["Replicate:AspectRatio"] ?? "1:1";
        var outputFormat = _configuration["Replicate:OutputFormat"] ?? "webp";
        var outputQuality = GetIntSetting("Replicate:OutputQuality", 80);
        var safetyTolerance = GetIntSetting("Replicate:SafetyTolerance", 2);

        var input = new Dictionary<string, object?>
        {
            [promptInputName] = prompt,
            [inputImagesName] = new[] { userImageUrl, jewelryImageUrl },
            ["resolution"] = resolution,
            ["aspect_ratio"] = aspectRatio,
            ["output_format"] = outputFormat,
            ["output_quality"] = outputQuality,
            ["safety_tolerance"] = safetyTolerance
        };

        var seed = _configuration["Replicate:Seed"];
        if (int.TryParse(seed, out var parsedSeed))
        {
            input["seed"] = parsedSeed;
        }

        var width = _configuration["Replicate:Width"];
        if (int.TryParse(width, out var parsedWidth))
        {
            input["width"] = parsedWidth;
        }

        var height = _configuration["Replicate:Height"];
        if (int.TryParse(height, out var parsedHeight))
        {
            input["height"] = parsedHeight;
        }

        return input;
    }

    private int GetIntSetting(string key, int defaultValue)
    {
        var value = _configuration[key];
        return int.TryParse(value, out var parsedValue) ? parsedValue : defaultValue;
    }

    private static string? ExtractImageUrl(object? output)
    {
        switch (output)
        {
            case null:
                return null;
            case string url when !string.IsNullOrWhiteSpace(url):
                return url;
            case IEnumerable<object> outputs:
                foreach (var item in outputs)
                {
                    var itemUrl = ExtractImageUrl(item);
                    if (!string.IsNullOrWhiteSpace(itemUrl))
                    {
                        return itemUrl;
                    }
                }

                return null;
            default:
                return output.ToString();
        }
    }

    private static string GetFallbackImage()
    {
        return DefaultFallbackImageUrl;
    }

    private async Task<string> PersistGeneratedImageAsync(string generatedImageUrl, string jewelryModel, CancellationToken cancellationToken)
    {
        var folder = _configuration["Cloudinary:AiGenerationsFolder"] ?? "ai-generations";
        var safeModel = string.IsNullOrWhiteSpace(jewelryModel) ? "jewelry" : jewelryModel.Trim().Replace(' ', '-').ToLowerInvariant();

        try
        {
            var storageResult = await _imageStorageService.UploadFromUrlAsync(
                generatedImageUrl,
                folder,
                $"ai-{safeModel}-{DateTime.UtcNow:yyyyMMddHHmmss}",
                cancellationToken);

            return storageResult.SecureUrl;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Generated image upload to Cloudinary failed; returning Replicate URL instead.");
            return generatedImageUrl;
        }
    }
}