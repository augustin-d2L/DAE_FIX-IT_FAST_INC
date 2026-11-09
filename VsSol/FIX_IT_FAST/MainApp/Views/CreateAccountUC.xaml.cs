
using MainApp.ViewModels;
using System.Windows;
using System.Windows.Controls;

namespace MainApp.Views
{
    public partial class CreateAccountUC : UserControl
    {
        public CreateAccountUC()
        {
            InitializeComponent();
        }

        private void EmployeePasswordBox_PasswordChanged(
            object sender,
            RoutedEventArgs e)
        {
            if (DataContext is CreateAccountVM vm)
            {
                vm.Password = EmployeePasswordBox.Password;
            }
        }

        private void ConfirmPasswordBox_PasswordChanged(
            object sender,
            RoutedEventArgs e)
        {
            if (DataContext is CreateAccountVM vm)
            {
                vm.ConfirmPassword = ConfirmPasswordBox.Password;
            }
        }
    }
}
