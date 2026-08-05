using System.Text;

namespace StoreProERP.Infrastructure.Logging;

public static class FileLogger
{
    private static readonly object _lock = new();

    public static void Log(Exception exception)
    {
        try
        {
            string logFolder = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "Logs");

            if (!Directory.Exists(logFolder))
                Directory.CreateDirectory(logFolder);

            string fileName =
                $"{DateTime.Today:yyyy-MM-dd}.log";

            string filePath =
                Path.Combine(logFolder, fileName);

            StringBuilder sb = new();

            sb.AppendLine(
                "====================================================");

            sb.AppendLine(
                $"Date : {DateTime.Now:yyyy-MM-dd HH:mm:ss}");

            sb.AppendLine(
                $"Machine : {Environment.MachineName}");

            sb.AppendLine(
                $"User : {Environment.UserName}");

            sb.AppendLine();

            sb.AppendLine("Message:");

            sb.AppendLine(exception.Message);

            sb.AppendLine();

            sb.AppendLine("Stack Trace:");

            sb.AppendLine(exception.StackTrace);

            if (exception.InnerException != null)
            {
                sb.AppendLine();

                sb.AppendLine("Inner Exception:");

                sb.AppendLine(
                    exception.InnerException.ToString());
            }

            sb.AppendLine();

            lock (_lock)
            {
                File.AppendAllText(
                    filePath,
                    sb.ToString());
            }
        }
        catch
        {
            // Never throw from logger
        }
    }
}