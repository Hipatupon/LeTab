using System;
using System.IO;
using System.Windows;
using System.Windows.Threading;
using LeTab.UI;

namespace LeTab
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            this.DispatcherUnhandledException += OnDispatcherUnhandledException;
            AppDomain.CurrentDomain.UnhandledException += OnDomainUnhandledException;

            string initialProjectPath = null;
            if (e.Args != null && e.Args.Length > 0)
            {
                string candidate = e.Args[0];
                if (!string.IsNullOrWhiteSpace(candidate) && File.Exists(candidate))
                {
                    initialProjectPath = candidate;
                }
            }

            MainWindow window = new MainWindow(initialProjectPath);
            this.MainWindow = window;
            window.Show();
        }

        private void OnDispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
        {
            MessageBox.Show(
                "Beklenmeyen bir hata oluştu:\n" + e.Exception.Message,
                "LeTab — Hata",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
            e.Handled = true;
        }

        private void OnDomainUnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            Exception ex = e.ExceptionObject as Exception;
            string msg = ex != null ? ex.Message : "Bilinmeyen sistem hatası.";
            try
            {
                MessageBox.Show(
                    "Kritik bir hata oluştu:\n" + msg,
                    "LeTab — Hata",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
            catch
            {
            }
        }
    }
}
