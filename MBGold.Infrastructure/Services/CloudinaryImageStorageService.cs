using System;
using System.IO;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;

namespace MBGold.Infrastructure.Services;

public class CloudinaryImageStorageService : IImageStorageService
{
    private readonly Cloudinary _cloudinary;
    private readonly IHttpClientFactory _httpClientFactory;

    public CloudinaryImageStorageService(IConfiguration configuration, IHttpClientFactory httpClientFactory)
    {
        var cloudName = configuration["Cloudinary:CloudName"];
        var apiKey = configuration["Cloudinary:ApiKey"];
        var apiSecret = configuration["Cloudinary:ApiSecret"];

        if (string.IsNullOrWhiteSpace(cloudName) || string.IsNullOrWhiteSpace(apiKey) || string.IsNullOrWhiteSpace(apiSecret))
        {
            throw new InvalidOperationException("Cloudinary configuration is missing CloudName, ApiKey, or ApiSecret.");
        }

        _cloudinary = new Cloudinary(new Account(cloudName, apiKey, apiSecret));
        _httpClientFactory = httpClientFactory;
    }

    public async Task<ImageStorageResult> UploadAsync(IFormFile file, string folder, CancellationToken cancellationToken = default)
    {
        if (file.Length <= 0)
        {
            throw new InvalidOperationException("Uploaded file is empty.");
        }

        await using var stream = file.OpenReadStream();
        var uploadParams = new ImageUploadParams
        {
            File = new FileDescription(file.FileName, stream),
            Folder = folder,
            UseFilename = true,
            UniqueFilename = true,
            Overwrite = false
        };

        var result = await _cloudinary.UploadAsync(uploadParams, cancellationToken);
        if (result.StatusCode != System.Net.HttpStatusCode.OK && result.StatusCode != System.Net.HttpStatusCode.Created)
        {
            throw new InvalidOperationException($"Cloudinary upload failed with status {result.StatusCode}.");
        }

        return new ImageStorageResult(result.PublicId, result.SecureUrl?.ToString() ?? result.Url?.ToString() ?? string.Empty, file.FileName);
    }

    public async Task<ImageStorageResult> UploadFromUrlAsync(string imageUrl, string folder, string fileName, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(imageUrl))
        {
            throw new InvalidOperationException("Image URL is empty.");
        }

        var httpClient = _httpClientFactory.CreateClient();
        await using var stream = await httpClient.GetStreamAsync(imageUrl, cancellationToken);
        await using var memoryStream = new MemoryStream();
        await stream.CopyToAsync(memoryStream, cancellationToken);
        memoryStream.Position = 0;

        var uploadParams = new ImageUploadParams
        {
            File = new FileDescription(fileName, memoryStream),
            Folder = folder,
            UseFilename = true,
            UniqueFilename = true,
            Overwrite = false
        };

        var result = await _cloudinary.UploadAsync(uploadParams, cancellationToken);
        if (result.StatusCode != System.Net.HttpStatusCode.OK && result.StatusCode != System.Net.HttpStatusCode.Created)
        {
            throw new InvalidOperationException($"Cloudinary upload failed with status {result.StatusCode}.");
        }

        return new ImageStorageResult(result.PublicId, result.SecureUrl?.ToString() ?? result.Url?.ToString() ?? string.Empty, fileName);
    }

    public async Task DeleteAsync(string publicId, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(publicId))
        {
            return;
        }

        var deleteParams = new DeletionParams(publicId)
        {
            ResourceType = ResourceType.Image,
            Type = "upload"
        };

        await _cloudinary.DestroyAsync(deleteParams);
    }
}