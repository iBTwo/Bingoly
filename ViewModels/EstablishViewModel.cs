using Bingoly.Models;
using Bingoly.Services.Interfaces;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Windows;

namespace Bingoly.ViewModels
{
    public partial class EstablishViewModel : ObservableObject
    {
        private readonly IEstablishService _establishService;
        private bool _isDirty = false;

        public EstablishViewModel(IEstablishService establishService)
        {
            _establishService = establishService;
            LoadSettingsAsync();
        }

        [ObservableProperty]
        private string databaseSize = "Đang tính...";

        [ObservableProperty]
        private int dailyStudyTime = 5;

        [ObservableProperty]
        private int nonProficientWords = 1;

        [ObservableProperty]
        private int proficientWords = 1;

        [ObservableProperty]
        private bool isSoundEnabled = true;

        [ObservableProperty]
        private int voiceRate = 0;

        [ObservableProperty]
        private int voiceVolume = 100;

        [ObservableProperty]
        private bool autoCapitalizeEnglish = true;

        [ObservableProperty]
        private bool autoCapitalizeVietnamese = true;

        [ObservableProperty]
        private bool autoFillPronunciation = true;

        [ObservableProperty]
        private bool autoFillWordType = true;

        [ObservableProperty]
        private bool autoFillCefrLevel = true;

        partial void OnDailyStudyTimeChanged(int value) => _isDirty = true;
        partial void OnNonProficientWordsChanged(int value) => _isDirty = true;
        partial void OnProficientWordsChanged(int value) => _isDirty = true;
        partial void OnIsSoundEnabledChanged(bool value) => _isDirty = true;
        partial void OnVoiceRateChanged(int value) => _isDirty = true;
        partial void OnVoiceVolumeChanged(int value) => _isDirty = true;
        partial void OnAutoCapitalizeEnglishChanged(bool value) => _isDirty = true;
        partial void OnAutoCapitalizeVietnameseChanged(bool value) => _isDirty = true;
        partial void OnAutoFillPronunciationChanged(bool value) => _isDirty = true;
        partial void OnAutoFillWordTypeChanged(bool value) => _isDirty = true;
        partial void OnAutoFillCefrLevelChanged(bool value) => _isDirty = true;

        private async void LoadSettingsAsync()
        {
            var profile = await _establishService.LoadSettingsAsync();

            DailyStudyTime = profile.DailyStudyTime;
            NonProficientWords = profile.NonProficientWords;
            ProficientWords = profile.ProficientWords;
            IsSoundEnabled = profile.IsSoundEnabled;
            VoiceRate = profile.VoiceRate;
            VoiceVolume = profile.VoiceVolume;
            AutoCapitalizeEnglish = profile.AutoCapitalizeEnglish;
            AutoCapitalizeVietnamese = profile.AutoCapitalizeVietnamese;
            AutoFillPronunciation = profile.AutoFillPronunciation;
            AutoFillWordType = profile.AutoFillWordType;
            AutoFillCefrLevel = profile.AutoFillCefrLevel;

            await LoadDatabaseSizeAsync();

            _isDirty = false;
        }

        public async Task LoadDatabaseSizeAsync()
        {
            DatabaseSize = await _establishService.GetDatabaseSizeAsync();
        }

        public async void OnNavigatedFrom()
        {
            if (!_isDirty)
            {
                return;
            }

            var profile = new UserProfile
            {
                DailyStudyTime = DailyStudyTime,
                NonProficientWords = NonProficientWords,
                ProficientWords = ProficientWords,
                IsSoundEnabled = IsSoundEnabled,
                VoiceRate = VoiceRate,
                VoiceVolume = VoiceVolume,
                AutoCapitalizeEnglish = AutoCapitalizeEnglish,
                AutoCapitalizeVietnamese = AutoCapitalizeVietnamese,
                AutoFillPronunciation = AutoFillPronunciation,
                AutoFillWordType = AutoFillWordType,
                AutoFillCefrLevel = AutoFillCefrLevel
            };

            await _establishService.SaveSettingsAsync(profile);
            _isDirty = false;
        }

        [RelayCommand]
        private async Task ExportDataAsync()
        {
            try
            {
                var exportedPath = await _establishService.ExportDataAsync();

                if (exportedPath != null)
                {
                    MessageBox.Show($"Xuất dữ liệu thành công!\nĐường dẫn: {exportedPath}", "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi xuất dữ liệu:\n{ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        [RelayCommand]
        private async Task ImportDataAsync()
        {
            var result = MessageBox.Show(
                "Khôi phục dữ liệu sẽ ghi đè toàn bộ dữ liệu hiện tại.\nBạn có chắc chắn muốn tiếp tục?",
                "Xác nhận",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result != MessageBoxResult.Yes)
                return;

            try
            {
                var success = await _establishService.ImportDataAsync();

                if (success)
                {
                    MessageBox.Show("Khôi phục dữ liệu thành công!\nVui lòng khởi động lại ứng dụng.", "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);
                    Application.Current.Shutdown();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi khôi phục dữ liệu:\n{ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
