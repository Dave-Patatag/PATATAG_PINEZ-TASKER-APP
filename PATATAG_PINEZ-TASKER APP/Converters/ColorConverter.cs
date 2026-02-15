using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PATATAG_PINEZ_TASKER_APP.Converters
{
    public class ColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            // 🛡️ If color is null or empty, use a default color
            if (value == null)
                return Colors.Gray;

            var colorString = value.ToString();

            if (string.IsNullOrWhiteSpace(colorString))
                return Colors.Gray;

            try
            {
                return Color.FromArgb(colorString);
            }
            catch
            {
                return Colors.Gray; // fallback if invalid format
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return null;
        }
    }
}
