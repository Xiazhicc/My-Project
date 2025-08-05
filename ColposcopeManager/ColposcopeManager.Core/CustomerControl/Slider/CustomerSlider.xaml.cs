using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media;

namespace ColposcopeManager.Core.CustomerControl.CustomerControl.Slider
{
    /// <summary>
    /// Page1.xaml 的交互逻辑
    /// </summary>
    public partial class CustomerSlider : UserControl
    {
        // 定义依赖属性
        public static readonly DependencyProperty UnitProperty = DependencyProperty.Register(
            nameof(Unit), typeof(string), typeof(CustomerSlider), new PropertyMetadata("s"));

        public static readonly DependencyProperty DescProperty = DependencyProperty.Register(
            nameof(Desc), typeof(string), typeof(CustomerSlider), new PropertyMetadata("音量："));

        public static readonly DependencyProperty ProgressProperty = DependencyProperty.Register(
            nameof(Progress), typeof(double), typeof(CustomerSlider), new PropertyMetadata(0.0));

        public static readonly DependencyProperty MinValueProperty = DependencyProperty.Register(
            nameof(MinValue), typeof(double), typeof(CustomerSlider), new PropertyMetadata(0.0));

        public static readonly DependencyProperty MaxValueProperty = DependencyProperty.Register(
            nameof(MaxValue), typeof(double), typeof(CustomerSlider), new PropertyMetadata(50.0));

        public static readonly DependencyProperty CurValueProperty = DependencyProperty.Register(
            nameof(CurValue), typeof(double), typeof(CustomerSlider), new PropertyMetadata(0.0, OnCurValueChanged));

        public static readonly DependencyProperty ShowTipProperty = DependencyProperty.Register(
            nameof(ShowTip), typeof(bool), typeof(CustomerSlider), new PropertyMetadata(false));

        public static readonly DependencyProperty TWidthProperty = DependencyProperty.Register(
            nameof(TWidth), typeof(double), typeof(CustomerSlider), new PropertyMetadata(300.0));

        public static readonly DependencyProperty FreqProperty = DependencyProperty.Register(
            nameof(Freq), typeof(double), typeof(CustomerSlider), new PropertyMetadata(1.0));

        public static readonly DependencyProperty ForeColorProperty = DependencyProperty.Register(
            nameof(ForeColor), typeof(Brush), typeof(CustomerSlider), new PropertyMetadata(Brushes.White));

        // 事件
        public event Action<double> GetCurValue;

        // 构造函数
        public CustomerSlider()
        {
            InitializeComponent();
            if (!_contentLoaded)
            {
                _contentLoaded = true;
                Uri resourceLocator = new Uri("/ColposcopeManager.Core.CustomerControl;component/CustomerControl/Slider/CustomerSlider.xaml", UriKind.Relative);
                Application.LoadComponent(this, resourceLocator);
            }
            DataContext = this;
            Loaded += CustomerSlider_Loaded;
            Progress = 0;
        }

        // 属性
        public string Unit
        {
            get => (string)GetValue(UnitProperty);
            set => SetValue(UnitProperty, value);
        }

        public string Desc
        {
            get => (string)GetValue(DescProperty);
            set => SetValue(DescProperty, value);
        }

        public double Progress
        {
            get => (double)GetValue(ProgressProperty);
            private set => SetValue(ProgressProperty, value);
        }

        public double MinValue
        {
            get => (double)GetValue(MinValueProperty);
            set => SetValue(MinValueProperty, value);
        }

        public double MaxValue
        {
            get => (double)GetValue(MaxValueProperty);
            set => SetValue(MaxValueProperty, value);
        }

        public double CurValue
        {
            get => (double)GetValue(CurValueProperty);
            set => SetValue(CurValueProperty, value);
        }

        public bool ShowTip
        {
            get => (bool)GetValue(ShowTipProperty);
            set => SetValue(ShowTipProperty, value);
        }

        public double TWidth
        {
            get => (double)GetValue(TWidthProperty);
            set => SetValue(TWidthProperty, value);
        }

        public double Freq
        {
            get => (double)GetValue(FreqProperty);
            set => SetValue(FreqProperty, value);
        }

        public Brush ForeColor
        {
            get => (Brush)GetValue(ForeColorProperty);
            set => SetValue(ForeColorProperty, value);
        }

        // 事件处理
        private void CustomerSlider_Loaded(object sender, RoutedEventArgs e)
        {
            UpdateProgress();
        }

        private static void OnCurValueChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var slider = d as CustomerSlider;
            slider?.UpdateProgress();
            slider?.GetCurValue?.Invoke(slider.CurValue);
        }

        private void UpdateProgress()
        {
            if (CurValue == 0)
            {
                Progress = 0;
            }
            else
            if (MinValue < 0)
            {
                double offset = -MinValue;
                Progress = Math.Abs((CurValue + offset) / (MaxValue + offset));
            }
            else if (MinValue > 0)
            {
                double offset = MinValue;
                Progress = Math.Abs((CurValue - offset) / (MaxValue - offset));
            }
            else
            {
                Progress = Math.Abs(CurValue / (MaxValue + MinValue));
            }
        }


        private void Slider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            UpdateProgress();
        }
    }
}