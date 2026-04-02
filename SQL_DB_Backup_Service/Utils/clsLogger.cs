using System;
using System.IO;
using System.Configuration;

namespace SQL_DB_Backup_Service
{
    public class clsLogger
    {
        static readonly string logDirectory = ConfigurationManager.AppSettings["LogsDir"];
        static readonly string logFilePath = Path.Combine(logDirectory, "DbBackupLogs.txt");
        public static void Log(string Message)
        {
            string CompleteMessage = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] " + Message + "\n";

            // console log
            if (Environment.UserInteractive) Console.WriteLine(CompleteMessage);

            // file log
            if (!Directory.Exists(logDirectory))
            {
                Directory.CreateDirectory(logDirectory);
            }
            File.AppendAllText(logFilePath, CompleteMessage);
        }
    }
}