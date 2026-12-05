using System;
using System.Threading.Tasks;
using System.Windows;

namespace XenoUI
{
    /// <summary>
    /// Application-level exception logging for the WPF UI.
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            DispatcherUnhandledException += (_, args) =>
            {
                UiDiagnostics.Error("Unhandled WPF dispatcher exception.", args.Exception);
            };

            AppDomain.CurrentDomain.UnhandledException += (_, args) =>
            {
                if (args.ExceptionObject is Exception exception)
                {
                    UiDiagnostics.Error("Unhandled application-domain exception.", exception);
                }
                else
                {
                    UiDiagnostics.Error($"Unhandled application-domain exception: {args.ExceptionObject}");
                }
            };

            TaskScheduler.UnobservedTaskException += (_, args) =>
            {
                UiDiagnostics.Error("Unobserved task exception.", args.Exception);
            };

            UiDiagnostics.Info($"XenoUI starting. Runtime: {Environment.Version}; OS: {Environment.OSVersion}.");
            base.OnStartup(e);
        }
    }
}
