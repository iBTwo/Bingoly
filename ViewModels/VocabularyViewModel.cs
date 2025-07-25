using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Bingoly.Enums;

namespace Bingoly.ViewModels
{
    public partial class VocabularyViewModel : ObservableObject
    {

        [ObservableProperty]
        private DialogOfVocabularyViewModel? dialogOfVocabularyViewModel;

        [RelayCommand]
        private void AddVocab()
        {
            DialogOfVocabularyViewModel = new DialogOfVocabularyViewModel(CloseDialogVocab)
            {
                Icon = "/Images/plus.png",
                Title = "Thêm từ vựng"
            };
        }

        private void CloseDialogVocab()
        {
            DialogOfVocabularyViewModel = null;
        }
    }
}
