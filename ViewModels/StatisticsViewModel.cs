using CommunityToolkit.Mvvm.ComponentModel;

namespace Bingoly.ViewModels
{
    public partial class StatisticsViewModel : ObservableObject
    {
        public StatisticsViewModel()
        {
            System.Diagnostics.Debug.WriteLine("33333333333333333333333333_StatisticsViewModel3 created_33333333333333333333333333");
        }
        ~StatisticsViewModel()
        {
            System.Diagnostics.Debug.WriteLine("33333333333333333333333333_StatisticsViewModel3 destroyed_33333333333333333333333333");
        }
    }
}
