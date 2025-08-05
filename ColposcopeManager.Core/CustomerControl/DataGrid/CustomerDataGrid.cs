using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace ColposcopeManager.Core.CustomerControl
{
    public class CustomerDataGrid :System.Windows.Controls.DataGrid
    {
        static CustomerDataGrid()
        {
            //确保了 SvgButton 这个自定义控件在 WPF 应用程序中能够正确地关联到对应的默认样式资源，使得开发人员后续可以通过创建与该控件类型同名的样式定义来定制它的外观和行为等各种表现形式。
            DefaultStyleKeyProperty.OverrideMetadata(typeof(CustomerDataGrid), new FrameworkPropertyMetadata(typeof(CustomerDataGrid)));
        }


    }
}
