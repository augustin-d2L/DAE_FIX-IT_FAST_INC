using MainApp.Services;
using MainApp.Services.navigation;
using MainApp.ViewModels;
using System.ComponentModel;
using System.Text;
using System.Windows;

namespace MainApp.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow(UserSession userSession, INavigationService navigationService)
        {
            InitializeComponent();
            DataContext = new MainVM(navigationService, userSession);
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