using System;
using System.Configuration;
using System.ServiceProcess;
using System.Timers;

namespace SQL_DB_Backup_Service
{
    partial class DbBackupService : ServiceBase
    {
        private Timer _timer;
        public DbBackupService()
        {
            InitializeComponent();
        }

        protected override void OnStart(string[] args)
        {
            clsLogger.Log("Service Started..");
            ScheduleService();
        }
        private void ScheduleService()
        {
            DateTime now = DateTime.Now;

            string timeString = ConfigurationManager.AppSettings["BackupTime"];
            TimeSpan scheduledTimeSpan = TimeSpan.Parse(timeString);

            DateTime scheduledTime = DateTime.Today.Add(scheduledTimeSpan);

            if (now > scheduledTime)
            {
                scheduledTime = scheduledTime.AddDays(1);
            }

            double firstInterval = (scheduledTime - now).TotalMilliseconds;

            _timer = new Timer(firstInterval);
            _timer.Elapsed += FirstRun;
            _timer.AutoReset = false;
            _timer.Start();
        }
        private void FirstRun(object sender, ElapsedEventArgs e)
        {
            clsBackupHandler.MakeBackup();

            _timer.Interval = TimeSpan.FromDays(1).TotalMilliseconds;
            _timer.Elapsed -= FirstRun;
            _timer.Elapsed += DailyRun;
            _timer.AutoReset = true;
        }
        private void DailyRun(object sender, ElapsedEventArgs e)
        {
            clsBackupHandler.MakeBackup();
        }
        protected override void OnStop()
        {
            _timer?.Stop();
            _timer?.Dispose();
            clsLogger.Log("Service Stopped..");
        }
        public void StartInConsole()
        {
            OnStart(null);
            Console.WriteLine("Press Enter to stop the service...");
            Console.ReadLine();
            OnStop();
            Console.ReadKey();
        }
    }
}