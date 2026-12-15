using Laim.Backup.ProtonDrive.Abstractions;
using Laim.Backup.ProtonDrive.Results;

namespace ProtonDriveCliExample.ExampleData
{
    public class BackupService : IBackupService
    {
        private readonly IProtonDriveBackupService _protonDriveBackupService;

        public BackupService(IProtonDriveBackupService protonDriveBackupService)
        {
            _protonDriveBackupService = protonDriveBackupService;
        }

        public async Task CreateBackup()
        {
            Console.WriteLine("Create Backup Called");

            string filePath = Path.Combine(Path.GetTempPath(), $"backup-{DateTime.UtcNow:yyyyMMdd-HHmmss}.txt");

            try
            {
                // Create temporary file
                await File.WriteAllTextAsync(filePath, "Example Proton Drive backup file.");

                Console.WriteLine($"Created temporary file: {filePath}");

                // Upload the file with Proton Drive CLI
                BackupUploadResult uploadResult = await _protonDriveBackupService.UploadAsync(filePath);

                Console.WriteLine($"Remote Path: {uploadResult.RemoteFilePath}");
                Console.WriteLine($"File Size: {uploadResult.LocalFileSize} bytes");
                Console.WriteLine($"Verified: {uploadResult.Verified}");
                Console.WriteLine($"Uploaded At: {uploadResult.UploadedAtUtc}");
            }
            finally
            {
                // Remove temporary file
                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                }
            }
        }
    }
}