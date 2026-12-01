using MainApp.Helpers.Commands;
using MainApp.Services.Interfaces;
using MainApp.Services.navigation;
using MainApp.ViewModels.@base;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using System.Windows;
using System.Windows.Input;

namespace MainApp.ViewModels.components
{
    internal class LanguageToggleVM : BaseVM
    {
        public ICommand ToggleLanguageCommand { get; }

        public string ButtonText =>  _translateService.CurrentLanguage == "fr" ? "EN" : "FR";

        public LanguageToggleVM(INavigationService navigation, ITranslateService translateService) : base(navigation, translateService)
        {
            ToggleLanguageCommand = new RelaisCommande(Toggle);
        }

        private void Toggle()
        {
            var next = _translateService.CurrentLanguage == "fr" ? "en" : "fr";
            _translateService.SetLanguage(next);
        }

        protected override void OnLanguageChanged()
        {
            OnPropertyChanged(nameof(ButtonText));
        }
    }
}
