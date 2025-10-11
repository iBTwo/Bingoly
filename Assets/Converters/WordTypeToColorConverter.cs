using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace Bingoly.Assets.Converters
{
    public class WordTypeToColorConverter : IValueConverter
    {
        private readonly Dictionary<string, Brush> _colorMap = new()
        {
            { "N", new SolidColorBrush((Color)ColorConverter.ConvertFromString("#0074D9")) },
            { "V", new SolidColorBrush((Color)ColorConverter.ConvertFromString("#0E8D1C")) },
            { "Adj", new SolidColorBrush((Color)ColorConverter.ConvertFromString("#7509B3")) },
            { "Adv", new SolidColorBrush((Color)ColorConverter.ConvertFromString("#965D0E")) }
        };

        private readonly Brush _defaultBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#444B57"));

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is string wordType && _colorMap.TryGetValue(wordType, out var brush))
            {
                return brush;
            }
            return _defaultBrush;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}