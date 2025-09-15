using HandyControl.Controls;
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

namespace ColposcopeManager.Views.Visits
{
    /// <summary>
    /// VisitIndexView.xaml 的交互逻辑
    /// </summary>
    public partial class VisitIndexView : UserControl
    {
        public VisitIndexView()
        {
            InitializeComponent();
        }

        private void ScrollViewer_ScrollChanged(object sender, ScrollChangedEventArgs e)
        {
            if (sender is HandyControl.Controls.ScrollViewer sv)
            {
                Orientation orientation = ScrollViewerAttach.GetOrientation(sv);
                if (orientation == Orientation.Horizontal)
                {
                    if (e.ExtentWidthChange != 0)
                    {
                        sv.ScrollToHorizontalOffset(sv.ScrollableWidth);
                    }
                }
            }
        }
    }
}
