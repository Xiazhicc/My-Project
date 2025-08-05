using ColposcopeManager.Core.ViewModels;
using HandyControl.Controls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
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
    /// CaseReportView.xaml 的交互逻辑
    /// </summary>
    public partial class CaseReportView : UserControl
    {
        public CaseReportView()
        {
            InitializeComponent();
            this.Loaded += CaseReportView_Loaded;
            colorPopup.LostFocus += delegate { colorPopup.IsOpen = false; };
            colorPicker.SelectedColorChanged += Picker_SelectedColorChanged;
        }

        private void CaseReportView_Loaded(object sender, RoutedEventArgs e)
        {
            if (DataContext is DockViewModel viewModel)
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
        private void MagnifierCheckedChanged(object sender, RoutedEventArgs e)
        {
            if (sender is ToggleButton cb)
            {
                if (cb.IsChecked.Value)
                {
                    Magnifier magnifier = Magnifier.GetInstance(DrawViewer) as Magnifier;
                    if (magnifier == null)
                    {
                        magnifier = new Magnifier();
                        magnifier.HorizontalOffset = -16;
                        magnifier.VerticalOffset = -16;
                        magnifier.Scale = 3;
                        Magnifier.SetInstance(DrawViewer, magnifier);
                    }
                    else
                    {
                        magnifier.Target = DrawViewer;
                    }
                    //DrawViewer.add
                }
                else
                {
                    var magnifier = Magnifier.GetInstance(DrawViewer);
                    //magnifier.Visibility = Visibility.Collapsed;
                    magnifier.Target = null;
                }
            }
        }

    }
}
