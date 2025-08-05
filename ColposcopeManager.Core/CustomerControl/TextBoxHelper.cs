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
    public static class TextBoxHelper
    {
        public static readonly DependencyProperty HintProperty =
        DependencyProperty.RegisterAttached("Hint", typeof(string), typeof(TextBoxHelper),
        new PropertyMetadata(string.Empty, OnHintChanged));
        public static readonly DependencyProperty HintColorProperty =
        DependencyProperty.RegisterAttached(
            "HintColor",
            typeof(Brush),
            typeof(TextBoxHelper),
            new PropertyMetadata(Brushes.Gray));
        public static readonly DependencyProperty BackgroundColorProperty =
        DependencyProperty.RegisterAttached(
            "BackgroundColor",
            typeof(Brush),
            typeof(TextBoxHelper),
            new PropertyMetadata(Brushes.Transparent));
        public static string GetHint(DependencyObject obj)
        {
            return (string)obj.GetValue(HintProperty);
        }

        public static void SetHint(DependencyObject obj, string value)
        {
            obj.SetValue(HintProperty, value);
        }
        public static Brush GetHintColor(DependencyObject obj)
        {
            return (Brush)obj.GetValue(HintColorProperty);
        }

        public static void SetHintColor(DependencyObject obj, Brush value)
        {
            obj.SetValue(HintColorProperty, value);
        }
        public static Brush GetBackgroundColor(DependencyObject obj)
        {
            return (Brush)obj.GetValue(BackgroundColorProperty);
        }

        public static void SetBackgroundColor(DependencyObject obj, Brush value)
        {
            obj.SetValue(BackgroundColorProperty, value);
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
                        FontSize= textBox.FontSize,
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
