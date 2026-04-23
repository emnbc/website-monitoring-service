using System;
using System.Windows;
using System.Net.Http;

namespace SiteMonitorApp
{
    public partial class RawResponseWindow : Window
    {
        private string _url;
        private int _lastSearchIndex = -1;

        public RawResponseWindow(string url)
        {
            InitializeComponent();
            _url = url;
            LoadRawResponse();
        }

        private async void LoadRawResponse()
        {
            StatusTextBlock.Text = $"Loading raw response from {_url}...";
            try
            {
                using var client = new HttpClient();
                var response = await client.GetAsync(_url);
                var content = await response.Content.ReadAsStringAsync();
                
                StatusTextBlock.Text = $"Response: {(int)response.StatusCode} {response.ReasonPhrase}";
                RawContentTextBox.Text = content;
            }
            catch (Exception ex)
            {
                StatusTextBlock.Text = "Error loading response.";
                RawContentTextBox.Text = ex.Message;
            }
        }

        private void FindNext_Click(object sender, RoutedEventArgs e)
        {
            string searchText = SearchTextBox.Text;
            if (string.IsNullOrEmpty(searchText)) return;

            string content = RawContentTextBox.Text;
            int startIndex = _lastSearchIndex + 1;

            if (startIndex >= content.Length)
                startIndex = 0;

            int index = content.IndexOf(searchText, startIndex, StringComparison.OrdinalIgnoreCase);

            if (index == -1 && startIndex > 0)
            {
                // Попробуем поискать с начала, если не нашли от текущей позиции
                index = content.IndexOf(searchText, 0, StringComparison.OrdinalIgnoreCase);
            }

            if (index != -1)
            {
                RawContentTextBox.Focus();
                RawContentTextBox.Select(index, searchText.Length);
                
                // Прокрутка к выделенному тексту (определяем номер строки)
                int lineIndex = RawContentTextBox.GetLineIndexFromCharacterIndex(index);
                if (lineIndex >= 0)
                {
                    RawContentTextBox.ScrollToLine(lineIndex);
                }
                
                _lastSearchIndex = index;
            }
            else
            {
                MessageBox.Show(this, "Text not found.", "Search", MessageBoxButton.OK, MessageBoxImage.Information);
                _lastSearchIndex = -1;
            }
        }
    }
}
