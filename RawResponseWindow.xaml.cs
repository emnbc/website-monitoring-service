using System;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows;

namespace SiteMonitorApp
{
    public partial class RawResponseWindow : Window
    {
        private readonly string _url;

        public RawResponseWindow(string url)
        {
            InitializeComponent();
            _url = url;
            Title = $"Raw Response - {_url}";
            Loaded += RawResponseWindow_Loaded;
        }

        private async void RawResponseWindow_Loaded(object sender, RoutedEventArgs e)
        {
            StatusTextBlock.Text = "Fetching response...";
            
            try
            {
                using var client = new HttpClient();
                client.Timeout = TimeSpan.FromSeconds(15);
                var response = await client.GetAsync(_url);
                string content = await response.Content.ReadAsStringAsync();
                
                StatusTextBlock.Text = $"Status: {response.StatusCode} ({(int)response.StatusCode})";
                RawContentTextBox.Text = content;
            }
            catch (Exception ex)
            {
                StatusTextBlock.Text = "Error fetching response";
                RawContentTextBox.Text = ex.Message;
            }
        }
    }
}
