using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SiteMonitorApp.Models;

namespace SiteMonitorApp.Services
{
    public class MonitoringService
    {
        private readonly HttpClient _httpClient;
        private CancellationTokenSource? _cts;
        private readonly ObservableCollection<MonitoredSite> _sites;
        
        public int GlobalUpdateIntervalMinutes { get; set; } = 1;

        public MonitoringService(ObservableCollection<MonitoredSite> sites)
        {
            _sites = sites;
            _httpClient = new HttpClient();
            _httpClient.Timeout = TimeSpan.FromSeconds(10);
        }

        public void Start()
        {
            _cts = new CancellationTokenSource();
            Task.Run(() => MonitorLoop(_cts.Token));
        }

        public void Stop()
        {
            _cts?.Cancel();
        }

        private async Task MonitorLoop(CancellationToken token)
        {
            while (!token.IsCancellationRequested)
            {
                // To avoid "Collection was modified" we take a snapshot
                var sitesToCheck = _sites.ToList();
                
                foreach (var site in sitesToCheck)
                {
                    if (token.IsCancellationRequested) break;
                    
                    if (!site.IsAutoRefreshEnabled) continue;

                    if (site.LastCheck.HasValue)
                    {
                        var timeSinceLastCheck = DateTime.Now - site.LastCheck.Value;
                        if (timeSinceLastCheck.TotalMinutes < GlobalUpdateIntervalMinutes)
                        {
                            continue; // Skip, interval hasn't passed
                        }
                    }

                    await CheckSite(site);
                }
                
                try 
                {
                    // Проверяем каждые 15 секунд, чтобы точно реагировать на разные интервалы
                    await Task.Delay(TimeSpan.FromSeconds(15), token); 
                }
                catch (TaskCanceledException) 
                {
                    break;
                }
            }
        }

        public async Task CheckSite(MonitoredSite site)
        {
            var stopwatch = Stopwatch.StartNew();
            try
            {
                var response = await _httpClient.GetAsync(site.Url);
                stopwatch.Stop();
                
                site.ResponseTime = stopwatch.ElapsedMilliseconds;
                site.Status = response.IsSuccessStatusCode ? "OK" : $"Error: {response.StatusCode}";
                site.IsUp = response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                stopwatch.Stop();
                site.ResponseTime = stopwatch.ElapsedMilliseconds;
                site.Status = $"Error: {ex.Message}";
                site.IsUp = false;
            }
            finally
            {
                site.LastCheck = DateTime.Now;
            }
        }
    }
}
