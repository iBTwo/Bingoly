using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Bingoly.ViewModels
{
    public partial class DialogConfirm2ViewModel : ObservableObject
    {
        private Action<bool> _callback;

        public DialogConfirm2ViewModel(Action<bool> callback)
        {
            _callback = callback;
        }

        [RelayCommand]
        private void Close()
        {
            _callback?.Invoke(false); // Hủy bỏ
            _callback = null!;
        }

        [RelayCommand]
        private void Confirm()
        {
            _callback?.Invoke(true); // Xác nhận thoát
            _callback = null!;
        }
    }
}
