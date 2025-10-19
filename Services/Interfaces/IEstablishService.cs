using Bingoly.Models;

namespace Bingoly.Services.Interfaces
{
    public interface IEstablishService
    {
        Task<UserProfile> LoadSettingsAsync();
        Task SaveSettingsAsync(UserProfile profile);
        Task<string> GetDatabaseSizeAsync();
        Task<string?> ExportDataAsync();
        Task<bool> ImportDataAsync();
    }
}
