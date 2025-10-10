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

namespace ColposcopeManager.UC
{
    /// <summary>
    /// UC_VisitReport3.xaml 的交互逻辑
    /// </summary>
    public partial class UC_VisitReport3 : UserControl
    {
        public UC_VisitReport3()
        {
            InitializeComponent();
            this.IsVisibleChanged += UC_VisitReport_IsVisibleChanged;
        }

        private void UC_VisitReport_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if (DrawCanvas1 != null)
            {
                DrawCanvas1.Clear();
            }
            if (DrawCanvas2 != null)
            {
                DrawCanvas2.Clear();
            }
        }
    }
}
