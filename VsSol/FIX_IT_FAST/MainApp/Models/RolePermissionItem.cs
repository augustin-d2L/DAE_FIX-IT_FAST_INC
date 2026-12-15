
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace MainApp.Models
{
    public class RolePermissionItem : INotifyPropertyChanged
    {
        public Permission Permission { get; set; }

        private string _displayName = string.Empty;

        public string DisplayName
        {
            get => _displayName;
            set
            {
                if (_displayName == value)
                    return;

                _displayName = value;
                OnPropertyChanged();
            }
        }

        private bool _isSelected;

        public bool IsSelected
        {
            get => _isSelected;
            set
            {
                if (_isSelected == value)
                    return;

                _isSelected = value;
                OnPropertyChanged();
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        private void OnPropertyChanged(
            [CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(propertyName));
        }
    }
}
