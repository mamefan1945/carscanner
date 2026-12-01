namespace CarScannerMaui.Backup;

internal sealed record BackupRestoreResult(bool Success, string CarName, string? ErrorMessage);
