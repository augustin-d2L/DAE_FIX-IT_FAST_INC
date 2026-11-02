using MainApp.ViewModels;
using System.Windows;

namespace MainApp.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow(MainVM mainVM)
        {
            InitializeComponent();

            DataContext = mainVM;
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