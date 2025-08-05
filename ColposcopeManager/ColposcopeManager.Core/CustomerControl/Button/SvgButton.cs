using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace ColposcopeManager.Core.CustomerControl
{
    /// <summary>
    /// 按照步骤 1a 或 1b 操作，然后执行步骤 2 以在 XAML 文件中使用此自定义控件。
    ///
    /// 步骤 1a) 在当前项目中存在的 XAML 文件中使用该自定义控件。
    /// 将此 XmlNamespace 特性添加到要使用该特性的标记文件的根
    /// 元素中:
    ///
    ///     xmlns:MyNamespace="clr-namespace:TestCustomer"
    ///
    ///
    /// 步骤 1b) 在其他项目中存在的 XAML 文件中使用该自定义控件。
    /// 将此 XmlNamespace 特性添加到要使用该特性的标记文件的根
    /// 元素中:
    ///
    ///     xmlns:MyNamespace="clr-namespace:TestCustomer;assembly=TestCustomer"
    ///
    /// 您还需要添加一个从 XAML 文件所在的项目到此项目的项目引用，
    /// 并重新生成以避免编译错误:
    ///
    ///     在解决方案资源管理器中右击目标项目，然后依次单击
    ///     “添加引用”->“项目”->[浏览查找并选择此项目]
    ///
    ///
    /// 步骤 2)
    /// 继续操作并在 XAML 文件中使用控件。
    ///
    ///     <MyNamespace:SvgButton/>
    ///
    /// </summary>
    public class SvgButton : Button
    {
        public SvgButton()
        {
           
        }
        static SvgButton()
        {
            //确保了 SvgButton 这个自定义控件在 WPF 应用程序中能够正确地关联到对应的默认样式资源，使得开发人员后续可以通过创建与该控件类型同名的样式定义来定制它的外观和行为等各种表现形式。
            DefaultStyleKeyProperty.OverrideMetadata(typeof(SvgButton), new FrameworkPropertyMetadata(typeof(SvgButton)));
        }
        //子空间
        private Border border;
        private Path pathData;
        public override void OnApplyTemplate()
        {
            //备用方法 Template.FindName(DownButtonKey, this) as Button;
            pathData = GetTemplateChild("pathData") as Path;
            border = GetTemplateChild("border") as Border;
            base.OnApplyTemplate();
            
            this.SizeChanged += CustomControl_SizeChanged;
        }

        private void CustomControl_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            //SetBackground();
            //SetPathFill();
            //SetPathHeight();
            //SetPathWidth();
            //SetCornerRadius();
            //SetBorderBrush();
            //SetPathFillIsMouseOverProperty();
        }
        
       
        private void SetCornerRadius()
        {
            //if (this.CornerRadius == new CornerRadius(0))
            //{
            //    this.CornerRadius = new CornerRadius(0);
            //}
        }
       
        private void SetPathWidth()
        {
            if (this.PathWidth == 0)
            {
                if (this.PathWidthPercentage==0)
                {
                    Console.WriteLine(this.Width);
                    Console.WriteLine(this.ActualWidth);
                    this.PathWidth =this.ActualWidth * 8 / 10;
                }
                else
                {
                    this.PathWidth = this.ActualWidth* this.PathWidthPercentage;
                }
            }
        }
       
        private void SetPathHeight()
        {
            if (this.PathHeight == 0)
            {
                if (this.PathHeightPercentage == 0)
                {
                    this.PathHeight = this.ActualHeight * 8 / 10;
                }
                else
                {
                    this.PathHeight = this.ActualHeight * this.PathHeightPercentage;
                }
            }
        } 
      
        public static readonly DependencyProperty CornerRadiusProperty =
        DependencyProperty.RegisterAttached("CornerRadius", typeof(CornerRadius), typeof(SvgButton), new UIPropertyMetadata(new CornerRadius(0)));
        public CornerRadius CornerRadius
        {
            get { return (CornerRadius)GetValue(CornerRadiusProperty); }
            set { SetValue(CornerRadiusProperty, value); }
        }
        //宽度
        public static readonly DependencyProperty PathWidthProperty =
        DependencyProperty.RegisterAttached("PathWidth", typeof(double), typeof(SvgButton), new UIPropertyMetadata((double)0));
        public double PathWidth
        {
            get { return (double)GetValue(PathWidthProperty); }
            set { SetValue(PathWidthProperty, value); }
        }
        //宽度百分比
        public static readonly DependencyProperty PathWidthPercentageProperty =
        DependencyProperty.RegisterAttached("PathWidthPercentage", typeof(double), typeof(SvgButton), new UIPropertyMetadata((double)0));
        public double PathWidthPercentage
        {
            get { return (double)GetValue(PathWidthPercentageProperty); }
            set { SetValue(PathWidthPercentageProperty, value); }
        }
        //高度
        public static readonly DependencyProperty PathHeightProperty =
        DependencyProperty.RegisterAttached("PathHeight", typeof(double), typeof(SvgButton), new UIPropertyMetadata((double)0));
        public double PathHeight
        {
            get { return (double)GetValue(PathHeightProperty); }
            set { SetValue(PathHeightProperty, value); }
        }
        //高度百分比
        public static readonly DependencyProperty PathHeightPercentageProperty =
        DependencyProperty.RegisterAttached("PathHeightPercentage", typeof(double), typeof(SvgButton), new UIPropertyMetadata((double)0));
        public double PathHeightPercentage
        {
            get { return (double)GetValue(PathHeightPercentageProperty); }
            set { SetValue(PathHeightPercentageProperty, value); }
        } 
        //path颜色
        public static readonly DependencyProperty PathFillProperty =
        DependencyProperty.RegisterAttached("PathFill", typeof(Brush), typeof(SvgButton), new UIPropertyMetadata(Brushes.Transparent));
        public Brush PathFill
        {
            get { return (Brush)GetValue(PathFillProperty); }
            set { SetValue(PathFillProperty, value); }
        }
        //按钮内部图像
        public static readonly DependencyProperty PathDataProperty =
        DependencyProperty.RegisterAttached("PathData", typeof(Geometry), typeof(SvgButton), new UIPropertyMetadata(Geometry.Parse("M874.048 533.333333C863.424 716.629333 716.629333 863.424 533.333333 874.048V917.333333a21.333333 21.333333 0 0 1-42.666666 0v-43.285333C307.370667 863.424 160.576 716.629333 149.952 533.333333H106.666667a21.333333 21.333333 0 0 1 0-42.666666h43.285333C160.576 307.370667 307.370667 160.576 490.666667 149.952V106.666667a21.333333 21.333333 0 0 1 42.666666 0v43.285333c183.296 10.624 330.090667 157.418667 340.714667 340.714667h42.816a21.333333 21.333333 0 1 1 0 42.666666H874.026667z m-42.752 0h-127.786667a21.333333 21.333333 0 0 1 0-42.666666h127.786667C820.778667 330.922667 693.056 203.221333 533.333333 192.704V320a21.333333 21.333333 0 0 1-42.666666 0V192.704C330.922667 203.221333 203.221333 330.944 192.704 490.666667H320a21.333333 21.333333 0 0 1 0 42.666666H192.704c10.517333 159.744 138.24 287.445333 297.962667 297.962667V704a21.333333 21.333333 0 0 1 42.666666 0v127.296c159.744-10.517333 287.445333-138.24 297.962667-297.962667zM512 554.666667a42.666667 42.666667 0 1 1 0-85.333334 42.666667 42.666667 0 0 1 0 85.333334z")));
        public Geometry PathData
        {
            get { return (Geometry)GetValue(PathDataProperty); }
            set { SetValue(PathDataProperty, value); }
        }
        //按钮内部图像 #363a4e
        public static readonly DependencyProperty PathFillIsMouseOverProperty =
        DependencyProperty.RegisterAttached("PathFillIsMouseOver", typeof(Brush), typeof(SvgButton), new UIPropertyMetadata(Brushes.Transparent));
        public Brush PathFillIsMouseOver
        {
            get { return (Brush)GetValue(PathFillIsMouseOverProperty); }
            set { SetValue(PathFillIsMouseOverProperty, value); }
        }
    }
}
