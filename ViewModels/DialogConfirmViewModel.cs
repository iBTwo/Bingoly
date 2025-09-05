using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Bingoly.ViewModels
{
    public partial class DialogConfirmViewModel : ObservableObject
    {
        private Action? _callback;
        public DialogConfirmViewModel(Action? callback)
        {
            _callback = callback;
        }


        [RelayCommand]
        private void Close()
        {
            _callback?.Invoke();
            _callback = null;
        }
    }
}
