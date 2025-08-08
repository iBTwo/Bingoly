using CommunityToolkit.Mvvm.ComponentModel;

namespace Bingoly.Assets
{
    public partial class ValidateVocabulary : ObservableObject
    {
        [ObservableProperty]
        private string? errorEnglish;
        [ObservableProperty]
        private string? errorVietnamese;
        [ObservableProperty]
        private string? errorPronunciation;
        [ObservableProperty]
        private string? errorCategory;
    }
}
