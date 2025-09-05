using Bingoly.Services.Interfaces;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Bingoly.ViewModels
{
    public partial class DialogConfirmViewModel : ObservableObject
    {
        private Action<int?> _callback;
        private IVocabularyService _vocabularyService;

        public int VocabularyId;

        public DialogConfirmViewModel(Action<int?> callback, IVocabularyService vocabularyService)
        {
            _callback = callback;
            _vocabularyService = vocabularyService;
        }


        [RelayCommand]
        private void Close()
        {
            _callback?.Invoke(0);
            _callback = null!;
        }

        [RelayCommand]
        private async Task Confirm()
        {
            int vocabularyId = await _vocabularyService.DeleteVocabularyById(VocabularyId);

            if (vocabularyId > 0)
            {
                _callback?.Invoke(vocabularyId);
                _callback = null!;
            }
        }
    }
}
