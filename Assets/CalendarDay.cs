using CommunityToolkit.Mvvm.ComponentModel;

namespace Bingoly.Assets
{
    public partial class CalendarDay : ObservableObject
    {
        [ObservableProperty]
        private string _dayNumber = string.Empty;

        [ObservableProperty]
        private string _backgroundColor = "#354862";

        [ObservableProperty]
        private string _textColor = "#9CA3AF";

        [ObservableProperty]
        private string? _toolTip;
    }
}
