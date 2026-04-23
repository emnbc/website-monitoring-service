using System.Windows;
using Hardcodet.Wpf.TaskbarNotification;
using System;
using System.Drawing;

namespace SiteMonitorApp
{
    public partial class App : Application
    {
        private TaskbarIcon? _notifyIcon;

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            
            _notifyIcon = new TaskbarIcon();
            // Use a standard system icon if no custom icon is available
            _notifyIcon.Icon = SystemIcons.Application;
            _notifyIcon.ToolTipText = "Site Monitor is running";
            _notifyIcon.DoubleClickCommand = new RelayCommand(_ => ShowMainWindow());
            
            // Add a simple context menu
            var contextMenu = new System.Windows.Controls.ContextMenu();
            var showItem = new System.Windows.Controls.MenuItem { Header = "Show Window" };
            showItem.Click += (s, ev) => ShowMainWindow();
            var exitItem = new System.Windows.Controls.MenuItem { Header = "Exit" };
            exitItem.Click += (s, ev) => Shutdown();
            
            contextMenu.Items.Add(showItem);
            contextMenu.Items.Add(exitItem);
            _notifyIcon.ContextMenu = contextMenu;
        }

        private void ShowMainWindow()
        {
            if (MainWindow == null || !MainWindow.IsLoaded)
            {
                MainWindow = new MainWindow();
            }
            MainWindow.Show();
            MainWindow.WindowState = WindowState.Normal;
            MainWindow.Activate();
        }

        protected override void OnExit(ExitEventArgs e)
        {
            _notifyIcon?.Dispose();
            base.OnExit(e);
        }
    }

    public class RelayCommand : System.Windows.Input.ICommand
    {
        private readonly Action<object?> _execute;
        public RelayCommand(Action<object?> execute) => _execute = execute;
        public bool CanExecute(object? parameter) => true;
        public void Execute(object? parameter) => _execute(parameter);
        public event EventHandler? CanExecuteChanged;
    }
}
