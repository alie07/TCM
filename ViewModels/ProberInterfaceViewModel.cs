using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using System.Windows;

namespace TestCellManager.ViewModels
{
    public class ProberInterfaceViewModel : INotifyPropertyChanged
    {
        #region Private Fields
        private string _status = "Initialized";
        private ObservableCollection<MessageItem> _messages;
        private ICommand _clearLogCommand;
        #endregion

        #region Public Properties
        public string Status
        {
            get => _status;
            set
            {
                _status = value;
                OnPropertyChanged();
            }
        }

        public ObservableCollection<MessageItem> Messages
        {
            get => _messages ??= new ObservableCollection<MessageItem>();
            set
            {
                _messages = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(MessageCount));
            }
        }

        public int MessageCount => Messages?.Count ?? 0;

        public ICommand ClearLogCommand
        {
            get => _clearLogCommand ??= new RelayCommand(ClearLog);
        }
        #endregion

        #region Constructor
        public ProberInterfaceViewModel()
        {
            Messages = new ObservableCollection<MessageItem>();
        }
        #endregion

        #region Public Methods
        public void AddInboundMessage(string message)
        {
            var messageItem = new MessageItem
            {
                Text = message,
                Direction = MessageDirection.Inbound,
                Timestamp = DateTime.Now
            };

            Application.Current.Dispatcher.Invoke(() =>
            {
                Messages.Add(messageItem);
                OnPropertyChanged(nameof(MessageCount));
            });
        }

        public void AddOutboundMessage(string message)
        {
            var messageItem = new MessageItem
            {
                Text = message,
                Direction = MessageDirection.Outbound,
                Timestamp = DateTime.Now
            };

            Application.Current.Dispatcher.Invoke(() =>
            {
                Messages.Add(messageItem);
                OnPropertyChanged(nameof(MessageCount));
            });
        }

        public void UpdateStatus(string newStatus)
        {
            Status = newStatus;
        }
        #endregion

        #region Private Methods
        private void ClearLog()
        {
            Messages.Clear();
            OnPropertyChanged(nameof(MessageCount));
        }
        #endregion

        #region INotifyPropertyChanged Implementation
        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        #endregion
    }
}