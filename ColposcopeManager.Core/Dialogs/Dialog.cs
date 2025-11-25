using ColposcopeManager.Core.Logger;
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
        public static void Error(string message, bool isLog = false)
        {
            if (isLog)
            {
                NLogger.Instance.Error(message);
            }
            new AlertDialog("error", message).ShowDialog();
        }
        public static void Error(string message, string message2, bool isShow = true)
        {
            NLogger.Instance.Error(message2);
            if (isShow)
                new AlertDialog("error", message).ShowDialog();
            //Application.Current.Dispatcher.Invoke(() =>
            //{
            //    new AlertDialog("info", message).ShowDialog();
            //});
        }
        public static void Info(string message, bool isLog = false)
        {
            if (isLog)
            {
                NLogger.Instance.Info(message);
            }
            new AlertDialog("info", message).ShowDialog();
            //Application.Current.Dispatcher.Invoke(() =>
            //{
            //    new AlertDialog("info", message).ShowDialog();
            //});
        }
        public static void Info(string message, string message2, bool isShow = true)
        {
            NLogger.Instance.Info(message2);
            if (isShow)
                new AlertDialog("info", message).ShowDialog();
            //Application.Current.Dispatcher.Invoke(() =>
            //{
            //    new AlertDialog("info", message).ShowDialog();
            //});
        }

        public static void SetHospitalName()
        {
            new SetHospitalNameDialog().Show();
        }
    }
}
