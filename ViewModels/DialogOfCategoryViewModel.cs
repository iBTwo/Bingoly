using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
