using MainApp.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows;

namespace MainApp.Services
{
    public class TranslateService : ITranslateService
    {
        private const string Prefix = "Views/Styles/Strings";

        public string CurrentLanguage { get; private set; } = "en";

        public event Action LanguageChanged;

        public void SetLanguage(string lang)
        {
            var merged = Application.Current.Resources.MergedDictionaries;

            var newDict = new ResourceDictionary
            {
                Source = new Uri($"pack://application:,,,/Views/Styles/Strings.{lang}.xaml", UriKind.Absolute)
            };

            var index = merged.ToList().FindIndex(d => d.Source?.OriginalString.Contains("/Strings.", StringComparison.OrdinalIgnoreCase) == true);

            if (index >= 0)
            {
                merged[index] = newDict;
            } else
            {
                merged.Add(newDict);
            }

            CurrentLanguage = lang;
            LanguageChanged?.Invoke();
        }

        public string T(string key) => Application.Current.TryFindResource(key) is string value ? value : $"[{key}]";
        
    }
}
