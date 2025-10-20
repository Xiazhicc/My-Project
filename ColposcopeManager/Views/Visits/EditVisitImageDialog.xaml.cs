using ColposcopeManager.ViewModels.Visits;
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
    /// EditVisitImageDialog.xaml 的交互逻辑
    /// </summary>
    public partial class EditVisitImageDialog : UserControl
    {
        public EditVisitImageDialog()
        {
            InitializeComponent();
            this.Loaded += EditVisitImageDialog_Loaded;
            colorPopup.LostFocus += delegate { colorPopup.IsOpen = false; };
            colorPicker.SelectedColorChanged += Picker_SelectedColorChanged;
        }

        private void EditVisitImageDialog_Loaded(object sender, RoutedEventArgs e)
        {
            if (DataContext is EditVisitImageDialogViewModel viewModel)
            {
                viewModel.Loaded(this);
            }
        }
        private void btn_color_click(object sender, RoutedEventArgs e)
        {
            colorPopup.IsOpen = true;
        }
        private void Picker_SelectedColorChanged(object sender, HandyControl.Data.FunctionEventArgs<Color> e)
        {
            btn_color.Background = new SolidColorBrush(e.Info);
        }
    }
}
