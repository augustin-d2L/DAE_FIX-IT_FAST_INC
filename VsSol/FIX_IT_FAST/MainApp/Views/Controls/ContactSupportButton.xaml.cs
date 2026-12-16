using MainApp.ViewModels;
using MainApp.ViewModels.components;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace MainApp.Views.Controls
{
    /// <summary>
    /// Logique d'interaction pour ContactSupport.xaml
    /// </summary>
    public partial class ContactSupportButton : UserControl
    {
       
        public ContactSupportButton()
        {
            InitializeComponent();

            if (DesignerProperties.GetIsInDesignMode(this))
                return;

            DataContext = App.AppHost.Services.GetRequiredService<ContactSupportButtonVM>();

            Unloaded += (_, _) =>
            {
                (DataContext as IDisposable)?.Dispose();
            };
        }
    }
}
