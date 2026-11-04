using System;
using System.Collections.Generic;
using System.Text;

namespace MainApp.Services.navigation
{
    public class NavigationEventArgs : EventArgs
    {
        public string From { get; init; } = "";
        public string To { get; init; } = "";
        public object? Parameter { get; init; }
    }
}
