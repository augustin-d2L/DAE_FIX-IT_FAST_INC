
using MainApp.ViewModels;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;

namespace MainApp.Views
{
    public partial class LoginUC : UserControl
    {
        private LoginVM? _viewModel;

        public LoginUC()
        {
            InitializeComponent();

            Loaded += LoginUC_Loaded;
            Unloaded += LoginUC_Unloaded;
            DataContextChanged += LoginUC_DataContextChanged;
        }

        private void LoginUC_Loaded(
            object sender, RoutedEventArgs e)
        {
            AttachViewModel();
        }

        private void LoginUC_Unloaded(
            object sender, RoutedEventArgs e)
        {
            LoginPasswordBox.Clear();
            DetachViewModel();
        }

        private void LoginUC_DataContextChanged(
            object sender,
            DependencyPropertyChangedEventArgs e)
        {
            DetachViewModel();

            if (IsLoaded)
                AttachViewModel();
        }

        private void AttachViewModel()
        {
            DetachViewModel();

            _viewModel = DataContext as LoginVM;

            if (_viewModel != null)
            {
                _viewModel.PropertyChanged +=
                    ViewModel_PropertyChanged;

                if (string.IsNullOrEmpty(_viewModel.PwdInput))
                    LoginPasswordBox.Clear();
            }
        }

        private void DetachViewModel()
        {
            if (_viewModel != null)
            {
                _viewModel.PropertyChanged -=
                    ViewModel_PropertyChanged;

                _viewModel = null;
            }
        }

        private void ViewModel_PropertyChanged(
            object? sender,
            PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(LoginVM.PwdInput)
                && string.IsNullOrEmpty(_viewModel?.PwdInput))
            {
                LoginPasswordBox.Clear();
            }
        }

        private void PasswordBox_PasswordChanged(
            object sender, RoutedEventArgs e)
        {
            if (DataContext is LoginVM vm
                && sender is PasswordBox passwordBox)
            {
                vm.PwdInput = passwordBox.Password;
            }
        }
    }
}
