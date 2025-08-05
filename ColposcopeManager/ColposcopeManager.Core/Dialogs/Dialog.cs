using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace ColposcopeManager.Core.Dialogs
{
    public class Dialog
    {
        public static bool Confirm(string message)
        {
             return (bool)new ConfirmDialog(message).ShowDialog();
        }
        public static void Error(string message) { 
            new AlertDialog("error",message).ShowDialog();
        }
        public static void Info(string message)
        {
            Application.Current.Dispatcher.Invoke(() => {
                new AlertDialog("info",message).ShowDialog();
            });
        }
    }
}
