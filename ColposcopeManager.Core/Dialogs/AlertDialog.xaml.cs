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
using System.Windows.Shapes;

namespace ColposcopeManager.Core.Dialogs
{
    /// <summary>
    /// AlertDialog.xaml 的交互逻辑
    /// </summary>
    public partial class AlertDialog : Window
    {
        public AlertDialog()
        {
            InitializeComponent();
        }
        public AlertDialog(string type,string message)
        {
            InitializeComponent();
            this.ContentText.Text = message;
        }

        private void Success_Button_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
