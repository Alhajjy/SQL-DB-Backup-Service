using System.ComponentModel;
using System.Diagnostics;
using System.ServiceProcess;

namespace SQL_DB_Backup_Service
{
    [RunInstaller(true)]
    public partial class ProjectInstaller : System.Configuration.Install.Installer
    {
        private ServiceProcessInstaller serviceProcessInstaller;
        private ServiceInstaller serviceInstaller;

        public ProjectInstaller()
        {
            InitializeComponent();
            // configure service process installer
            serviceProcessInstaller = new ServiceProcessInstaller
            {
                Account = ServiceAccount.LocalSystem
            };
            // configure service installer
            serviceInstaller = new ServiceInstaller
            {
                ServiceName = "DbBackupService",
                DisplayName = "SQL DB Backup Service",
                Description = "This service runs intervally, it takes a backup of a specific SQL DB",
                StartType = ServiceStartMode.Automatic,
                ServicesDependedOn = new string[] { "MSSQLSERVER", "RpcSs", "EventLog" }
            };

            // add installers to the installer collection
            Installers.Add(serviceProcessInstaller);
            Installers.Add(serviceInstaller);

        }
    }
}
