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
    public class RoleConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            string userRole = "";
            switch (value.ToString())
            {
                case "1":
                    userRole = "管理员";
                    break;
                case "2":
                    userRole = "医生";
                    break;
            }
            return userRole;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    public class StateConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            string userState = "";
            switch (value.ToString())
            {
                case "0":
                    userState = "已停用";
                    break;
                case "1":
                    userState = "正常使用";
                    break;
            }
            return userState;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
    public class ForegroundConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            string userState = "";
            switch (value.ToString())
            {
                case "0":
                    userState = "#ff0000";
                    break;
                case "1":
                    userState = "#000000";
                    break;
            }
            return userState;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    public class AuthorityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            string userState = "";
            switch (value.ToString())
            {
                case "0":
                    userState = "";
                    break;
                case "1":
                    userState = "✔";
                    break;
            }
            return userState;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
