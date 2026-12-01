using MainApp.Services;
using MainApp.Services.Interfaces;
using MainApp.Services.navigation;
using MainApp.ViewModels;
using System.ComponentModel;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace MainApp.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow(UserSession userSession, INavigationService navigationService, ITranslateService translateService)
        {
            InitializeComponent();
            DataContext = new MainVM(navigationService, userSession, translateService);
            PreviewMouseLeftButtonDown += Window_PreviewMouseLeftButtonDown;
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

        private void Window_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            Button? button = null;
            var element = e.OriginalSource as DependencyObject;

            while (element != null)
            {
                if (element is Button b)
                {
                    button = b;
                }

                if (element is DataGridRow && button != null)
                {
                    e.Handled = true;
                    if (button.Command?.CanExecute(button.CommandParameter) == true)
                    {
                        button.Command.Execute(button.CommandParameter);
                    }
                      
                    return;
                }

                element = element is Visual ? VisualTreeHelper.GetParent(element) : null;
            }
        }
    }
}