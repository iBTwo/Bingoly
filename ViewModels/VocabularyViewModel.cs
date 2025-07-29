using Bingoly.Services.Interfaces;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
namespace Bingoly.ViewModels
{
    public partial class VocabularyViewModel : ObservableObject
    {
        private readonly IShowDialogService _showDialogService;

        [ObservableProperty]
        private DialogOfVocabularyViewModel? dialogOfVocabularyViewModel;

        public VocabularyViewModel(IShowDialogService showDialogService)
        {
            _showDialogService = showDialogService;
        }

        [RelayCommand]
        private void OpenDialogVocab()
        {
            DialogOfVocabularyViewModel = _showDialogService.ShowDialogVocab("/Assets/Images/plus.png", "Thêm từ vựng", () => DialogOfVocabularyViewModel = null);
        }


    }
}
