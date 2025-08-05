using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;
using System.Windows;

namespace ColposcopeManager.Core.CustomerControl
{
    public class LeftImgRightTextButton : System.Windows.Controls.Button
    {
        static LeftImgRightTextButton()
        {
            //确保了 SvgButton 这个自定义控件在 WPF 应用程序中能够正确地关联到对应的默认样式资源，使得开发人员后续可以通过创建与该控件类型同名的样式定义来定制它的外观和行为等各种表现形式。
            DefaultStyleKeyProperty.OverrideMetadata(typeof(LeftImgRightTextButton), new FrameworkPropertyMetadata(typeof(LeftImgRightTextButton)));
        }
        public static readonly DependencyProperty CornerRadiusProperty =
      DependencyProperty.RegisterAttached("CornerRadius", typeof(CornerRadius), typeof(LeftImgRightTextButton), new UIPropertyMetadata(new CornerRadius(0)));
        public CornerRadius CornerRadius
        {
            get { return (CornerRadius)GetValue(CornerRadiusProperty); }
            set { SetValue(CornerRadiusProperty, value); }
        }
        public bool IsSelected
        {
            get => (bool)GetValue(IsSelectedProperty);
            set => SetValue(IsSelectedProperty, value);
        }

        public static readonly DependencyProperty IsSelectedProperty = DependencyProperty.Register(
            nameof(IsSelected),
            typeof(bool),
            typeof(LeftImgRightTextButton),
            new PropertyMetadata(false)
        );
        //按钮内部图像 #363a4e
        public static readonly DependencyProperty PathFillIsMouseOverProperty =
        DependencyProperty.RegisterAttached("PathFillIsMouseOver", typeof(Brush), typeof(LeftImgRightTextButton), new UIPropertyMetadata(Brushes.Transparent));
        public Brush PathFillIsMouseOver
        {
            get { return (Brush)GetValue(PathFillIsMouseOverProperty); }
            set { SetValue(PathFillIsMouseOverProperty, value); }
        }
        public static readonly DependencyProperty BackgroundIsMouseOverProperty =
        DependencyProperty.RegisterAttached("BackgroundIsMouseOver", typeof(Brush), typeof(LeftImgRightTextButton), new UIPropertyMetadata(Brushes.Transparent));
        public Brush BackgroundIsMouseOver
        {
            get { return (Brush)GetValue(BackgroundIsMouseOverProperty); }
            set { SetValue(BackgroundIsMouseOverProperty, value); }
        }

        public static readonly DependencyProperty PathDataProperty =
        DependencyProperty.RegisterAttached("PathData", typeof(Geometry), typeof(LeftImgRightTextButton), new UIPropertyMetadata(Geometry.Parse("M874.048 533.333333C863.424 716.629333 716.629333 863.424 533.333333 874.048V917.333333a21.333333 21.333333 0 0 1-42.666666 0v-43.285333C307.370667 863.424 160.576 716.629333 149.952 533.333333H106.666667a21.333333 21.333333 0 0 1 0-42.666666h43.285333C160.576 307.370667 307.370667 160.576 490.666667 149.952V106.666667a21.333333 21.333333 0 0 1 42.666666 0v43.285333c183.296 10.624 330.090667 157.418667 340.714667 340.714667h42.816a21.333333 21.333333 0 1 1 0 42.666666H874.026667z m-42.752 0h-127.786667a21.333333 21.333333 0 0 1 0-42.666666h127.786667C820.778667 330.922667 693.056 203.221333 533.333333 192.704V320a21.333333 21.333333 0 0 1-42.666666 0V192.704C330.922667 203.221333 203.221333 330.944 192.704 490.666667H320a21.333333 21.333333 0 0 1 0 42.666666H192.704c10.517333 159.744 138.24 287.445333 297.962667 297.962667V704a21.333333 21.333333 0 0 1 42.666666 0v127.296c159.744-10.517333 287.445333-138.24 297.962667-297.962667zM512 554.666667a42.666667 42.666667 0 1 1 0-85.333334 42.666667 42.666667 0 0 1 0 85.333334z")));
        public Geometry PathData
        {
            get { return (Geometry)GetValue(PathDataProperty); }
            set { SetValue(PathDataProperty, value); }
        }

        //path颜色
        public static readonly DependencyProperty PathFillProperty =
        DependencyProperty.RegisterAttached("PathFill", typeof(Brush), typeof(LeftImgRightTextButton), new UIPropertyMetadata(Brushes.Transparent));
        public Brush PathFill
        {
            get { return (Brush)GetValue(PathFillProperty); }
            set { SetValue(PathFillProperty, value); }
        }

        //宽度
        public static readonly DependencyProperty PathWidthProperty =
        DependencyProperty.RegisterAttached("PathWidth", typeof(double), typeof(LeftImgRightTextButton), new UIPropertyMetadata((double)0));
        public double PathWidth
        {
            get { return (double)GetValue(PathWidthProperty); }
            set { SetValue(PathWidthProperty, value); }
        }
        //高度
        public static readonly DependencyProperty PathHeightProperty =
        DependencyProperty.RegisterAttached("PathHeight", typeof(double), typeof(LeftImgRightTextButton), new UIPropertyMetadata((double)0));
        public double PathHeight
        {
            get { return (double)GetValue(PathHeightProperty); }
            set { SetValue(PathHeightProperty, value); }
        }
        //按钮内部图像 #363a4e
        public static readonly DependencyProperty IsMouseOverBackgroundProperty =
        DependencyProperty.RegisterAttached("IsMouseOverBackground", typeof(Brush), typeof(LeftImgRightTextButton), new UIPropertyMetadata(Brushes.Transparent));
        public Brush IsMouseOverBackground
        {
            get { return (Brush)GetValue(IsMouseOverBackgroundProperty); }
            set { SetValue(IsMouseOverBackgroundProperty, value); }
        }
    }
}
