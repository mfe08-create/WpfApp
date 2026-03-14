using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;
using System;

public class StatusColorConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is bool isPurchased)
        {
            return isPurchased ? new SolidColorBrush(Colors.Green) : new SolidColorBrush(Colors.LightGray);
        }
        return new SolidColorBrush(Colors.LightGray);
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
