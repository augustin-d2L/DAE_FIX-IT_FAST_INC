using MainApp.ViewModels;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace MainApp.Views
{
    public partial class WallboardUC : UserControl
    {
        private Window? _window;
        private KeyBinding? _exitKey;

        public WallboardUC()
        {
            InitializeComponent();
            Loaded += WallboardUC_Loaded;
            Unloaded += WallboardUC_Unloaded;
        }

        // plein écran + raccourci mis sur la window (l'UC a pas toujours le focus)
        private void WallboardUC_Loaded(object sender, RoutedEventArgs e)
        {
            _window = Window.GetWindow(this);
            if (_window == null || _exitKey != null || DataContext is not WallboardVM vm)
                return;

            _exitKey = new KeyBinding(vm.ShowExitCommand, Key.Q, ModifierKeys.Control | ModifierKeys.Shift);
            _window.InputBindings.Add(_exitKey);

            // None avant Maximized sinon la taskbar reste visible
            _window.WindowState = WindowState.Normal;
            _window.WindowStyle = WindowStyle.None;
            _window.WindowState = WindowState.Maximized;
        }

        private void WallboardUC_Unloaded(object sender, RoutedEventArgs e)
        {
            if (_window == null)
                return;

            if (_exitKey != null)
                _window.InputBindings.Remove(_exitKey);
            _exitKey = null;

            _window.WindowStyle = WindowStyle.SingleBorderWindow;
            _window.WindowState = WindowState.Normal;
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
