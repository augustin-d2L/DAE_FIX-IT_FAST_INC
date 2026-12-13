
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace MainApp.Helpers.Behaviors
{
    public static class InputBehavior
    {
        public static readonly DependencyProperty NoWhitespaceProperty =
            DependencyProperty.RegisterAttached(
                "NoWhitespace",
                typeof(bool),
                typeof(InputBehavior),
                new PropertyMetadata(false, OnNoWhitespaceChanged));

        public static bool GetNoWhitespace(DependencyObject obj)
        {
            return (bool)obj.GetValue(NoWhitespaceProperty);
        }

        public static void SetNoWhitespace(
            DependencyObject obj, bool value)
        {
            obj.SetValue(NoWhitespaceProperty, value);
        }

        private static void OnNoWhitespaceChanged(
            DependencyObject d,
            DependencyPropertyChangedEventArgs e)
        {
            if (d is not TextBox && d is not PasswordBox)
                return;

            if (d is not UIElement element)
                return;

            if ((bool)e.NewValue)
            {
                element.PreviewKeyDown += OnPreviewKeyDown;
                element.PreviewTextInput += OnPreviewTextInput;

                DataObject.AddPastingHandler(
                    element, OnPaste);
            }
            else
            {
                element.PreviewKeyDown -= OnPreviewKeyDown;
                element.PreviewTextInput -= OnPreviewTextInput;

                DataObject.RemovePastingHandler(
                    element, OnPaste);
            }
        }

        private static void OnPreviewKeyDown(
            object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Space)
            {
                e.Handled = true;
            }
        }

        private static void OnPreviewTextInput(
            object sender, TextCompositionEventArgs e)
        {
            if (e.Text.Any(char.IsWhiteSpace))
            {
                e.Handled = true;
            }
        }

        private static void OnPaste(
            object sender, DataObjectPastingEventArgs e)
        {
            if (!e.DataObject.GetDataPresent(DataFormats.UnicodeText))
            {
                e.CancelCommand();
                return;
            }

            var text = e.DataObject.GetData(
                DataFormats.UnicodeText) as string;

            if (text == null || text.Any(char.IsWhiteSpace))
            {
                e.CancelCommand();
            }
        }
    }
}
