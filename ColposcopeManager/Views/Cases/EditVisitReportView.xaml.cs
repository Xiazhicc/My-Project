using ColposcopeManager.Core.ViewModels;
using ColposcopeManager.ViewModels.Cases;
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

namespace ColposcopeManager.Views.Cases
{
    /// <summary>
    /// EditVisitReportView.xaml 的交互逻辑
    /// </summary>
    public partial class EditVisitReportView : UserControl
    {
        public EditVisitReportView()
        {
            InitializeComponent();
            this.Loaded += EditVisitReportView_Loaded;
        }

        private void EditVisitReportView_Loaded(object sender, RoutedEventArgs e)
        {
            if (DataContext is EditVisitReportViewModel viewModel)
            {
                viewModel.Loaded(this);
            }
        }
    }
}
