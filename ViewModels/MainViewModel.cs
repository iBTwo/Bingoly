using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Windows;
using Bingoly.Enums;

namespace Bingoly.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {

        [ObservableProperty]
        private ObservableObject currentViewModel; // ViewModel hiện tại

        [ObservableProperty]
        private string? selectedMenu;// Biến để lưu trạng thái menu đã chọn

        private readonly VocabularyViewModel VocabularyViewModel = new();
        private readonly PracticeViewModel PracticeViewModel = new();
        private readonly StatisticsViewModel StatisticsViewModel = new();

        public MainViewModel()
        {
            CurrentViewModel = StatisticsViewModel; // Mặc định hiển thị VocabularyViewModel
        }

        // 5. Chuyển đổi giữa các ViewModel
        [RelayCommand]
        private void VocabularyView()
        {
            CurrentViewModel = VocabularyViewModel;
            SelectedMenu = MenuType.VocabularyView.ToString(); 
        }

        [RelayCommand]
        private void PracticeView()
        {
            CurrentViewModel = PracticeViewModel;
            SelectedMenu = MenuType.PracticeView.ToString();
        }

        [RelayCommand]
        private void StatisticsView()
        {
            CurrentViewModel = StatisticsViewModel;
            SelectedMenu = MenuType.StatisticsView.ToString();
        }

      
        // 4. Drag cửa sổ
        [RelayCommand]
        private void DragMove()
        {
            App.Current.MainWindow.DragMove();
        }

        // 3. Đóng cửa sổ
        [RelayCommand]
        private void Close()
        {
            App.Current.MainWindow.Close();
        }

        // 2. Phóng to thu nhỏ cửa sổ
        [RelayCommand]
        private void Maximize()
        {
            var window = App.Current.MainWindow;
            if (window.WindowState == WindowState.Maximized)
            {
                window.WindowState = WindowState.Normal;
            }
            else
            {
                window.WindowState = WindowState.Maximized;
            }
        }

        // 1. Thu nhỏ cửa sổ
        [RelayCommand]
        private void Minimize()
        {
            App.Current.MainWindow.WindowState = WindowState.Minimized;
        }
    }
}
