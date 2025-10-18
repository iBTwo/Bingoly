using Bingoly.Models;
using Bingoly.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.IO;

namespace Bingoly.Services.Implementations
{
    public class EstablishService : IEstablishService
    {
        private readonly IDbContextFactory<ApplicationDbContext> _contextFactory;

        public EstablishService(IDbContextFactory<ApplicationDbContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        public async Task<UserProfile> LoadSettingsAsync()
        {
            using var context = _contextFactory.CreateDbContext();

            var profile = await context.UserProfiles.FirstOrDefaultAsync();

            if (profile == null)
            {
                profile = new UserProfile();
                context.UserProfiles.Add(profile);
                await context.SaveChangesAsync();
            }

            return profile;
        }

        public async Task SaveSettingsAsync(UserProfile profile)
        {
            using var context = _contextFactory.CreateDbContext();

            var existingProfile = await context.UserProfiles.FirstOrDefaultAsync();

            if (existingProfile != null)
            {
                existingProfile.DailyStudyTime = profile.DailyStudyTime;
                existingProfile.NonProficientWords = profile.NonProficientWords;
                existingProfile.ProficientWords = profile.ProficientWords;
                existingProfile.IsSoundEnabled = profile.IsSoundEnabled;
                existingProfile.VoiceRate = profile.VoiceRate;
                existingProfile.VoiceVolume = profile.VoiceVolume;
                existingProfile.AutoCapitalizeEnglish = profile.AutoCapitalizeEnglish;
                existingProfile.AutoCapitalizeVietnamese = profile.AutoCapitalizeVietnamese;
                existingProfile.AutoFillPronunciation = profile.AutoFillPronunciation;
                existingProfile.AutoFillWordType = profile.AutoFillWordType;
                existingProfile.AutoFillCefrLevel = profile.AutoFillCefrLevel;

                await context.SaveChangesAsync();
            }
        }

        public Task<string> GetDatabaseSizeAsync()
        {
            var appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            var dbPath = Path.Combine(appDataPath, "Bingoly", "bingoly.db");

            if (!File.Exists(dbPath))
                return Task.FromResult("0 KB");

            var fileInfo = new FileInfo(dbPath);
            var sizeInBytes = fileInfo.Length;

            if (sizeInBytes < 1024)
                return Task.FromResult($"{sizeInBytes} B");

            if (sizeInBytes < 1024 * 1024)
            {
                var sizeInKb = sizeInBytes / 1024.0;
                var formatted = sizeInKb % 1 == 0 ? $"{sizeInKb:F0}" : $"{sizeInKb:F2}";
                return Task.FromResult($"{formatted} KB");
            }

            var sizeInMb = sizeInBytes / (1024.0 * 1024.0);
            var formattedMb = sizeInMb % 1 == 0 ? $"{sizeInMb:F0}" : $"{sizeInMb:F2}";
            return Task.FromResult($"{formattedMb} MB");
        }
    }
}
