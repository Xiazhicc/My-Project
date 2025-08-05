using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows;

namespace ColposcopeManager.Core.CustomerControl
{
    public class HintTextBox : TextBox
    {
        public HintTextBox()
        {
        }
        static HintTextBox()
        {
            //确保了 SvgButton 这个自定义控件在 WPF 应用程序中能够正确地关联到对应的默认样式资源，使得开发人员后续可以通过创建与该控件类型同名的样式定义来定制它的外观和行为等各种表现形式。
            DefaultStyleKeyProperty.OverrideMetadata(typeof(HintTextBox), new FrameworkPropertyMetadata(typeof(HintTextBox)));
        }
        public string Hint
        {
            get { return (string)GetValue(HintProperty); }
            set { SetValue(HintProperty, value); } // 确保有 setter
        }
        public static readonly DependencyProperty HintProperty =
        DependencyProperty.RegisterAttached("Hint", typeof(string), typeof(HintTextBox),
        new PropertyMetadata(string.Empty, OnHintChanged));
        public Brush HintColor
        {
            get { return (Brush)GetValue(HintColorProperty); }
            set { SetValue(HintColorProperty, value); }
        }
        public static readonly DependencyProperty HintColorProperty =
        DependencyProperty.RegisterAttached(
            "HintColor",
            typeof(Brush),
            typeof(HintTextBox),
            new PropertyMetadata(Brushes.Gray));
        public static readonly DependencyProperty BackgroundColorProperty =
        DependencyProperty.RegisterAttached(
            "BackgroundColor",
            typeof(Brush),
            typeof(HintTextBox),
            new PropertyMetadata(Brushes.Transparent));
        public Brush BackgroundColor
        {
            get { return (Brush)GetValue(BackgroundColorProperty); }
            set { SetValue(BackgroundColorProperty, value); }
        }
        public static string GetHint(DependencyObject obj)
        {
            return (string)obj.GetValue(HintProperty);
        }
        public static Brush GetHintColor(DependencyObject obj)
        {
            return (Brush)obj.GetValue(HintColorProperty);
        }
        public static Brush GetBackgroundColor(DependencyObject obj)
        {
            return (Brush)obj.GetValue(BackgroundColorProperty);
        }

        private static void OnHintChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is TextBox textBox)
            {
                textBox.Loaded += (s, args) => UpdateHint(textBox);
                textBox.GotFocus += (s, args) => UpdateHint(textBox);
                textBox.LostFocus += (s, args) => UpdateHint(textBox);
                textBox.TextChanged += (s, ev) => UpdateHint(textBox);
            }
        }

        private static void UpdateHint(TextBox textBox)
        {
            if (string.IsNullOrEmpty(textBox.Text) && !textBox.IsFocused)
            {
                var hint = GetHint(textBox);
                var hintColor = GetHintColor(textBox);
                var visual = new VisualBrush()
                {
                    AlignmentX = AlignmentX.Left,
                    AlignmentY = AlignmentY.Center,
                    Stretch = Stretch.None,
                    Visual = new TextBlock()
                    {
                        Text = hint,
                        Foreground = hintColor,
                        Margin = new Thickness(2, 0, 0, 0)
                    }
                };
                textBox.Background = visual;
            }
            else
            {
                textBox.Background = GetBackgroundColor(textBox);
            }
        }
    }
}
