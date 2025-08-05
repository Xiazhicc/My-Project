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
    /// <summary>
    /// 上下结构按钮
    /// </summary>
    public class VerticalButton :Button
    {
        public VerticalButton()
        {
        }
        static VerticalButton()
        {
            //确保了 SvgButton 这个自定义控件在 WPF 应用程序中能够正确地关联到对应的默认样式资源，使得开发人员后续可以通过创建与该控件类型同名的样式定义来定制它的外观和行为等各种表现形式。
            DefaultStyleKeyProperty.OverrideMetadata(typeof(VerticalButton), new FrameworkPropertyMetadata(typeof(VerticalButton)));
        }
      
        public static readonly DependencyProperty
        TopTextProperty = DependencyProperty.Register(nameof(
        TopText), typeof(
        string), typeof(
        VerticalButton), new FrameworkPropertyMetadata(
        string.Empty));
        public string TopText
        {
            get { return (string)GetValue(TopTextProperty); }
            set { SetValue(TopTextProperty, value); }
        }
        public static readonly DependencyProperty
           TopColorProperty = DependencyProperty.Register(nameof(
           TopColor), typeof(
           string), typeof(
           VerticalButton), new FrameworkPropertyMetadata(
           string.Empty));
        public string TopColor
        {
            get { return (string)GetValue(TopColorProperty); }
            set { SetValue(TopColorProperty, value); }
        }
        public static readonly DependencyProperty
           TopFontSizeProperty = DependencyProperty.Register(nameof(
           TopFontSize), typeof(
           double), typeof(
           VerticalButton), new FrameworkPropertyMetadata(
           1.0));
        public double TopFontSize
        {
            get { return (double)GetValue(TopFontSizeProperty); }
            set { SetValue(TopFontSizeProperty, value); }
        }
        public static readonly DependencyProperty
           TopForegroundProperty = DependencyProperty.Register(nameof(
           TopForeground), typeof(
           SolidColorBrush), typeof(
           VerticalButton), new FrameworkPropertyMetadata(
           Brushes.Transparent));
        public SolidColorBrush TopForeground
        {
            get { return (SolidColorBrush)GetValue(TopForegroundProperty); }
            set { SetValue(TopForegroundProperty, value); }
        }

        public static readonly DependencyProperty
          BottomHeightProperty = DependencyProperty.Register(nameof(
          BottomHeight), typeof(
          double), typeof(
          VerticalButton), new FrameworkPropertyMetadata(
          1.0));
        public double BottomHeight
        {
            get { return (double)GetValue(BottomHeightProperty); }
            set { SetValue(BottomHeightProperty, value); }
        }
        public static readonly DependencyProperty
           BottomColorProperty = DependencyProperty.Register(nameof(
           BottomColor), typeof(
           SolidColorBrush), typeof(
           VerticalButton), new FrameworkPropertyMetadata(
           Brushes.Transparent));
        public SolidColorBrush BottomColor
        {
            get { return (SolidColorBrush)GetValue(BottomColorProperty); }
            set { SetValue(BottomColorProperty, value); }
        }
        public static readonly DependencyProperty
           BottomTextProperty = DependencyProperty.Register(nameof(
           BottomText), typeof(
           string), typeof(
           VerticalButton), new FrameworkPropertyMetadata(
           string.Empty));
        public string BottomText
        {
            get { return (string)GetValue(BottomTextProperty); }
            set { SetValue(BottomTextProperty, value); }
        }
        public static readonly DependencyProperty
           BottomForegroundProperty = DependencyProperty.Register(nameof(
           BottomForeground), typeof(
           SolidColorBrush), typeof(
           VerticalButton), new FrameworkPropertyMetadata(
           Brushes.Transparent));
        public SolidColorBrush BottomForeground
        {
            get { return (SolidColorBrush)GetValue(BottomForegroundProperty); }
            set { SetValue(BottomForegroundProperty, value); }
        }
        public static readonly DependencyProperty
           BottomFontSizeProperty = DependencyProperty.Register(nameof(
           BottomFontSize), typeof(
           double), typeof(
           VerticalButton), new FrameworkPropertyMetadata(
           1.0));
        public double BottomFontSize
        {
            get { return (double)GetValue(BottomFontSizeProperty); }
            set { SetValue(BottomFontSizeProperty, value); }
        }




         public static readonly DependencyProperty CornerRadiusProperty =
    DependencyProperty.Register(
        nameof(CornerRadius),
        typeof(CornerRadius),
        typeof(VerticalButton),
        new FrameworkPropertyMetadata(
            new CornerRadius(0),
            FrameworkPropertyMetadataOptions.AffectsRender,
            OnCornerRadiusChanged));

        public CornerRadius CornerRadius
        {
            get => (CornerRadius)GetValue(CornerRadiusProperty);
            set => SetValue(CornerRadiusProperty, value);
        }
        private static void OnCornerRadiusChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is VerticalButton control)
            {
                // 如果修改的是 CornerRadius，则更新四个独立属性
                if (e.Property == CornerRadiusProperty)
                {
                    var cornerRadius = (CornerRadius)e.NewValue;
                    var bc = new CornerRadius(0);
                    
                    bc.BottomRight = cornerRadius.BottomRight;
                    bc.BottomLeft = cornerRadius.BottomLeft;
                    control.BottomCorner = bc;
                }
            }
        }


        public static readonly DependencyProperty
           BottomCornerProperty = DependencyProperty.Register(nameof(
           BottomCorner), typeof(
           CornerRadius), typeof(
           VerticalButton), new FrameworkPropertyMetadata(
           new CornerRadius(0)));
        public CornerRadius BottomCorner
        {
            get { return (CornerRadius)GetValue(BottomCornerProperty); }
            set { SetValue(BottomCornerProperty, value); }
        }

    }
}
