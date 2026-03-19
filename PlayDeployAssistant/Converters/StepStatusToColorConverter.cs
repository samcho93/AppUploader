using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;
using PlayDeployAssistant.Models;

namespace PlayDeployAssistant.Converters;

public class StepStatusToColorConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return value is StepStatus status
            ? status switch
            {
                StepStatus.NotStarted => new SolidColorBrush(Colors.Gray),
                StepStatus.InProgress => new SolidColorBrush(Colors.DodgerBlue),
                StepStatus.Completed => new SolidColorBrush(Colors.Green),
                StepStatus.Failed => new SolidColorBrush(Colors.Red),
                StepStatus.Skipped => new SolidColorBrush(Colors.Orange),
                _ => new SolidColorBrush(Colors.Gray)
            }
            : new SolidColorBrush(Colors.Gray);
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotImplementedException();
}
