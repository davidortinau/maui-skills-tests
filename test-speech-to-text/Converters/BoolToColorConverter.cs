using System.Globalization;

namespace TestSpeechToText.Converters;

public class BoolToColorConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is bool isRecording && isRecording)
        {
            return Colors.Red;
        }
        return Color.FromArgb("#512BD4"); // Purple/Primary color when not recording
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
