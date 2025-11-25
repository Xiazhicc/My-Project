using ColposcopeManager.Core.Configs;
using ColposcopeManager.Core.Logger;
using ColposcopeManager.Core.Utils;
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
    /// SetHospitalNameDialog.xaml 的交互逻辑
    /// </summary>
    public partial class SetHospitalNameDialog : Window
    {
        public SetHospitalNameDialog()
        {
            InitializeComponent();
        }

        private void Success_Button_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(this.hospitalName.Text))
            {
                tip.Text = "医院名称不能为空";
                tip.Visibility = Visibility.Visible;
                return;
            }
            AppConfig.HospitalName = this.hospitalName.Text.Trim();
            AppConfigHelper.UpdateAppConfig("HospitalName", AppConfig.HospitalName);
            NLogger.Instance.Info("医院名称设置成功");
            this.Close();
        }

        private void Fail_Button_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void Window_MouseDown(object sender, MouseButtonEventArgs e)
        {
            this.DragMove();
        }
    }
}
