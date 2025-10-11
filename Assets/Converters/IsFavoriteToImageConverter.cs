using System.Globalization;
using System.Windows.Data;

namespace Bingoly.Assets.Converters
{
    public class IsFavoriteToImageConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool isFavorite)
            {
                return isFavorite ? "/Assets/Images/favorite_white_filled_red.png" : "/Assets/Images/favorite_white_outline.png";
            }
            return "/Assets/Images/favorite_white_outline.png";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}