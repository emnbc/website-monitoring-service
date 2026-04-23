using System;
using System.Collections.ObjectModel;
using System.Windows;
using SiteMonitorApp.Models;
using SiteMonitorApp.Services;

namespace SiteMonitorApp
{
    public partial class MainWindow : Window
    {
        public ObservableCollection<MonitoredSite> Sites { get; set; }
        private readonly MonitoringService _monitoringService;

        public MainWindow()
        {
            InitializeComponent();
            Sites = new ObservableCollection<MonitoredSite>(StorageService.LoadSites());
            DataContext = this;

            _monitoringService = new MonitoringService(Sites);
            _monitoringService.Start();

            int globalInterval = StorageService.LoadGlobalInterval();
            _monitoringService.GlobalUpdateIntervalMinutes = globalInterval;
            
            bool intervalFound = false;
            foreach (System.Windows.Controls.ComboBoxItem item in GlobalIntervalComboBox.Items)
            {
                if (item.Content.ToString() == globalInterval.ToString())
                {
                    GlobalIntervalComboBox.SelectedItem = item;
                    intervalFound = true;
                    break;
                }
            }
            if (!intervalFound && GlobalIntervalComboBox.Items.Count > 1)
            {
                GlobalIntervalComboBox.SelectedIndex = 1; // Default to "5"
            }

            AutostartCheckBox.IsChecked = AutostartService.IsAutostartEnabled();
            
            foreach (var site in Sites)
            {
                site.PropertyChanged += Site_PropertyChanged;
            }

            Sites.CollectionChanged += (s, e) => {
                if (e.OldItems != null)
                {
                    foreach (MonitoredSite item in e.OldItems)
                        item.PropertyChanged -= Site_PropertyChanged;
                }
                if (e.NewItems != null)
                {
                    foreach (MonitoredSite item in e.NewItems)
                        item.PropertyChanged += Site_PropertyChanged;
                }
                StorageService.SaveSites(new System.Collections.Generic.List<MonitoredSite>(Sites));
            };
        }

        private void Site_PropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(MonitoredSite.IsAutoRefreshEnabled))
            {
                StorageService.SaveSites(new System.Collections.Generic.List<MonitoredSite>(Sites));
            }
        }

        private async void AddSite_Click(object sender, RoutedEventArgs e)
        {
            string url = UrlTextBox.Text.Trim();
            if (!string.IsNullOrEmpty(url))
            {
                if (!url.StartsWith("http")) url = "http://" + url;
                var newSite = new MonitoredSite { Url = url };
                Sites.Add(newSite);
                UrlTextBox.Clear();
                await _monitoringService.CheckSite(newSite);
                StorageService.SaveSites(new System.Collections.Generic.List<MonitoredSite>(Sites));
            }
        }

        private void RemoveSite_Click(object sender, RoutedEventArgs e)
        {
            if (SitesListView.SelectedItem is MonitoredSite selectedSite)
            {
                Sites.Remove(selectedSite);
                StorageService.SaveSites(new System.Collections.Generic.List<MonitoredSite>(Sites));
            }
        }

        private async void RefreshSite_Click(object sender, RoutedEventArgs e)
        {
            if (SitesListView.SelectedItem is MonitoredSite selectedSite)
            {
                await _monitoringService.CheckSite(selectedSite);
            }
            else
            {
                // Refresh all if nothing is selected
                foreach (var site in Sites)
                {
                    await _monitoringService.CheckSite(site);
                }
            }
        }

        private async void RefreshAll_Click(object sender, RoutedEventArgs e)
        {
            foreach (var site in Sites)
            {
                await _monitoringService.CheckSite(site);
            }
        }

        private void SitesListView_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (SitesListView.SelectedItem is MonitoredSite selectedSite)
            {
                var rawWindow = new RawResponseWindow(selectedSite.Url);
                rawWindow.Show();
            }
        }

        private void ViewRaw_Click(object sender, RoutedEventArgs e)
        {
            if (SitesListView.SelectedItem is MonitoredSite selectedSite)
            {
                var rawWindow = new RawResponseWindow(selectedSite.Url);
                rawWindow.Show();
            }
            else
            {
                MessageBox.Show("Please select a site from the list first.", "No Site Selected", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            e.Cancel = true;
            this.Hide();
        }

        private void Autostart_Changed(object sender, RoutedEventArgs e)
        {
            if (AutostartCheckBox.IsChecked.HasValue)
            {
                AutostartService.SetAutostart(AutostartCheckBox.IsChecked.Value);
            }
        }

        private void GlobalIntervalComboBox_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (GlobalIntervalComboBox.SelectedItem is System.Windows.Controls.ComboBoxItem selectedItem && _monitoringService != null)
            {
                if (int.TryParse(selectedItem.Content.ToString(), out int newInterval))
                {
                    _monitoringService.GlobalUpdateIntervalMinutes = newInterval;
                    StorageService.SaveGlobalInterval(newInterval);
                }
            }
        }
    }
}
