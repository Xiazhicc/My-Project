using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace ColposcopeManager.Core.CustomerControl
{
    public class IconExpander : Expander
    {
        public IconExpander()
        {
        }
        static IconExpander()
        {
            //确保了 SvgButton 这个自定义控件在 WPF 应用程序中能够正确地关联到对应的默认样式资源，使得开发人员后续可以通过创建与该控件类型同名的样式定义来定制它的外观和行为等各种表现形式。
            DefaultStyleKeyProperty.OverrideMetadata(typeof(IconExpander), new FrameworkPropertyMetadata(typeof(IconExpander)));
        }
        //宽度
        public static readonly DependencyProperty IconWidthProperty =
        DependencyProperty.RegisterAttached("IconWidth", typeof(double), typeof(IconExpander), new UIPropertyMetadata((double)0));
        public double IconWidth
        {
            get { return (double)GetValue(IconWidthProperty); }
            set { SetValue(IconWidthProperty, value); }
        }

        public static readonly DependencyProperty IconHeightProperty =
        DependencyProperty.RegisterAttached("IconHeight", typeof(double), typeof(IconExpander), new UIPropertyMetadata((double)0));
        public double IconHeight
        {
            get { return (double)GetValue(IconHeightProperty); }
            set { SetValue(IconHeightProperty, value); }
        }

        public static readonly DependencyProperty IconMarginProperty =
        DependencyProperty.RegisterAttached("IconMargin", typeof(Thickness), typeof(IconExpander), new UIPropertyMetadata((Thickness)new Thickness(0, 0, 10, 0)));
        public Thickness IconMargin
        {
            get { return (Thickness)GetValue(IconMarginProperty); }
            set { SetValue(IconMarginProperty, value); }
        }

        public static readonly DependencyProperty IconUrlProperty =
        DependencyProperty.RegisterAttached(
            "IconUrl",
            typeof(ImageSource),  // 修改为 ImageSource 类型
            typeof(IconExpander),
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
                typeof(IconExpander),
                new PropertyMetadata(null));
        public ImageSource IconSelectedUrl
        {
            get { return (ImageSource)GetValue(IconSelectedUrlProperty); }
            set { SetValue(IconSelectedUrlProperty, value); }
        }

        public static readonly DependencyProperty IsSelectedBackgroundProperty =
        DependencyProperty.RegisterAttached("IsSelectedBackground", typeof(Brush), typeof(IconExpander), new UIPropertyMetadata(Brushes.Transparent));
        public Brush IsSelectedBackground
        {
            get { return (Brush)GetValue(IsSelectedBackgroundProperty); }
            set { SetValue(IsSelectedBackgroundProperty, value); }
        }
    }
}
