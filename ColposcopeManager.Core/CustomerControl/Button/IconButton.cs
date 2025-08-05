using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;
using System.Windows;

namespace ColposcopeManager.Core.CustomerControl
{
    public class IconButton : System.Windows.Controls.Button
    {
        public IconButton()
        {
        }
        static IconButton()
        {
            //确保了 SvgButton 这个自定义控件在 WPF 应用程序中能够正确地关联到对应的默认样式资源，使得开发人员后续可以通过创建与该控件类型同名的样式定义来定制它的外观和行为等各种表现形式。
            DefaultStyleKeyProperty.OverrideMetadata(typeof(IconButton), new FrameworkPropertyMetadata(typeof(IconButton)));
        }

        //宽度
        public static readonly DependencyProperty IconWidthProperty =
        DependencyProperty.RegisterAttached("IconWidth", typeof(double), typeof(IconButton), new UIPropertyMetadata((double)0));
        public double IconWidth
        {
            get { return (double)GetValue(IconWidthProperty); }
            set { SetValue(IconWidthProperty, value); }
        }
        public static readonly DependencyProperty IconHeightProperty =
        DependencyProperty.RegisterAttached("IconHeight", typeof(double), typeof(IconButton), new UIPropertyMetadata((double)0));
        public double IconHeight
        {
            get { return (double)GetValue(IconHeightProperty); }
            set { SetValue(IconHeightProperty, value); }
        }
        //宽度
        public static readonly DependencyProperty IconMarginProperty =
        DependencyProperty.RegisterAttached("IconMargin", typeof(Thickness), typeof(IconButton), new UIPropertyMetadata((Thickness)new Thickness(0, 0, 10, 0)));

        public Thickness IconMargin
        {
            get { return (Thickness)GetValue(IconMarginProperty); }
            set { SetValue(IconMarginProperty, value); }
        }
        public static readonly DependencyProperty IconUrlProperty =
        DependencyProperty.RegisterAttached(
            "IconUrl",
            typeof(ImageSource),  // 修改为 ImageSource 类型
            typeof(IconButton),
            new PropertyMetadata(null)
        );
        public ImageSource IconUrl
        {
            get { return (ImageSource)GetValue(IconUrlProperty); }
            set { SetValue(IconUrlProperty, value); }
        }
        public static readonly DependencyProperty IconSelectedUrlProperty =
            DependencyProperty.RegisterAttached(
                "IconSelectedUrl",
                typeof(ImageSource),
                typeof(IconButton),
                new PropertyMetadata(null));

        public ImageSource IconSelectedUrl
        {
            get { return (ImageSource)GetValue(IconSelectedUrlProperty); }
            set { SetValue(IconSelectedUrlProperty, value); }
        }
        //public static ImageSource GetIconSelectedUrl(DependencyObject obj)
        //{
        //    return (ImageSource)obj.GetValue(IconSelectedUrlProperty);
        //}
        //public static void SetIconSelectedUrl(DependencyObject obj, ImageSource value)
        //{
        //    obj.SetValue(IconSelectedUrlProperty, value);
        //}
        public static readonly DependencyProperty IsSelectedProperty =
            DependencyProperty.RegisterAttached("IsSelected", typeof(bool), typeof(IconButton), new PropertyMetadata(false));
        public bool IsSelected
        {
            get { return (bool)GetValue(IsSelectedProperty); }
            set { SetValue(IsSelectedProperty, value); }
        }

        public static readonly DependencyProperty CornerRadiusProperty =
         DependencyProperty.RegisterAttached("CornerRadius", typeof(CornerRadius), typeof(IconButton), new UIPropertyMetadata(new CornerRadius(0)));
        public CornerRadius CornerRadius
        {
            get { return (CornerRadius)GetValue(CornerRadiusProperty); }
            set { SetValue(CornerRadiusProperty, value); }
        }
        public static readonly DependencyProperty IsMouseOverBackgroundProperty =
        DependencyProperty.RegisterAttached("IsMouseOverBackground", typeof(Brush), typeof(IconButton), new UIPropertyMetadata(Brushes.Transparent));
        public Brush IsMouseOverBackground
        {
            get { return (Brush)GetValue(IsMouseOverBackgroundProperty); }
            set { SetValue(IsMouseOverBackgroundProperty, value); }
        }
    }
}
