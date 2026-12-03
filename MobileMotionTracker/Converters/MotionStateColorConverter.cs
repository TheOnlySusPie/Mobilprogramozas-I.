using System.Globalization;

namespace MobileMotionTracker.Converters;

/// <summary>
/// A mozgásállapot szövegéből az állapothoz tartozó megjelenítési színt állítja elő.
/// </summary>
public class MotionStateColorConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is string state)
        {
            return state switch
            {
                "Nyugalomban" => Color.FromArgb("#16A34A"),   
                "Enyhe mozgás" => Color.FromArgb("#EA580C"), 
                "Erős mozgás" => Color.FromArgb("#DC2626"),   
                _ => Color.FromArgb("#6B7280")               
            };
        }

        return Color.FromArgb("#6B7280");
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return Binding.DoNothing;
    }
}
