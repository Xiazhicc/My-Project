using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace ColposcopeManager.Core.CustomerControl
{
    /// <summary>
    /// 开始结束控件  点击开始，再次点击结束
    /// </summary>
    public class StartAndEndButton : System.Windows.Controls.Button
    {
        static StartAndEndButton()
        {
            //确保了 SvgButton 这个自定义控件在 WPF 应用程序中能够正确地关联到对应的默认样式资源，使得开发人员后续可以通过创建与该控件类型同名的样式定义来定制它的外观和行为等各种表现形式。
            DefaultStyleKeyProperty.OverrideMetadata(typeof(StartAndEndButton), new FrameworkPropertyMetadata(typeof(StartAndEndButton)));
        }
        public static readonly DependencyProperty StartTextProperty =
        DependencyProperty.Register("StartText", typeof(string), typeof(StartAndEndButton), new UIPropertyMetadata(""));
        public string StartText
        {
            get { return (string)GetValue(StartTextProperty); }
            set { SetValue(StartTextProperty, value); }
        }
        public static readonly DependencyProperty EndTextProperty =
        DependencyProperty.Register("EndText", typeof(string), typeof(StartAndEndButton), new UIPropertyMetadata(""));
        public string EndText
        {
            get { return (string)GetValue(EndTextProperty); }
            set { SetValue(EndTextProperty, value); }
        }

        public static readonly DependencyProperty StartBackgroundProperty =
        DependencyProperty.RegisterAttached("StartBackground", typeof(Brush), typeof(StartAndEndButton), new UIPropertyMetadata(Brushes.Transparent));
        public Brush StartBackground
        {
            get { return (Brush)GetValue(StartBackgroundProperty); }
            set { SetValue(StartBackgroundProperty, value); }
        }
        public static readonly DependencyProperty EndBackgroundProperty =
        DependencyProperty.RegisterAttached("EndBackground", typeof(Brush), typeof(StartAndEndButton), new UIPropertyMetadata(Brushes.Transparent));
        public Brush EndBackground
        {
            get { return (Brush)GetValue(EndBackgroundProperty); }
            set { SetValue(EndBackgroundProperty, value); }
        }
        public static readonly DependencyProperty CornerRadiusProperty =
        DependencyProperty.RegisterAttached("CornerRadius", typeof(CornerRadius), typeof(StartAndEndButton), new UIPropertyMetadata(new CornerRadius(0)));
        public CornerRadius CornerRadius
        {
            get { return (CornerRadius)GetValue(CornerRadiusProperty); }
            set { SetValue(CornerRadiusProperty, value); }
        }
        // 注册 IsChecked 依赖属性
        public static readonly DependencyProperty IsCheckedProperty =
            DependencyProperty.Register(
                "IsChecked",
                typeof(bool?),
                typeof(StartAndEndButton),
                new FrameworkPropertyMetadata(
                    false,
                    FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
                    OnIsCheckedChanged));

        // CLR 属性包装器
        public bool? IsChecked
        {
            get { return (bool?)GetValue(IsCheckedProperty); }
            set { SetValue(IsCheckedProperty, value); }
        }

        // 属性变更回调
        private static void OnIsCheckedChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var control = (StartAndEndButton)d;
            control.OnIsCheckedChanged((bool?)e.OldValue, (bool?)e.NewValue);
        }

        // 触发事件的方法
        protected virtual void OnIsCheckedChanged(bool? oldValue, bool? newValue)
        {
            RaiseEvent(new RoutedPropertyChangedEventArgs<bool?>(
                oldValue, newValue, IsCheckedChangedEvent));
        }

        // 注册路由事件
        public static readonly RoutedEvent IsCheckedChangedEvent =
            EventManager.RegisterRoutedEvent(
                "IsCheckedChanged",
                RoutingStrategy.Bubble,
                typeof(RoutedPropertyChangedEventHandler<bool?>),
                typeof(StartAndEndButton));

        // CLR 事件包装器
        public event RoutedPropertyChangedEventHandler<bool?> IsCheckedChanged
        {
            add { AddHandler(IsCheckedChangedEvent, value); }
            remove { RemoveHandler(IsCheckedChangedEvent, value); }
        }

        // 点击切换状态
        protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
        {
            base.OnMouseLeftButtonDown(e);
            IsChecked = !IsChecked.GetValueOrDefault();
            e.Handled = true;
        }
    }
}
