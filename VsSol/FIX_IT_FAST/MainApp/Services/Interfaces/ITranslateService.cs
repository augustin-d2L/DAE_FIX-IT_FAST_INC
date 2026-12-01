using System;
using System.Collections.Generic;
using System.Text;

namespace MainApp.Services.Interfaces
{
    public interface ITranslateService
    {
        string CurrentLanguage { get; }
        event Action? LanguageChanged;
        void SetLanguage(string codeAlpha2);
        string T(string key);
    }
}
