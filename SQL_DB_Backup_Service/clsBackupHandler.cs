using System;
using System.Configuration;
using System.Data.SqlClient;
using System.IO;
using System.Linq;

namespace SQL_DB_Backup_Service
{
    public class clsBackupHandler
    {
        public static void CleanupBackups()
        {
            if (!int.TryParse(ConfigurationManager.AppSettings["MaxBackupFilesCount"], out int maxFiles))
                maxFiles = 5;
            try
            {
                var directory = new DirectoryInfo(ConfigurationManager.AppSettings["BackupFolder"]);

                if (!directory.Exists)
                    return;

                var files = directory.GetFiles("*.bak")
                                     .OrderByDescending(f => f.CreationTime)
                                     .ToList();

                if (files.Count <= maxFiles)
                    return;

                
                var filesToDelete = files.Skip(maxFiles);

                foreach (var file in filesToDelete)
                {
                    try
                    {
                        file.Delete();
                        clsLogger.Log($"Old backup removed: [{file.FullName}]");
                    }
                    catch (Exception ex)
                    {
                        clsLogger.Log($"Failed to delete old backup: [{file.FullName}]");
                    }
                }
            }
            catch (Exception ex)
            {
                clsLogger.Log($"Failed to clean old backups: {ex.Message}");
            }
        }
        public static void MakeBackup()
        {
            if (!Directory.Exists(ConfigurationManager.AppSettings["BackupFolder"]))
            {
                Directory.CreateDirectory(ConfigurationManager.AppSettings["BackupFolder"]);
            }

            try
            {
                SqlConnectionStringBuilder builder = new SqlConnectionStringBuilder(ConfigurationManager.AppSettings["ConnectionString"]);
                string databaseName = builder.InitialCatalog;
                string fileName = $"{databaseName}_{DateTime.Now:yyyyMMdd_HHmmss}.bak";
                string folder = ConfigurationManager.AppSettings["BackupFolder"];
                string fullPath = Path.Combine(folder, fileName);

                string backupQuery = $@"BACKUP DATABASE [{databaseName}]
                    TO DISK = '{fullPath}'
                    WITH NAME = 'Full Backup of {databaseName}'";

                using (SqlConnection conn = new SqlConnection(ConfigurationManager.AppSettings["ConnectionString"]))
                {
                    using (SqlCommand cmd = new SqlCommand(backupQuery, conn))
                    {
                        conn.Open();
                        cmd.ExecuteNonQuery();
                        conn.Close();
                        clsLogger.Log($"Backup done successfully! => [{fullPath}]");
                    }
                }
            }
            catch (Exception ex)
            {
                clsLogger.Log("Backup Failed: " + ex.Message);
            }
            finally
            {
                CleanupBackups();
            }
        }
    }
}