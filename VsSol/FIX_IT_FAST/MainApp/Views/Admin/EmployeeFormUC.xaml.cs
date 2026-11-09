using System.Windows;
using System.Windows.Controls;

namespace MainApp.Views
{
    /// <summary>
    /// Logique d'interaction pour EmployeeFormUC.xaml
    /// </summary>
    public partial class EmployeeFormUC : UserControl
    {
        public EmployeeFormUC()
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
