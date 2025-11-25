using ColposcopeManager.Core.CustomerControl;
using ColposcopeManager.Core.Events;
using ColposcopeManager.Core.Model;
using ColposcopeManager.DBService.DBDals.User;
using Prism.Events;
using Prism.Services.Dialogs;
using System;
using System.Collections.Generic;
using System.Diagnostics;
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

namespace ColposcopeManager.Views
{
    /// <summary>
    /// LoginView.xaml 的交互逻辑
    /// </summary>
    public partial class LoginView : Window
    {
        private readonly IUserService _userService;
        private readonly IEventAggregator _eventAggregator;
        public LoginView(IUserService userService, IEventAggregator eventAggregator)
        {
            InitializeComponent();
            _userService = userService;
            _eventAggregator = eventAggregator;
            // 在Window代码中订阅
            _eventAggregator.GetEvent<LoginSuccessEvent>().Subscribe(LoginSuccess);
#if DEBUG
            Loaded += LoginView_Loaded;
#endif
        }

        private void LoginView_Loaded(object sender, RoutedEventArgs e)
        {
            var user1 = new UserModel("admin", "123456", 1, 0);
            _eventAggregator.GetEvent<LoginSuccessEvent>().Publish(user1);
        }

        private void LoginSuccess(UserModel model)
        {
            _eventAggregator.GetEvent<LoginSuccessEvent>().Unsubscribe(LoginSuccess);
            this.DialogResult = true;
            this.Close();
        }
        private void input_PasW_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (sender is PasswordBox pb)
            {
                PasswordBoxAttached.SetPassword(pb, pb.Password);
            }
        }

        private void Register_Click(object sender, RoutedEventArgs e)
        {
            RegisterTip.Visibility = Visibility.Collapsed;
            RegisterWindow rd = new RegisterWindow();
            rd.Owner = this;
            rd.WindowStartupLocation = WindowStartupLocation.CenterOwner;
            rd.ShowDialog();
        }

        private void Window_MouseDown(object sender, MouseButtonEventArgs e)
        {
            this.DragMove();
        }
    }
}
