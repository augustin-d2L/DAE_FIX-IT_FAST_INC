using MainApp.Services;
using MainApp.ViewModels;
using System.ComponentModel;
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

namespace MainApp.Views
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow(IDisctrictService districtService, ITicketUrgencyService ticketUrgencyService, ITicketService ticketService)
        {
            //NOTE: DataContext ne devrait pas avoir besoin dêtre redefini pour chaque nouvelle fenetre, si besoin avrertir henri
            InitializeComponent();
            DataContext = new MainVM(districtService, ticketUrgencyService, ticketService);
        }
        private void Window_Closing(object sender, CancelEventArgs e)
        {
            if (DataContext is MainVM vm)
            {
                bool canClose = vm.Close(true);
                if (!canClose)
                    e.Cancel = true;
            }
        }
    }
}