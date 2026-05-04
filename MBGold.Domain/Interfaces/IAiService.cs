using System.Threading.Tasks;

namespace MBGold.Domain.Interfaces;

public interface IAiService
{
    Task<string> GenerateJewelryImageAsync(string userImageUrl, string jewelryImageUrl, string jewelryModel);
}