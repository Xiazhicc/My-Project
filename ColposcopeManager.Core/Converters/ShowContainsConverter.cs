using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Data;

namespace ColposcopeManager.Core.Converters
{
    /// <summary>
    /// 包含则显示转换器
    /// </summary>
    public class ShowContainsConverter: IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            if (values.Length < 2 || values[0] == null || values[1] == null)
            {
                return Visibility.Collapsed;
            }

            string source = values[0].ToString();
            string target = values[1].ToString();
            string[] strings = source.Split(',');
            string x = strings.Where(o => o == target).FirstOrDefault();
            if (null!=x)
            {
                return Visibility.Visible;
            }
            return Visibility.Collapsed;
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
