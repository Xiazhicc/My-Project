using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;

namespace ColposcopeManager.Core.CustomerControl
{
    public class ColorRedioButton : System.Windows.Controls.RadioButton
    {
        public ColorRedioButton()
        {
        }
        static ColorRedioButton()
        {
            //确保了 SvgButton 这个自定义控件在 WPF 应用程序中能够正确地关联到对应的默认样式资源，使得开发人员后续可以通过创建与该控件类型同名的样式定义来定制它的外观和行为等各种表现形式。
            DefaultStyleKeyProperty.OverrideMetadata(typeof(ColorRedioButton), new FrameworkPropertyMetadata(typeof(ColorRedioButton)));
        }

        public bool IsSelected
        {
            get => (bool)GetValue(IsSelectedProperty);
            set => SetValue(IsSelectedProperty, value);
        }

        public static readonly DependencyProperty IsSelectedProperty = DependencyProperty.Register(
            nameof(IsSelected),
            typeof(bool),
            typeof(ColorRedioButton),
            new PropertyMetadata(false)
        );
        public static readonly DependencyProperty BackgroundIsMouseOverProperty =
   DependencyProperty.RegisterAttached("BackgroundIsMouseOver", typeof(Brush), typeof(ColorRedioButton), new UIPropertyMetadata(Brushes.Transparent));
        public Brush BackgroundIsMouseOver
        {
            get { return (Brush)GetValue(BackgroundIsMouseOverProperty); }
            set { SetValue(BackgroundIsMouseOverProperty, value); }
        }

        public static readonly DependencyProperty CornerRadiusProperty =
         DependencyProperty.RegisterAttached("CornerRadius", typeof(CornerRadius), typeof(ColorRedioButton), new UIPropertyMetadata(new CornerRadius(0)));
        public CornerRadius CornerRadius
        {
            get { return (CornerRadius)GetValue(CornerRadiusProperty); }
            set { SetValue(CornerRadiusProperty, value); }
        }
        //按钮内部图像 #363a4e
        public static readonly DependencyProperty IsMouseOverBackgroundProperty =
        DependencyProperty.RegisterAttached("IsMouseOverBackground", typeof(Brush), typeof(ColorRedioButton), new UIPropertyMetadata(Brushes.Transparent));
        public Brush IsMouseOverBackground
        {
            get { return (Brush)GetValue(IsMouseOverBackgroundProperty); }
            set { SetValue(IsMouseOverBackgroundProperty, value); }
        }
        public static readonly DependencyProperty
           IsMouseOverBorderBrushProperty = DependencyProperty.Register(nameof(
           IsMouseOverBorderBrush), typeof(
           SolidColorBrush), typeof(
           ColorRedioButton), new FrameworkPropertyMetadata(
           Brushes.Transparent));
        public SolidColorBrush IsMouseOverBorderBrush
        {
            get { return (SolidColorBrush)GetValue(IsMouseOverBorderBrushProperty); }
            set { SetValue(IsMouseOverBorderBrushProperty, value); }
        }
    }
}
