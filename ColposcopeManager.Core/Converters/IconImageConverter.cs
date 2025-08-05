using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Media;

namespace ColposcopeManager.Core.Converters
{
    public class IconImageConverter
    {
        //public static readonly DependencyProperty IconProperty =
        //DependencyProperty.RegisterAttached(
        //    "Icon",
        //    typeof(object),  // 使用object类型更灵活
        //    typeof(IconImageConverter),
        //    new PropertyMetadata(null)
        //);

        //public static object GetIcon(DependencyObject obj)
        //{
        //    return obj.GetValue(IconProperty);
        //}

        //public static void SetIcon(DependencyObject obj, object value)
        //{
        //    obj.SetValue(IconProperty, value);
        //}

        public static readonly DependencyProperty IconUrlProperty =
        DependencyProperty.RegisterAttached(
            "IconUrl",
            typeof(ImageSource),  // 修改为 ImageSource 类型
            typeof(IconImageConverter),
            new PropertyMetadata(null)
        );
        public static ImageSource GetIconUrl(DependencyObject obj)
        {
            return (ImageSource)obj.GetValue(IconUrlProperty);
        }
        public static void SetIconUrl(DependencyObject obj, ImageSource value)
        {
            obj.SetValue(IconUrlProperty, value);
        }
        public static readonly DependencyProperty IconSelectedUrlProperty = 
            DependencyProperty.RegisterAttached(
                "IconSelectedUrl", 
                typeof(ImageSource), 
                typeof(IconImageConverter), 
                new PropertyMetadata(null));
        public static ImageSource GetIconSelectedUrl(DependencyObject obj)
        {
            return (ImageSource)obj.GetValue(IconSelectedUrlProperty);
        }
        public static void SetIconSelectedUrl(DependencyObject obj, ImageSource value)
        {
            obj.SetValue(IconSelectedUrlProperty, value);
        }
        public static readonly DependencyProperty IsSelectedProperty = DependencyProperty.RegisterAttached("IsSelected", typeof(bool), typeof(IconImageConverter), new PropertyMetadata(false));
        public static bool GetIsSelected(DependencyObject obj)
        {
            return (bool)obj.GetValue(IsSelectedProperty);
        }
        public static void SetIsSelected(DependencyObject obj, bool value)
        {
            obj.SetValue(IsSelectedProperty, value);
        }
    }
}
