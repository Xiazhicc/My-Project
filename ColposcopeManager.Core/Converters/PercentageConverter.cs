using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Data;

namespace ColposcopeManager.Core.Converters
{
    /// <summary>
    /// 求两个数的百分比
    /// </summary>
    public class PercentageConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            if (values == null || values.Length < 2 || (int)values[0] == 0 || (int)values[1] == 0)
                return 0;
            int f = (int)values[0];
            int s = (int)values[1]; ;
          //  int x = (int)Math.Round((double)(f / (s * 100)));
            int x = f /s * 100;
            return (double)x;
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
