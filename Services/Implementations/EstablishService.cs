using Bingoly.Models;
using Bingoly.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Win32;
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

        public async Task<string?> ExportDataAsync()
        {
            var saveFileDialog = new SaveFileDialog
            {
                Filter = "Database files (*.db)|*.db",
                DefaultExt = "db",
                FileName = $"Bingoly_Backup_{DateTime.Now:yyyyMMdd_HHmmss}.db"
            };

            if (saveFileDialog.ShowDialog() != true)
                return null;

            var appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            var sourcePath = Path.Combine(appDataPath, "Bingoly", "bingoly.db");

            if (!File.Exists(sourcePath))
                throw new FileNotFoundException("Không tìm thấy dữ liệu để backup");

            var destPath = saveFileDialog.FileName;

            try
            {
                var sourceFileInfo = new FileInfo(sourcePath);
                var destDrive = new DriveInfo(Path.GetPathRoot(destPath)!);

                if (destDrive.AvailableFreeSpace < sourceFileInfo.Length)
                    throw new IOException("Không đủ dung lượng đĩa để backup");

                await Task.Run(() => File.Copy(sourcePath, destPath, overwrite: true));

                return destPath;
            }
            catch (UnauthorizedAccessException)
            {
                throw new UnauthorizedAccessException("Không có quyền ghi vào thư mục đã chọn");
            }
            catch (IOException ex)
            {
                throw new IOException($"Lỗi khi sao chép file: {ex.Message}", ex);
            }
        }

        public async Task<bool> ImportDataAsync()
        {
            var openFileDialog = new OpenFileDialog
            {
                Filter = "Vocabulary files (*.db)|*.db",
                DefaultExt = "db",
                Title = "Chọn file backup để khôi phục"
            };

            if (openFileDialog.ShowDialog() != true)
                return false;

            var sourcePath = openFileDialog.FileName;

            if (!File.Exists(sourcePath))
                throw new FileNotFoundException("Không tìm thấy file backup");

            var appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            var destPath = Path.Combine(appDataPath, "Bingoly", "bingoly.db");

            try
            {
                var sourceFileInfo = new FileInfo(sourcePath);
                var destDrive = new DriveInfo(Path.GetPathRoot(destPath)!);

                if (destDrive.AvailableFreeSpace < sourceFileInfo.Length)
                    throw new IOException("Không đủ dung lượng đĩa để khôi phục");

                await Task.Run(() => File.Copy(sourcePath, destPath, overwrite: true));

                return true;
            }
            catch (UnauthorizedAccessException)
            {
                throw new UnauthorizedAccessException("Không có quyền ghi vào thư mục dữ liệu");
            }
            catch (IOException ex)
            {
                throw new IOException($"Lỗi khi khôi phục dữ liệu: {ex.Message}", ex);
            }
        }
    }
}
