using ColposcopeManager.Configs;
using ColposcopeManager.Event;
using Prism.Events;
using System.Diagnostics;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace ColposcopeManager
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly IEventAggregator _eventAggregator;
        public MainWindow(IEventAggregator eventAggregator)
        {
            InitializeComponent();
            _eventAggregator = eventAggregator;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            _eventAggregator.GetEvent<NavigateRequestedEvent>().Publish(ModuleType.IndexView);
        }
    }
}