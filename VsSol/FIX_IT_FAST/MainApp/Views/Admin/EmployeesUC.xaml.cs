
using System.Windows;
using System.Windows.Controls;
using MaterialDesignThemes.Wpf;

namespace MainApp.Views
{
    public partial class EmployeesUC : UserControl
    {
        public EmployeesUC()
        {
            InitializeComponent();
        }

        private void PasswordBox_PasswordChanged(
            object sender,
            RoutedEventArgs e)
        {
            if (sender is PasswordBox box)
            {
                box.Tag = box.Password;
            }
        }

        private void ResetDialog_Opened(
            object sender,
            DialogOpenedEventArgs e)
        {
            ResetPasswordBox.Clear();
            ResetPasswordConfirmBox.Clear();
        }
    }
}
