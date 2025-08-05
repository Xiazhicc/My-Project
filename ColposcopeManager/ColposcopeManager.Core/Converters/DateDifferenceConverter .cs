using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace ColposcopeManager.Core.Converters
{
    /// <summary>
    /// 输入两个日期，输出相差的天数
    /// </summary>
    public class DateDifferenceConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            // 检查输入值
            if (values == null || values.Length < 2 )
                return "无效日期";

            DateTime startDate = DateTime.Parse(values[0].ToString());
            DateTime endDate = DateTime.Parse(values[1].ToString());

            // 计算时间差
            TimeSpan difference = endDate - startDate;

            // 根据参数返回不同格式
            string format = parameter as string ?? "auto";

            switch (format.ToLower())
            {
                case "days":
                    return $"{difference.TotalDays:0} 天";
                case "hours":
                    return $"{difference.TotalHours:0} 小时";
                case "minutes":
                    return $"{difference.TotalMinutes:0} 分钟";
                case "full":
                    return $"{(int)difference.TotalDays} 天 {difference.Hours} 小时 {difference.Minutes} 分钟";
                case "auto":
                default:
                    if (difference.TotalDays >= 1)
                        return $"{difference.TotalDays:0.0} 天";
                    else if (difference.TotalHours >= 1)
                        return $"{difference.TotalHours:0.0} 小时";
                    else
                        return $"{difference.TotalMinutes:0} 分钟";
            }
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
