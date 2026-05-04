using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace MBGold.Infrastructure.Services;

public interface IImageStorageService
{
    Task<ImageStorageResult> UploadAsync(IFormFile file, string folder, CancellationToken cancellationToken = default);
    Task<ImageStorageResult> UploadFromUrlAsync(string imageUrl, string folder, string fileName, CancellationToken cancellationToken = default);
    Task DeleteAsync(string publicId, CancellationToken cancellationToken = default);
}

public sealed record ImageStorageResult(string PublicId, string SecureUrl, string OriginalFileName);