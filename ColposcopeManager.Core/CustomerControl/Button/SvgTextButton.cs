using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;

namespace ColposcopeManager.Core.CustomerControl
{
    public class SvgTextButton:SvgButton
    {
        static SvgTextButton()
        {
            //确保了 SvgButton 这个自定义控件在 WPF 应用程序中能够正确地关联到对应的默认样式资源，使得开发人员后续可以通过创建与该控件类型同名的样式定义来定制它的外观和行为等各种表现形式。
            DefaultStyleKeyProperty.OverrideMetadata(typeof(SvgTextButton), new FrameworkPropertyMetadata(typeof(SvgTextButton)));
        }
        public static readonly DependencyProperty IsCheckedProperty =
       DependencyProperty.RegisterAttached("IsChecked", typeof(bool), typeof(SvgTextButton), new UIPropertyMetadata(false));
        public bool IsChecked
        {
            get { return (bool)GetValue(IsCheckedProperty); }
            set { SetValue(IsCheckedProperty, value); }
        }
        public static readonly DependencyProperty IsCheckedBackgroundProperty =
        DependencyProperty.RegisterAttached("IsCheckedBackground", typeof(Brush), typeof(SvgTextButton), new UIPropertyMetadata(Brushes.Transparent));
        public Brush IsCheckedBackground
        {
            get { return (Brush)GetValue(IsCheckedBackgroundProperty); }
            set { SetValue(IsCheckedBackgroundProperty, value); }
        }
        //private bool _isChecked;
        //public bool IsChecked
        //{
        //    get { return _isChecked; }
        //    set
        //    {
        //        if (_isChecked != value)
        //        {
        //            _isChecked = value;
        //            OnPropertyChanged(nameof(IsChecked));
        //        }
        //    }
        //}

        //public event PropertyChangedEventHandler PropertyChanged;

        //protected virtual void OnPropertyChanged(string propertyName)
        //{
        //    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        //}
    }
}
