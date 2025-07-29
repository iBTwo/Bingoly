using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Bingoly.ViewModels
{
    public partial class DialogOfCategoryViewModel : ObservableObject
    {
        private Action _closeDialogAction;

        public DialogOfCategoryViewModel(Action close)
        {
            _closeDialogAction = close;
        }

        // 1. Close dialog
        [RelayCommand]
        private void CloseDialogCategory()
        {
            _closeDialogAction?.Invoke();
        }

    }
}
