using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace XenoUI
{
    /// <summary>
    /// UI-only diagnostics. These logs cover WPF startup, WebView2, and UI file operations.
    /// They intentionally do not inspect or report native backend activity.
    /// </summary>
    public static class UiDiagnostics
    {
        private static readonly object Sync = new();
        private static readonly List<string> Entries = new();
        private const int MaxEntries = 2000;

        private static readonly string LogDirectory = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "XenoUI",
            "Logs");

        public static string LogFilePath { get; } = Path.Combine(LogDirectory, "ui.log");

        public static event Action<string>? EntryAdded;

        public static void Info(string message) => Write("INFO", message, null);

        public static void Warning(string message) => Write("WARN", message, null);

        public static void Error(string message, Exception? exception = null) =>
            Write("ERROR", message, exception);

        public static IReadOnlyList<string> GetEntries()
        {
            lock (Sync)
            {
                return Entries.ToArray();
            }
        }

        public static void Clear()
        {
            lock (Sync)
            {
                Entries.Clear();

                try
                {
                    Directory.CreateDirectory(LogDirectory);
                    File.WriteAllText(LogFilePath, string.Empty);
                }
                catch
                {
                    // Keep the in-app console usable even if disk logging is unavailable.
                }
            }
        }

        private static void Write(string level, string message, Exception? exception)
        {
            string entry = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}] [{level}] {message}";

            if (exception != null)
            {
                entry += Environment.NewLine + exception;
            }

            lock (Sync)
            {
                Entries.Add(entry);

                if (Entries.Count > MaxEntries)
                {
                    Entries.RemoveRange(0, Entries.Count - MaxEntries);
                }

                try
                {
                    Directory.CreateDirectory(LogDirectory);
                    File.AppendAllText(LogFilePath, entry + Environment.NewLine);
                }
                catch
                {
                    // Logging must never crash the UI.
                }
            }

            try
            {
                EntryAdded?.Invoke(entry);
            }
            catch
            {
                // A diagnostics window listener must never interrupt the application.
            }
        }
    }
}
