using CommunityToolkit.Mvvm.ComponentModel;

namespace Bingoly.ViewModels
{
    public partial class PracticeViewModel : ObservableObject
    {
        public PracticeViewModel()
        {
            System.Diagnostics.Debug.WriteLine("222222222222222222222222222_PracticeViewModel created222222222222222222222222222");
        }
        ~PracticeViewModel()
        {
            System.Diagnostics.Debug.WriteLine("222222222222222222222222222_PracticeViewModel destroyed_222222222222222222222222222");
        }
    }
}
