using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Input;

namespace MainApp.Helpers.Commands
{
    internal class AsyncRelayCommand : ICommand
    {
        private readonly Func<object?, Task> _command;

        private readonly Func<object?, bool> _executable;

        private bool _inProgess;

        public AsyncRelayCommand(Func<Task> command, Func<bool>? executable = null)
        {
            _command = _ => command();

            if (executable != null)
                _executable = _ => executable();
        }

        public AsyncRelayCommand(Func<object?, Task> command, Func<object?, bool>? executable = null)
        {
            _command = command;
            _executable = executable;
        }

        public bool InProgress
        {
            get => _inProgess;
            private set
            {
                _inProgess = value;
                RaiseCanExecuteChanged();
            }
        }

        public event EventHandler? CanExecuteChanged;

        public bool CanExecute(object? parameter) =>
            !InProgress && (_executable == null || _executable(parameter));

        public async void Execute(object? parameter)
        {
            await ExecuteAsync(parameter);
        }

        public async Task ExecuteAsync(object? parameter)
        {
            if (!CanExecute(parameter))
                return;

            try
            {
                InProgress = true;
                await _command(parameter);
            }
            catch (Exception e)
            {
                // Sans ce catch, une exception dans un async void ferme l'application
                MessageBox.Show(e.Message, "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                InProgress = false;
            }
        }

        public void RaiseCanExecuteChanged() =>
            CanExecuteChanged?.Invoke(this, EventArgs.Empty);
    }
}
