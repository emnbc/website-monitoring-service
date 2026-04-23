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

            AutostartCheckBox.IsChecked = AutostartService.IsAutostartEnabled();
            
            // Sync collection changes back to monitoring service (simple approach)
            Sites.CollectionChanged += (s, e) => {
                StorageService.SaveSites(new System.Collections.Generic.List<MonitoredSite>(Sites));
                // Re-syncing the monitoring service is more complex in a real app, 
                // but for this example, we'll keep it simple.
            };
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
                var rawWindow = new RawResponseWindow(selectedSite.Url)
                {
                    Owner = this
                };
                rawWindow.Show();
            }
        }

        private void ViewRaw_Click(object sender, RoutedEventArgs e)
        {
            if (SitesListView.SelectedItem is MonitoredSite selectedSite)
            {
                var rawWindow = new RawResponseWindow(selectedSite.Url)
                {
                    Owner = this
                };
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
    }
}
