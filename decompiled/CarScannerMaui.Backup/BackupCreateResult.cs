using System.Collections.Generic;

namespace CarScannerMaui.Backup;

internal sealed record BackupCreateResult(bool Success, string Path, IReadOnlyList<string> SkippedFiles, string? ErrorMessage);
