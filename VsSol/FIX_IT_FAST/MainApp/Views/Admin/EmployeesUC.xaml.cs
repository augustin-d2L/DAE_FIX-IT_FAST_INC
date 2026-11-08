using System.Windows;
using System.Windows.Controls;

namespace MainApp.Views
{
    /// <summary>
    /// Logique d'interaction pour EmployeesUC.xaml
    /// </summary>
    public partial class EmployeesUC : UserControl
    {
        public EmployeesUC()
        {
            InitializeComponent();
        }

        private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (sender is PasswordBox box)
            {
                box.Tag = box.Password;
            }
        }
    }
}
