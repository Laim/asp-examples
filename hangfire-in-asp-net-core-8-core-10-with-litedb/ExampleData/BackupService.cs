namespace HangfireExample.ExampleData
{
    public class BackupService : IBackupService
    {
        public async Task CreateBackup()
        {
            Console.WriteLine("Create Backup Called");
        }
    }
}