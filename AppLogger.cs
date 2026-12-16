
using System;
using System.IO;

namespace Week3_Prototype
{
    public static class AppLogger
    {
        private static readonly string LogFolder =
            Path.Combine(
                Environment.GetFolderPath(
                    Environment.SpecialFolder.ApplicationData
                ),
                "StudentQueueManager"
            );

        private static readonly string LogFile =
            Path.Combine(LogFolder, "app.log");

        public static void Log(string level, string message)
        {
            try
            {
                Directory.CreateDirectory(LogFolder);

                string version =
                    System.Windows.Forms.Application.ProductVersion;

                string entry =
                    $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} | " +
                    $"{level} | Version: {version} | {message}";

                File.AppendAllText(
                    LogFile,
                    entry + Environment.NewLine
                );
            }
            catch (UnauthorizedAccessException)
            {
                // Logging must not crash the application.
            }
            catch (IOException)
            {
                // Logging must not crash the application.
            }
        }
    }
}
