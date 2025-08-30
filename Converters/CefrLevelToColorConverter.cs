using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace Bingoly.Converters
{
    public class CefrLevelToColorConverter : IValueConverter
    {
        private readonly Dictionary<string, Brush> _colorMap = new()
        {
            { "A1", new SolidColorBrush((Color)ColorConverter.ConvertFromString("#1857B4")) },
            { "A2", new SolidColorBrush((Color)ColorConverter.ConvertFromString("#0F9273")) },
            { "B1", new SolidColorBrush((Color)ColorConverter.ConvertFromString("#AFAA05")) },
            { "B2", new SolidColorBrush((Color)ColorConverter.ConvertFromString("#B44A13")) },
            { "C1", new SolidColorBrush((Color)ColorConverter.ConvertFromString("#81185E")) },
            { "C2", new SolidColorBrush((Color)ColorConverter.ConvertFromString("#8F0B0B")) }
        };

        private readonly Brush _defaultBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#1857B4"));

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is string cefrLevel && _colorMap.TryGetValue(cefrLevel, out var brush))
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