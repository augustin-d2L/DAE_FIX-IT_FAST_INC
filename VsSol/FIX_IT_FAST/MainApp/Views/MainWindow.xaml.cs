using MainApp.Services;
using MainApp.ViewModels;
using System.ComponentModel;
using System.Text;
using System.Windows;

namespace MainApp.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow(AuthService authService,UserSession userSession,  IDisctrictService districtService, ITicketUrgencyService ticketUrgencyService,  ITicketService ticketService)
        {
            InitializeComponent();
            DataContext = new MainVM(authService, userSession, districtService, ticketUrgencyService, ticketService);
        }

        private void Window_Closing(
            object sender,
            System.ComponentModel.CancelEventArgs e)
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