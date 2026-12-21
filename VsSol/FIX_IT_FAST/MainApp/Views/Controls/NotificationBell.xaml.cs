using MainApp.ViewModels.components;
using Microsoft.Extensions.DependencyInjection;
using System.ComponentModel;
using System.Windows.Controls;

namespace MainApp.Views.Controls
{
    public partial class NotificationBell : UserControl
    {
        public NotificationBell()
        {
            InitializeComponent();

            if (DesignerProperties.GetIsInDesignMode(this))
                return;

            DataContext = App.AppHost!.Services.GetRequiredService<NotificationBellVM>();

            // sinon le VM reste abonné au monitor (singleton) après avoir quitté la page
            Unloaded += (_, _) =>
            {
                (DataContext as IDisposable)?.Dispose();
            };
        }
    }
}
