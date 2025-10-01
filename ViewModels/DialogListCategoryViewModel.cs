using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Bingoly.ViewModels
{
    public partial class DialogListCategoryViewModel : ObservableObject
    {
        private Action _callback;

        [ObservableProperty]
        private int totalCagegory;

        [ObservableProperty]
        private int totalVocabulariesWithCategory;

        public DialogListCategoryViewModel(Action callback)
        {
            _callback = callback;
        }

        [RelayCommand]
        private void CloseDialog()
        {
            _callback.Invoke();
            _callback = null!;
        }
    }
}
