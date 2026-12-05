using System;
using System.Diagnostics;
using System.IO;
using System.Windows;

namespace XenoUI
{
    public partial class DiagnosticsWindow : Window
    {
        public DiagnosticsWindow()
        {
            InitializeComponent();

            LogOutput.Text = string.Join(Environment.NewLine, UiDiagnostics.GetEntries());
            UiDiagnostics.EntryAdded += OnEntryAdded;
            Closed += (_, _) => UiDiagnostics.EntryAdded -= OnEntryAdded;

            if (!string.IsNullOrEmpty(LogOutput.Text))
            {
                LogOutput.ScrollToEnd();
            }
        }

        private void OnEntryAdded(string entry)
        {
            if (!Dispatcher.CheckAccess())
            {
                Dispatcher.BeginInvoke(new Action(() => AppendEntry(entry)));
                return;
            }

            AppendEntry(entry);
        }

        private void AppendEntry(string entry)
        {
            LogOutput.AppendText(entry + Environment.NewLine);
            LogOutput.ScrollToEnd();
        }

        private void OpenLogButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(UiDiagnostics.LogFilePath)!);

                if (!File.Exists(UiDiagnostics.LogFilePath))
                {
                    File.WriteAllText(UiDiagnostics.LogFilePath, string.Empty);
                }

                Process.Start(new ProcessStartInfo
                {
                    FileName = UiDiagnostics.LogFilePath,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                UiDiagnostics.Error("Could not open the UI log file.", ex);
                MessageBox.Show(
                    $"Could not open the log file: {ex.Message}",
                    "Diagnostics",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void ClearLogButton_Click(object sender, RoutedEventArgs e)
        {
            UiDiagnostics.Clear();
            LogOutput.Clear();
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e) => Hide();
    }
}
