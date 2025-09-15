using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Windows;

namespace Bingoly.ViewModels
{
    public partial class PracticeWindowViewModel : ObservableObject
    {
        [RelayCommand]
        private void ClosePracticeWindow()
        {
            Application.Current.Windows.OfType<Views.Practice.PracticeWindow>().FirstOrDefault()!.Close();
        }
    }
}
