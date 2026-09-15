using System.Text;

namespace StoreProERP.Infrastructure.Logging;

public static class FileLogger
{
    private static readonly object _lock = new();

    public static string LogFolder
    {
        get
        {
            return Path.Combine(
                Environment.GetFolderPath(
                    Environment.SpecialFolder.LocalApplicationData),
                "StoreProERP",
                "Logs");
        }
    }

    public static string CurrentLogFile
    {
        get
        {
            return Path.Combine(
                LogFolder,
                $"{DateTime.Today:yyyy-MM-dd}.log");
        }
    }

    public static void Log(Exception exception)
    {
        try
        {
            Directory.CreateDirectory(
                LogFolder);

            StringBuilder sb = new();

            sb.AppendLine(
                "====================================================");

            sb.AppendLine(
                $"Date : {DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}");

            sb.AppendLine(
                $"Machine : {Environment.MachineName}");

            sb.AppendLine(
                $"User : {Environment.UserName}");

            sb.AppendLine(
                $"Process : {Environment.ProcessId}");

            sb.AppendLine();

            sb.AppendLine("Message:");

            sb.AppendLine(
                exception.Message);

            sb.AppendLine();

            sb.AppendLine("Exception:");

            sb.AppendLine(
                exception.ToString());

            if (exception.InnerException != null)
            {
                sb.AppendLine();

                sb.AppendLine(
                    "Inner Exception:");

                sb.AppendLine(
                    exception.InnerException.ToString());
            }

            sb.AppendLine();

            lock (_lock)
            {
                File.AppendAllText(
                    CurrentLogFile,
                    sb.ToString());
            }
        }
        catch
        {
            // Logging must never crash StorePro ERP.
        }
    }

    public static void LogMessage(
        string message)
    {
        try
        {
            Directory.CreateDirectory(
                LogFolder);

            string text =
                "===================================================="
                + Environment.NewLine
                + $"Date : {DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}"
                + Environment.NewLine
                + message
                + Environment.NewLine
                + Environment.NewLine;

            lock (_lock)
            {
                File.AppendAllText(
                    CurrentLogFile,
                    text);
            }
        }
        catch
        {
            // Logging must never crash StorePro ERP.
        }
    }
}