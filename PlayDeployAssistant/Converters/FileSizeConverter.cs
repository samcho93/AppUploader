using System.Globalization;
using System.Windows.Data;

namespace PlayDeployAssistant.Converters;

public class FileSizeConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is not long size) return "0 B";

        string[] units = ["B", "KB", "MB", "GB"];
        int idx = 0;
        double s = size;
        while (s >= 1024 && idx < units.Length - 1)
        {
            s /= 1024;
            idx++;
        }
        return $"{s:F1} {units[idx]}";
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotImplementedException();
}
