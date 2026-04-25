using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace Game2048WPF
{
    public class TileValueConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            int val = (int)value;
            return val == 0 ? "" : val.ToString();
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    public class TileColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            int val = (int)value;

            if (val == 0) return new SolidColorBrush(Color.FromRgb(205, 193, 180));
            if (val == 2) return new SolidColorBrush(Color.FromRgb(238, 228, 218));
            if (val == 4) return new SolidColorBrush(Color.FromRgb(237, 224, 200));
            if (val == 8) return new SolidColorBrush(Color.FromRgb(242, 177, 121));
            if (val == 16) return new SolidColorBrush(Color.FromRgb(245, 149, 99));
            if (val == 32) return new SolidColorBrush(Color.FromRgb(246, 124, 95));
            if (val == 64) return new SolidColorBrush(Color.FromRgb(246, 94, 59));
            if (val == 128) return new SolidColorBrush(Color.FromRgb(237, 207, 114));
            if (val == 256) return new SolidColorBrush(Color.FromRgb(237, 204, 97));
            if (val == 512) return new SolidColorBrush(Color.FromRgb(237, 200, 80));
            if (val == 1024) return new SolidColorBrush(Color.FromRgb(237, 197, 63));
            if (val == 2048) return new SolidColorBrush(Color.FromRgb(237, 194, 46));

            return new SolidColorBrush(Color.FromRgb(60, 58, 50));
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
