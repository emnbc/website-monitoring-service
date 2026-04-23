using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace SiteMonitorApp.Models
{
    public class MonitoredSite : INotifyPropertyChanged
    {
        private string _url = string.Empty;
        private string _status = "Unknown";
        private long _responseTime;
        private DateTime? _lastCheck;
        private bool _isUp;
        private bool _isAutoRefreshEnabled = true;

        public string Url
        {
            get => _url;
            set { _url = value; OnPropertyChanged(); }
        }

        public string Status
        {
            get => _status;
            set { _status = value; OnPropertyChanged(); }
        }

        public long ResponseTime
        {
            get => _responseTime;
            set { _responseTime = value; OnPropertyChanged(); }
        }

        public DateTime? LastCheck
        {
            get => _lastCheck;
            set { _lastCheck = value; OnPropertyChanged(); }
        }

        public bool IsUp
        {
            get => _isUp;
            set { _isUp = value; OnPropertyChanged(); }
        }

        public bool IsAutoRefreshEnabled
        {
            get => _isAutoRefreshEnabled;
            set { _isAutoRefreshEnabled = value; OnPropertyChanged(); }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
