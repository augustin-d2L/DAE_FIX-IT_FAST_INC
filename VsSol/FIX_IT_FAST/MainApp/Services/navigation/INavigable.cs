using System;
using System.Collections.Generic;
using System.Text;

namespace MainApp.Services.navigation
{
    public interface INavigable
    {
        void OnNavigatedTo(object? parameter);
    }
}
