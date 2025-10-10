using Bingoly.Models;
using Bingoly.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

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
    }
}
