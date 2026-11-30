using MainApp.Models;
using MainApp.ViewModels;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace MainApp.Views
{
    public partial class CreateTicketUC : UserControl
    {
        public CreateTicketUC()
        {
            InitializeComponent();
        }

        private CreateTicketVM? VM => DataContext as CreateTicketVM;

        private void EmailBox_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (VM == null || !VM.HasDomainSuggestions)
                return;

            switch (e.Key)
            {
                case Key.Down:
                    SuggestionsList.SelectedIndex = 0;
                    SuggestionsList.UpdateLayout();

                    (SuggestionsList.ItemContainerGenerator
                        .ContainerFromIndex(0) as ListBoxItem)?.Focus();

                    e.Handled = true;
                    break;

                case Key.Enter:
                case Key.Tab:
                    Apply(VM.DomainSuggestions[0]);
                    e.Handled = true;
                    break;

                case Key.Escape:
                    VM.ClearDomainSuggestions();
                    e.Handled = true;
                    break;
            }
        }

        private void SuggestionsList_PreviewKeyDown(
            object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter &&
                SuggestionsList.SelectedItem is CompanyDomain suggestion)
            {
                Apply(suggestion);
                e.Handled = true;
            }
            else if (e.Key == Key.Escape)
            {
                VM?.ClearDomainSuggestions();
                EmailBox.Focus();
                e.Handled = true;
            }
        }

        private void SuggestionsList_PreviewMouseLeftButtonUp(
            object sender, MouseButtonEventArgs e)
        {
            if (SuggestionsList.SelectedItem is CompanyDomain suggestion)
            {
                Apply(suggestion);
            }
        }

        private void Apply(CompanyDomain suggestion)
        {
            VM?.ApplySuggestion(suggestion);

            EmailBox.Focus();
            EmailBox.CaretIndex = EmailBox.Text.Length;
        }

        private void EmailBox_LostKeyboardFocus(
            object sender, KeyboardFocusChangedEventArgs e)
        {
            if (e.NewFocus is DependencyObject target &&
                SuggestionsList.IsAncestorOf(target))
            {
                return;
            }

            VM?.ClearDomainSuggestions();
        }

        private void SuggestionsList_LostKeyboardFocus(
            object sender, KeyboardFocusChangedEventArgs e)
        {
            if (e.NewFocus == EmailBox ||
                (e.NewFocus is DependencyObject target &&
                 SuggestionsList.IsAncestorOf(target)))
            {
                return;
            }

            VM?.ClearDomainSuggestions();
        }
    }
}