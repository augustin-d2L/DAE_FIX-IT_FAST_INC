using MainApp.Models.Enums;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Windows.Data;
using System.Windows.Media;

namespace MainApp.Helpers.Converters
{
    public class TicketStatusColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is TicketStatus status)
            {
                string hex = TicketStatusExtensions.ToColor(status);

                return new SolidColorBrush((Color)ColorConverter.ConvertFromString(hex));
            }

            return Brushes.Gray;
        }

        public object ConvertBack( object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
