using Bingoly.Assets;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;

namespace Bingoly.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        [ObservableProperty]
        private ObservableObject? currentViewModel = App.Builder.GetRequiredService<StatisticsViewModel>();

        [ObservableProperty]
        private string? selectedMenu;

        public MainViewModel()
        {

        }

        [RelayCommand]
        private void VocabularyView()
        {
            CurrentViewModel = App.Builder.GetRequiredService<VocabularyViewModel>();
            SelectedMenu = MenuType.VocabularyView.ToString();
        }

        [RelayCommand]
        private void PracticeView()
        {
            if (CurrentViewModel is VocabularyViewModel clean)
            {
                clean.OnNavigatedFrom();
            }
            CurrentViewModel = App.Builder.GetRequiredService<PracticeViewModel>();
            SelectedMenu = MenuType.PracticeView.ToString();
        }

        [RelayCommand]
        private void StatisticsView()
        {
            if (CurrentViewModel is VocabularyViewModel clean)
            {
                clean.OnNavigatedFrom();
            }
            CurrentViewModel = App.Builder.GetRequiredService<StatisticsViewModel>();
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
