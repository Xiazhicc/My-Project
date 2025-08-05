using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace ColposcopeManager.Core.Converters
{
    public class AgeConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is string dateStr)
            {
                DateTime birthday = DateTime.Parse(dateStr);
                var today = DateTime.Today;
                int age = today.Year - birthday.Year;
                if (birthday.Date > today.AddYears(-age)) age--;
                return age < 0 ? 0 : age;
            }
            return 0;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
