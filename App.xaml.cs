using System;
using System.Diagnostics;
using System.IO;
using System.Windows;

namespace SMBS
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        private static readonly string LogFile = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "SMBS", "app.log");

        protected override void OnStartup(StartupEventArgs e)
        {
            try
            {
                Log("DEBUG: Application startup initiated");

                // Ensure log directory exists
                string logDir = Path.GetDirectoryName(LogFile);
                Log($"DEBUG: Ensuring log directory exists: {logDir}");
                Directory.CreateDirectory(logDir);

                // Log application startup
                Log("DEBUG: Application starting up...");
                Log($"DEBUG: .NET Version: {Environment.Version}");
                Log($"DEBUG: OS Version: {Environment.OSVersion}");
                Log($"DEBUG: Working Directory: {Environment.CurrentDirectory}");

                // Set up global exception handling
                Log("DEBUG: Registering global exception handlers");
                this.DispatcherUnhandledException += App_DispatcherUnhandledException;
                AppDomain.CurrentDomain.UnhandledException += AppDomain_UnhandledException;

                Log("DEBUG: Global exception handlers registered successfully");

                base.OnStartup(e);

                Log("DEBUG: Application startup completed successfully");
            }
            catch (Exception ex)
            {
                Log($"ERROR: Exception during application startup: {ex.Message}");
                Log($"ERROR: Stack trace: {ex.StackTrace}");
                throw;
            }
        }

        private void App_DispatcherUnhandledException(object sender, System.Windows.Threading.DispatcherUnhandledExceptionEventArgs e)
        {
            Log($"Unhandled dispatcher exception: {e.Exception.Message}\nStack Trace: {e.Exception.StackTrace}");

            MessageBox.Show($"An unexpected error occurred: {e.Exception.Message}\n\nStack Trace:\n{e.Exception.StackTrace}",
                            "Error",
                            MessageBoxButton.OK,
                            MessageBoxImage.Error);

            e.Handled = true;
        }

        private void AppDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            var exception = e.ExceptionObject as Exception;
            Log($"Unhandled AppDomain exception: {exception?.Message}\nStack Trace: {exception?.StackTrace}");
        }

        protected override void OnExit(ExitEventArgs e)
        {
            Log("Application shutting down...");
            base.OnExit(e);
        }

        public static void Log(string message)
        {
            try
            {
                string logEntry = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} - {message}";
                File.AppendAllText(LogFile, logEntry + Environment.NewLine);
                Debug.WriteLine(logEntry);
            }
            catch
            {
                // Ignore logging errors to prevent recursive exceptions
            }
        }
    }
}

