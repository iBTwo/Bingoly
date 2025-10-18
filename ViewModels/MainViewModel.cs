using Bingoly.Assets;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Windows;

namespace Bingoly.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        private readonly VocabularyViewModel _vocabularyViewModel;
        private readonly PracticeViewModel _practiceViewModel;
        private readonly StatisticsViewModel _statisticsViewModel;
        private readonly EstablishViewModel _establishViewModel;

        [ObservableProperty]
        private ObservableObject? currentViewModel;

        [ObservableProperty]
        private string? selectedMenu;

        public MainViewModel
        (
            VocabularyViewModel vocabularyViewModel,
            PracticeViewModel practiceViewModel,
            StatisticsViewModel statisticsViewModel,
            EstablishViewModel establishViewModel)
        {
            _vocabularyViewModel = vocabularyViewModel;
            _practiceViewModel = practiceViewModel;
            _statisticsViewModel = statisticsViewModel;
            _establishViewModel = establishViewModel;

            // Set default view to Statistics
            CurrentViewModel = _statisticsViewModel;

            // Check and reset streak on app startup
            _ = _statisticsViewModel.CheckAndResetStreakAsync();

            // Load statistics data on startup
            _ = _statisticsViewModel.LoadStatisticsAsync();
        }

        [RelayCommand]
        private void VocabularyView()
        {
            if (CurrentViewModel is PracticeViewModel practiceClean)
            {
                practiceClean.OnNavigatedFrom();
            }
            if (CurrentViewModel is StatisticsViewModel statisticsClean)
            {
                statisticsClean.OnNavigatedFrom();
            }
            if (CurrentViewModel is EstablishViewModel establishSave)
            {
                establishSave.OnNavigatedFrom();
            }
            CurrentViewModel = _vocabularyViewModel;
            SelectedMenu = MenuType.VocabularyView.ToString();
        }

        [RelayCommand]
        private async Task PracticeView()
        {
            if (CurrentViewModel is VocabularyViewModel clean)
            {
                clean.OnNavigatedFrom();
            }
            if (CurrentViewModel is StatisticsViewModel statisticsClean)
            {
                statisticsClean.OnNavigatedFrom();
            }
            if (CurrentViewModel is EstablishViewModel establishSave)
            {
                establishSave.OnNavigatedFrom();
            }
            await _practiceViewModel.LoadCountDataAsync();
            CurrentViewModel = _practiceViewModel;
            SelectedMenu = MenuType.PracticeView.ToString();
        }

        [RelayCommand]
        private async Task StatisticsView()
        {
            if (CurrentViewModel is VocabularyViewModel clean)
            {
                clean.OnNavigatedFrom();
            }
            if (CurrentViewModel is PracticeViewModel practiceClean)
            {
                practiceClean.OnNavigatedFrom();
            }
            if (CurrentViewModel is EstablishViewModel establishSave)
            {
                establishSave.OnNavigatedFrom();
            }
            await _statisticsViewModel.LoadStatisticsAsync();
            CurrentViewModel = _statisticsViewModel;
            SelectedMenu = MenuType.StatisticsView.ToString();
        }

        [RelayCommand]
        private async Task EstablishView()
        {
            if (CurrentViewModel is VocabularyViewModel clean)
            {
                clean.OnNavigatedFrom();
            }
            if (CurrentViewModel is PracticeViewModel practiceClean)
            {
                practiceClean.OnNavigatedFrom();
            }
            if (CurrentViewModel is StatisticsViewModel statisticsClean)
            {
                statisticsClean.OnNavigatedFrom();
            }
            await _establishViewModel.LoadDatabaseSizeAsync();
            CurrentViewModel = _establishViewModel;
            SelectedMenu = MenuType.EstablishView.ToString();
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

        public void OnWindowClosing()
        {
            if (CurrentViewModel is EstablishViewModel establishSave)
            {
                establishSave.OnNavigatedFrom();
            }
        }
    }
}
