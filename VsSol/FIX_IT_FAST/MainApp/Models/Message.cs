using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace MainApp.Models
{
    public class Message : INotifyPropertyChanged
    {
        [Key]
        public int Id { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public DateTime CreatedAt { get; set; }
        private bool _isRead;
        public bool IsRead
        {
            get => _isRead;
            set
            {
                if (_isRead == value) return;
                _isRead = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsRead)));
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        //link to the user who sent the message
        public string SenderId { get; set; }
        public User Sender { get; set; }

        public Message()
        {
                    
        }

        public Message(string Title, string Content, User Sender)
        {
            this.Title = Title.Trim();
            this.Content = Content.Trim();
            this.Sender = Sender;

            this.CreatedAt = DateTime.Now;
            this.IsRead = false;
        }
    }
}