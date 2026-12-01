using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using CarScannerMaui.Common;
using CarScannerMaui.DriveCyclesV2;
using CarScannerMaui.DriveCyclesV2.DB;
using CarScannerMaui.Garage;
using CarScannerMaui.OBD2.PIDS;
using CarScannerMaui.PlatformAdapters;
using CarScannerMaui.Settings;

namespace CarScannerMaui.Backup;

internal static class BackupManager
{
	private sealed record BackupSource(string Path, string Name, bool Required);

	private sealed record StagedFile(string Name, string Path);

	private sealed class ByteProgress
	{
		private readonly Action<int> _report;

		private readonly double _total;

		private double _done;

		private int _last = -1;

		public int Percent => Math.Max(0, _last);

		public ByteProgress(Action<int> report, double total)
		{
			_report = report;
			_total = Math.Max(1.0, total);
			Emit(finished: false);
		}

		public void Advance(long count)
		{
			if (count > 0)
			{
				_done += count;
				Emit(finished: false);
			}
		}

		public void Complete()
		{
			Emit(finished: true);
		}

		private void Emit(bool finished)
		{
			int num = (finished ? 100 : ((int)Math.Clamp(Math.Floor(_done * 100.0 / _total), 0.0, 99.0)));
			if (num != _last)
			{
				_last = num;
				_report(num);
			}
		}
	}

	private sealed class ProgressSlice
	{
		private readonly ByteProgress _progress;

		private readonly long _budget;

		private long _credited;

		public ProgressSlice(ByteProgress progress, long budget)
		{
			_progress = progress;
			_budget = Math.Max(1L, budget);
		}

		public void Advance(long count)
		{
			if (count > 0 && _credited < _budget)
			{
				long num = Math.Min(count, _budget - _credited);
				_credited += num;
				_progress.Advance(num);
			}
		}

		public void Complete()
		{
			Advance(_budget - _credited);
		}
	}

	private sealed class ExtractedBackup
	{
		public Dictionary<string, byte[]> Settings { get; } = new Dictionary<string, byte[]>(StringComparer.Ordinal);

		public Dictionary<string, StagedFile> Files { get; } = new Dictionary<string, StagedFile>(StringComparer.OrdinalIgnoreCase);

		public bool HasMarker { get; set; }

		public bool HasLegacyGarage => Files.ContainsKey("garage.json");

		public bool HasLegacyTrips => Files.Keys.Any((string text) => text.EndsWith("drivecycles.bin", StringComparison.OrdinalIgnoreCase));

		public string? DatabaseBackupPath
		{
			get
			{
				if (!Files.TryGetValue("drivecyclesv2.db.bak", out StagedFile value))
				{
					return null;
				}
				return value.Path;
			}
		}
	}

	private const string DbBackupFileName = "drivecyclesv2.db.bak";

	private const int MaxEntries = 100000;

	private const long MaxEntrySize = 17179869184L;

	private const long MaxUncompressedSize = 68719476736L;

	private const long MaxSettingSize = 67108864L;

	private static readonly UTF8Encoding StrictUtf8 = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: true);

	private static readonly SemaphoreSlim OperationGate = new SemaphoreSlim(1, 1);

	private static readonly uint[] CrcTable = CreateCrcTable();

	private static readonly string[] PropertiesList = new string[52]
	{
		"CustomPidLastId", "SpeedTestDB", "AndroidStartBackgroundService", "OpenDashboardOnLaunch", "ConnectOnLaunch", "IOTimeout", "SendDelay", "WiFiServer", "WiFiPort", "ShowBadELMWarning",
		"FuelConsumptionUnit", "UseLitersForVolume", "FirstTimeLaunch", "FirstConnectionAttempted", "UseL100ForFuel", "UseHoursePower", "UseNmForTorque", "AccelerationUseG", "Use_km", "Pressure_use_kpa",
		"Flow_use_grams_sec", "Use_celcium", "UseUSGallon", "FuelPriceForLitre", "Currency", "AlwaysRecordFuelConsumption", "ShowAirFuelBasedOnStoichiometric", "ChartsView", "PIDSortingMode", "ShowPing",
		"RecordData", "LiveDataShowTime", "ChartShowAverageValue", "SetChartMinMaxOnlyVisibleArea", "ChartsVisible", "LiveDataPIDId0", "LiveDataPIDId1", "LiveDataPIDId2", "LiveDataPIDId3", "SelectedProfileV2Name",
		"SelectedBrand", "ProfileUpdateAlias", "DTCReadingModeV2", "DTCReadingSequence", "DTCClearingModeV2", "DTCClearingSequence", "ForceOnlyOneProtocol", "ShouldCheckProfilePIDs", "DaihatsuKLine", "Mode01Prefix",
		"ResponseMarkerLength", "PIDOverridesData"
	};

	private static readonly HashSet<string> SettingsNames = new HashSet<string>(PropertiesList, StringComparer.Ordinal);

	private static long ProgressFileLength(string path)
	{
		try
		{
			return Math.Max(1L, new FileInfo(path).Length);
		}
		catch (Exception ex) when ((ex is IOException || ex is UnauthorizedAccessException) ? true : false)
		{
			return 1L;
		}
	}

	public static async Task<(bool, string)> CreateBackup(bool includeRecords, IProgress<(int, string)>? progress)
	{
		BackupCreateResult backupCreateResult = await CreateBackupDetailed(includeRecords, progress);
		return (backupCreateResult.Success, backupCreateResult.Path);
	}

	public static async Task<BackupCreateResult> CreateBackupDetailed(bool includeRecords, IProgress<(int, string)>? progress)
	{
		await OperationGate.WaitAsync();
		string workDir = null;
		List<string> skipped = new List<string>();
		try
		{
			progress?.Report((0, "Preparing backup..."));
			await new GarageModel().Initialize();
			workDir = CreateWorkDirectory("backup-create");
			string dbPath = Path.Combine(workDir, "drivecyclesv2.db.bak");
			progress?.Report((0, "Creating database snapshot..."));
			await DriveCycleDatabase.Instance.CreateDBBackup(dbPath);
			if (!File.Exists(dbPath))
			{
				throw new IOException("SQLite backup file was not created.");
			}
			List<string> list = FindBackupSources(includeRecords);
			DateTime nowSafe = DateTimeNowHelper.NowSafe;
			string backupName = $"{nowSafe:yyyy-MM-dd HH-mm-ss}.cbz";
			string outputPath = FileSystemHelper.GetCacheFilePath(backupName);
			Directory.CreateDirectory(Path.GetDirectoryName(outputPath));
			HashSet<string> hashSet = new HashSet<string>(PropertiesList, StringComparer.OrdinalIgnoreCase) { "BACKUP", "drivecyclesv2.db.bak" };
			HashSet<string> hashSet2 = new HashSet<string>(StringComparer.Ordinal);
			List<BackupSource> pending = new List<BackupSource>
			{
				new BackupSource(dbPath, "drivecyclesv2.db.bak", Required: true)
			};
			foreach (string item2 in list)
			{
				if (!hashSet2.Add(item2))
				{
					continue;
				}
				string text = Path.GetFileName(item2);
				if (string.IsNullOrEmpty(text))
				{
					continue;
				}
				if (!hashSet.Add(text))
				{
					if (!text.EndsWith(".brc", StringComparison.OrdinalIgnoreCase))
					{
						skipped.Add(item2 + ": duplicate archive name");
						continue;
					}
					text = MakeUniqueRecordName(text, hashSet);
				}
				pending.Add(new BackupSource(item2, text, Required: false));
			}
			long[] sizes = pending.Select((BackupSource backupSource) => ProgressFileLength(backupSource.Path)).ToArray();
			double total = pending.Select((BackupSource backupSource, int num) => (backupSource.Required ? 1.0 : 2.0) * (double)sizes[num]).Sum();
			ByteProgress archiveProgress = new ByteProgress((int item2) =>
			{
				progress?.Report((item2, "Creating backup..."));
			}, total);
			string partialPath = outputPath + "." + Guid.NewGuid().ToString("N") + ".tmp";
			try
			{
				await using (FileStream output = new FileStream(partialPath, FileMode.CreateNew, FileAccess.Write, FileShare.None, 65536, useAsync: true))
				{
					using ZipArchive zip = new ZipArchive(output, ZipArchiveMode.Create, leaveOpen: true, Encoding.UTF8);
					WriteEntry(zip, "BACKUP", Encoding.UTF8.GetBytes(backupName));
					WriteSettingsEntries(zip);
					for (int i2 = 0; i2 < pending.Count; i2++)
					{
						BackupSource item = pending[i2];
						ProgressSlice writeSlice = new ProgressSlice(archiveProgress, sizes[i2]);
						if (item.Required)
						{
							await AddFileToArchiveAsync(zip, item.Path, item.Name, writeSlice.Advance);
							writeSlice.Complete();
							continue;
						}
						string snapshot = Path.Combine(workDir, "snapshot-" + Guid.NewGuid().ToString("N"));
						ProgressSlice snapshotSlice = new ProgressSlice(archiveProgress, sizes[i2]);
						try
						{
							bool snapshotReady = false;
							try
							{
								await CopyReadableSnapshotAsync(item.Path, snapshot, snapshotSlice.Advance);
								snapshotReady = true;
							}
							catch (Exception ex) when ((ex is IOException || ex is UnauthorizedAccessException) ? true : false)
							{
								skipped.Add(item.Path + ": " + ex.Message);
							}
							snapshotSlice.Complete();
							if (snapshotReady)
							{
								await AddFileToArchiveAsync(zip, snapshot, item.Name, writeSlice.Advance);
							}
							writeSlice.Complete();
						}
						finally
						{
							TryDelete(snapshot);
						}
					}
				}
				File.Move(partialPath, outputPath, overwrite: true);
				archiveProgress.Complete();
			}
			finally
			{
				TryDelete(partialPath);
			}
			progress?.Report((100, backupName));
			if (skipped.Count > 0)
			{
				Log("Backup created with skipped files: " + string.Join("; ", skipped));
			}
			return new BackupCreateResult(Success: true, outputPath, skipped, null);
		}
		catch (Exception ex2)
		{
			Log("CreateBackup failed: " + ex2);
			return new BackupCreateResult(Success: false, "", skipped, ex2.Message);
		}
		finally
		{
			if (workDir != null)
			{
				TryDeleteDirectory(workDir);
			}
			OperationGate.Release();
		}
	}

	private static List<string> FindBackupSources(bool includeRecords)
	{
		List<string> list = new List<string>();
		AddFilesIfExists(list, FileSystemHelper.LocalStoragePath);
		if (OperatingSystem.IsIOS())
		{
			AddFilesIfExists(list, FileSystemHelper.LocalPublicPath);
		}
		List<string> list2 = new List<string>();
		AddFirstMatch(list2, list, "garage.json");
		AddFirstMatch(list2, list, "coding.bak");
		list2.AddRange(list.Where((string text) => text.EndsWith(".v1bak", StringComparison.OrdinalIgnoreCase)));
		if (includeRecords)
		{
			list2.AddRange(list.Where((string text) => text.EndsWith(".brc", StringComparison.OrdinalIgnoreCase)));
			string externalStoragePath = FileSystemHelper.ExternalStoragePath;
			if (!string.IsNullOrEmpty(externalStoragePath))
			{
				AddFilesIfExists(list2, Path.Combine(externalStoragePath, "records"), ".brc");
			}
			if (!OperatingSystem.IsIOS() && !PathsEqual(FileSystemHelper.LocalPublicPath, FileSystemHelper.LocalStoragePath))
			{
				AddFilesIfExists(list2, FileSystemHelper.LocalPublicPath, ".brc");
			}
		}
		return list2;
	}

	private static void AddFilesIfExists(List<string> list, string? directory, string? extension = null)
	{
		if (string.IsNullOrWhiteSpace(directory) || !Directory.Exists(directory))
		{
			return;
		}
		try
		{
			string[] files = Directory.GetFiles(directory);
			IEnumerable<string> collection;
			if (extension != null)
			{
				collection = files.Where((string text) => text.EndsWith(extension, StringComparison.OrdinalIgnoreCase));
			}
			else
			{
				IEnumerable<string> enumerable = files;
				collection = enumerable;
			}
			list.AddRange(collection);
		}
		catch (Exception ex) when ((ex is IOException || ex is UnauthorizedAccessException) ? true : false)
		{
			Log($"Cannot enumerate {directory}: {ex}");
		}
	}

	private static void AddFirstMatch(List<string> selected, List<string> files, string name)
	{
		string text = files.FirstOrDefault((string path) => string.Equals(Path.GetFileName(path), name, StringComparison.OrdinalIgnoreCase));
		if (text != null)
		{
			selected.Add(text);
		}
	}

	private static string MakeUniqueRecordName(string original, HashSet<string> reserved)
	{
		string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(original);
		string extension = Path.GetExtension(original);
		int num = 1;
		string text;
		while (true)
		{
			text = $"{fileNameWithoutExtension} ({num}){extension}";
			if (reserved.Add(text))
			{
				break;
			}
			num++;
		}
		return text;
	}

	private static bool PathsEqual(string? a, string? b)
	{
		return string.Equals(a?.TrimEnd(new char[2] { '/', '\\' }), b?.TrimEnd(new char[2] { '/', '\\' }), StringComparison.Ordinal);
	}

	private static async Task CopyReadableSnapshotAsync(string source, string destination, Action<long>? onCopied = null)
	{
		await using FileStream input = new FileStream(source, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete, 65536, useAsync: true);
		await using FileStream output = new FileStream(destination, FileMode.CreateNew, FileAccess.Write, FileShare.None, 65536, useAsync: true);
		long size = input.Length;
		byte[] buffer = new byte[65536];
		while (size > 0)
		{
			int read = await input.ReadAsync(buffer.AsMemory(0, (int)Math.Min(size, buffer.Length)));
			if (read == 0)
			{
				throw new EndOfStreamException("Source file changed while copying: " + source);
			}
			await output.WriteAsync(buffer.AsMemory(0, read));
			onCopied?.Invoke(read);
			size -= read;
		}
	}

	private static async Task AddFileToArchiveAsync(ZipArchive zip, string filePath, string entryName, Action<long>? onCopied = null)
	{
		await using FileStream input = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read, 65536, useAsync: true);
		ZipArchiveEntry zipArchiveEntry = zip.CreateEntry(entryName, CompressionLevel.Optimal);
		using Stream output = zipArchiveEntry.Open();
		await CopyStreamWithProgressAsync(input, output, onCopied);
	}

	private static async Task CopyStreamWithProgressAsync(Stream input, Stream output, Action<long>? onCopied)
	{
		byte[] buffer = new byte[65536];
		while (true)
		{
			int num;
			int count = (num = await input.ReadAsync(buffer.AsMemory()));
			if (num == 0)
			{
				break;
			}
			await output.WriteAsync(buffer.AsMemory(0, count));
			onCopied?.Invoke(count);
		}
	}

	private static void WriteEntry(ZipArchive zip, string name, byte[] data)
	{
		using Stream stream = zip.CreateEntry(name, CompressionLevel.Optimal).Open();
		stream.Write(data);
	}

	private static void WriteSettingsEntries(ZipArchive zip)
	{
		SharedSettings current = SharedSettings.Current;
		string[] propertiesList = PropertiesList;
		foreach (string text in propertiesList)
		{
			PropertyInfo property = typeof(SharedSettings).GetProperty(text, BindingFlags.Instance | BindingFlags.Public);
			if (property == null || !property.CanRead)
			{
				Log("Skipping unavailable setting " + text);
				continue;
			}
			object value = property.GetValue(current);
			if (value != null)
			{
				WriteEntry(zip, text, SerializeSetting(text, value));
			}
		}
	}

	private static byte[] SerializeSetting(string name, object value)
	{
		if (value is int value2)
		{
			byte[] array = new byte[4];
			BinaryPrimitives.WriteInt32BigEndian(array, value2);
			return array;
		}
		if (value is Enum value3)
		{
			byte[] array2 = new byte[4];
			BinaryPrimitives.WriteInt32BigEndian(array2, Convert.ToInt32(value3, CultureInfo.InvariantCulture));
			return array2;
		}
		if (value is bool flag)
		{
			return new byte[1] { flag ? ((byte)1) : ((byte)0) };
		}
		if (value is long value4)
		{
			byte[] array3 = new byte[8];
			BinaryPrimitives.WriteInt64BigEndian(array3, value4);
			return array3;
		}
		if (value is double value5)
		{
			byte[] array4 = new byte[8];
			BinaryPrimitives.WriteInt64BigEndian(array4, BitConverter.DoubleToInt64Bits(value5));
			return array4;
		}
		if (value is decimal num)
		{
			return Encoding.UTF8.GetBytes(num.ToString(CultureInfo.InvariantCulture));
		}
		if (value is string text)
		{
			return Encoding.UTF8.GetBytes(text);
		}
		throw new NotSupportedException($"Unsupported backup setting type: {name} ({value.GetType()}).");
	}

	private static List<(PropertyInfo Property, object Value)> DecodeSettings(ExtractedBackup backup)
	{
		List<(PropertyInfo, object)> list = new List<(PropertyInfo, object)>();
		string[] propertiesList = PropertiesList;
		foreach (string text in propertiesList)
		{
			if (!backup.Settings.TryGetValue(text, out byte[] value))
			{
				continue;
			}
			PropertyInfo property = typeof(SharedSettings).GetProperty(text, BindingFlags.Instance | BindingFlags.Public);
			if (property == null || !property.CanWrite)
			{
				Log("Skipping unavailable restored setting " + text);
				continue;
			}
			Type type = Nullable.GetUnderlyingType(property.PropertyType) ?? property.PropertyType;
			object item;
			if (type == typeof(string))
			{
				item = StrictUtf8.GetString(value);
			}
			else if (type == typeof(int))
			{
				RequireLength(text, value, 4);
				item = BinaryPrimitives.ReadInt32BigEndian(value);
			}
			else if (type.IsEnum)
			{
				RequireLength(text, value, 4);
				item = Enum.ToObject(type, BinaryPrimitives.ReadInt32BigEndian(value));
			}
			else if (type == typeof(bool))
			{
				RequireLength(text, value, 1);
				item = value[0] != 0;
			}
			else if (type == typeof(long))
			{
				RequireLength(text, value, 8);
				item = BinaryPrimitives.ReadInt64BigEndian(value);
			}
			else if (type == typeof(double))
			{
				RequireLength(text, value, 8);
				item = BitConverter.Int64BitsToDouble(BinaryPrimitives.ReadInt64BigEndian(value));
			}
			else
			{
				if (!(type == typeof(decimal)))
				{
					Log($"Unsupported restored setting {text}: {type}");
					continue;
				}
				if (!decimal.TryParse(StrictUtf8.GetString(value), NumberStyles.Any, CultureInfo.InvariantCulture, out var result))
				{
					throw new InvalidDataException("Invalid decimal value for " + text + ".");
				}
				item = result;
			}
			list.Add((property, item));
		}
		return list;
	}

	private static void ApplySettings(List<(PropertyInfo Property, object Value)> decoded)
	{
		foreach (var (propertyInfo, value) in decoded)
		{
			propertyInfo.SetValue(SharedSettings.Current, value);
		}
	}

	private static void RequireLength(string name, byte[] data, int length)
	{
		if (data.Length != length)
		{
			throw new InvalidDataException($"Invalid length of backup setting {name}: {data.Length}, expected {length}.");
		}
	}

	public static List<FileSystemElement> GetFiles()
	{
		if (OperatingSystem.IsAndroid())
		{
			PlatformHelper.DroidService?.FileMigrator_MigrateBackups(null);
		}
		List<FileSystemElement> list = new List<FileSystemElement>();
		list.AddRange(GetBackupFilesFromFolder(FileSystemHelper.LocalStoragePath));
		list.AddRange(GetBackupFilesFromFolder(Path.Combine(FileSystemHelper.LocalStoragePath, "backup")));
		if (OperatingSystem.IsIOS())
		{
			list.AddRange(GetBackupFilesFromFolder(FileSystemHelper.LocalPublicPath));
		}
		string externalStoragePath = FileSystemHelper.ExternalStoragePath;
		if (!string.IsNullOrEmpty(externalStoragePath))
		{
			list.AddRange(GetBackupFilesFromFolder(Path.Combine(externalStoragePath, "backup")));
		}
		return list.OrderByDescending((FileSystemElement fileSystemElement) => fileSystemElement.Name).ToList();
	}

	private static List<FileSystemElement> GetBackupFilesFromFolder(string? folder)
	{
		try
		{
			if (string.IsNullOrWhiteSpace(folder) || !Directory.Exists(folder))
			{
				return new List<FileSystemElement>();
			}
			return (from path in Directory.GetFiles(folder, "*", SearchOption.TopDirectoryOnly)
				where path.EndsWith(".cbz", StringComparison.OrdinalIgnoreCase)
				select new FileSystemElement(path, FileSystemElementType.File)).ToList();
		}
		catch (Exception value)
		{
			Log($"Backup enumeration failed for {folder}: {value}");
			return new List<FileSystemElement>();
		}
	}

	public static async Task<string> LoadFromBackup(FileSystemElement fse, IProgress<string>? progress)
	{
		BackupRestoreResult backupRestoreResult = await LoadFromBackupDetailed(fse, progress);
		return backupRestoreResult.Success ? backupRestoreResult.CarName : ("Error!\n" + backupRestoreResult.ErrorMessage);
	}

	public static async Task<BackupRestoreResult> LoadFromBackupDetailed(FileSystemElement fse, IProgress<string>? progress)
	{
		await OperationGate.WaitAsync();
		string workDir = null;
		try
		{
			LifecycleLogger.Log("Start restoring from backup: " + fse.Path, "LoadFromBackupDetailed", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Backup\\BackupManager.cs", 463, writeToLog: true);
			workDir = CreateWorkDirectory("backup-restore");
			string archivePath;
			if (fse.FileResult != null)
			{
				progress?.Report("Reading backup...");
				archivePath = Path.Combine(workDir, "selected.cbz");
				using Stream input = await fse.FileResult.OpenReadAsync();
				await using FileStream output = new FileStream(archivePath, FileMode.CreateNew, FileAccess.Write, FileShare.None, 65536, useAsync: true);
				long num = -1L;
				try
				{
					if (input.CanSeek)
					{
						num = input.Length - input.Position;
					}
				}
				catch (Exception ex) when ((ex is IOException || ex is NotSupportedException) ? true : false)
				{
				}
				if (num >= 0)
				{
					ByteProgress readProgress = new ByteProgress((int value) =>
					{
						progress?.Report($"Reading backup...\n{value}%");
					}, Math.Max(1L, num));
					ProgressSlice slice = new ProgressSlice(readProgress, Math.Max(1L, num));
					await CopyStreamWithProgressAsync(input, output, slice.Advance);
					slice.Complete();
					readProgress.Complete();
				}
				else
				{
					progress?.Report("Reading backup...");
					await CopyStreamWithProgressAsync(input, output, null);
				}
			}
			else
			{
				if (string.IsNullOrEmpty(fse.Path))
				{
					throw new FileNotFoundException("Backup path is empty.");
				}
				archivePath = fse.Path;
			}
			progress?.Report("Checking backup integrity...\n0%");
			ExtractedBackup staged = await ReadAndVerifyArchiveAsync(archivePath, workDir, (int value) =>
			{
				progress?.Report($"Checking backup integrity...\n{value}%");
			});
			List<(PropertyInfo Property, object Value)> decodedSettings = DecodeSettings(staged);
			progress?.Report("Backup integrity OK");
			progress?.Report("Clearing current data...");
			await DriveCycleRepository.Instance.DeleteAllTripsAsync();
			await CarRepository.Instance.DeleteAllCarsAsync();
			List<StagedFile> list = staged.Files.Values.Where((StagedFile stagedFile) => !stagedFile.Name.Equals("drivecyclesv2.db.bak", StringComparison.OrdinalIgnoreCase)).ToList();
			double num2 = ((IEnumerable<StagedFile>)list).Sum((Func<StagedFile, double>)((StagedFile stagedFile) => ProgressFileLength(stagedFile.Path)));
			if (staged.DatabaseBackupPath != null)
			{
				num2 += (double)ProgressFileLength(staged.DatabaseBackupPath);
			}
			ByteProgress restoreProgress = new ByteProgress((int value) =>
			{
				progress?.Report($"Restoring backup...\n{value}%");
			}, num2);
			ApplySettings(decodedSettings);
			foreach (StagedFile item in list)
			{
				ProgressSlice slice = new ProgressSlice(restoreProgress, ProgressFileLength(item.Path));
				await RestoreFileAsync(item, slice.Advance);
				slice.Complete();
			}
			if (staged.HasLegacyGarage)
			{
				LifecycleLogger.Log("Converting legacy garage data...", "LoadFromBackupDetailed", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Backup\\BackupManager.cs", 525, writeToLog: true);
				progress?.Report("Converting legacy garage data...");
				await GarageModel.ConvertJsonToDB();
			}
			if (staged.HasLegacyTrips || staged.Files.Keys.Any((string text) => text.EndsWith(".v1bak", StringComparison.OrdinalIgnoreCase)))
			{
				LifecycleLogger.Log("Converting legacy trips...", "LoadFromBackupDetailed", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Backup\\BackupManager.cs", 531, writeToLog: true);
				progress?.Report("Converting legacy trips...");
				await DriveCycleV1ToV2Converter.ConvertAllFiles();
			}
			if (staged.DatabaseBackupPath != null)
			{
				LifecycleLogger.Log("Restoring SQLite backup...", "LoadFromBackupDetailed", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Backup\\BackupManager.cs", 537, writeToLog: true);
				progress?.Report($"Restoring backup...\n{restoreProgress.Percent}%");
				ProgressSlice slice = new ProgressSlice(restoreProgress, ProgressFileLength(staged.DatabaseBackupPath));
				await DriveCycleDatabase.Instance.RestoreDBFromBackup(staged.DatabaseBackupPath, slice.Advance);
				slice.Complete();
			}
			restoreProgress.Complete();
			if (OperatingSystem.IsAndroid())
			{
				PlatformHelper.DroidService?.FileMigrator_MigrateBackups(null);
			}
			progress?.Report("Finalizing...");
			bool carFound = await new GarageModel().RestoreFromBackup();
			PIDOverrideDictionary.Instance.Load();
			await DriveCycleRepository.Instance.FixDatabase();
			await CarRepository.Instance.EnsureCarsIntegrityAsync();
			return new BackupRestoreResult(Success: true, carFound ? SharedSettings.Current.CurrentCarName : "Car not found", null);
		}
		catch (Exception ex2)
		{
			Log("LoadFromBackup failed: " + ex2);
			return new BackupRestoreResult(Success: false, "", ex2.Message);
		}
		finally
		{
			if (workDir != null)
			{
				TryDeleteDirectory(workDir);
			}
			OperationGate.Release();
		}
	}

	private static async Task<ExtractedBackup> ReadAndVerifyArchiveAsync(string archivePath, string workDir, Action<int>? onPercent)
	{
		ExtractedBackup result = new ExtractedBackup();
		ExtractedBackup result2;
		await using (FileStream file = new FileStream(archivePath, FileMode.Open, FileAccess.Read, FileShare.Read, 65536, useAsync: true))
		{
			using ZipArchive zip = new ZipArchive(file, ZipArchiveMode.Read, leaveOpen: true);
			if (zip.Entries.Count > 100000)
			{
				throw new InvalidDataException("Too many entries in backup.");
			}
			double total = ((IEnumerable<ZipArchiveEntry>)zip.Entries).Sum((Func<ZipArchiveEntry, double>)((ZipArchiveEntry zipArchiveEntry) => Math.Max(1L, zipArchiveEntry.Length)));
			ByteProgress checkProgress = new ByteProgress((int obj) =>
			{
				onPercent?.Invoke(obj);
			}, total);
			long totalBytes = 0L;
			int index = 0;
			foreach (ZipArchiveEntry entry in zip.Entries)
			{
				if (entry.Length < 0 || entry.Length > 17179869184L || entry.Length > 68719476736L - totalBytes)
				{
					throw new InvalidDataException("ZIP entry size limit exceeded: " + entry.FullName);
				}
				totalBytes += entry.Length;
				string name = GetEntryFileName(entry.FullName);
				bool flag = entry.FullName.EndsWith('/') || entry.FullName.EndsWith('\\') || string.IsNullOrEmpty(name);
				bool isSetting = !flag && SettingsNames.Contains(name);
				bool isMarker = !flag && name == "BACKUP" && entry.FullName == "BACKUP";
				bool isSupportedFile = !flag && IsSupportedBackupFile(name);
				if (flag)
				{
					if (entry.Length != 0L)
					{
						throw new InvalidDataException("Invalid directory entry: " + entry.FullName);
					}
					checkProgress.Advance(1L);
					index++;
					continue;
				}
				if ((isSetting && entry.Length > 67108864) || (isMarker && entry.Length > 65536))
				{
					throw new InvalidDataException("Backup entry too large: " + name);
				}
				string stagedPath = (isSupportedFile ? Path.Combine(workDir, $"entry-{index:D6}.bin") : null);
				MemoryStream settingMemory = (isSetting ? new MemoryStream((int)entry.Length) : null);
				await using FileStream destination = ((stagedPath != null) ? new FileStream(stagedPath, FileMode.CreateNew, FileAccess.Write, FileShare.None, 65536, useAsync: true) : null);
				using Stream source = entry.Open();
				byte[] buffer = new byte[65536];
				long actual = 0L;
				uint crc = uint.MaxValue;
				ProgressSlice entrySlice = new ProgressSlice(checkProgress, Math.Max(1L, entry.Length));
				while (true)
				{
					int num;
					int count = (num = await source.ReadAsync(buffer.AsMemory()));
					if (num <= 0)
					{
						break;
					}
					actual += count;
					if (actual > entry.Length)
					{
						throw new InvalidDataException("Invalid ZIP entry length: " + entry.FullName);
					}
					crc = UpdateCrc32(crc, buffer.AsSpan(0, count));
					if (destination != null)
					{
						await destination.WriteAsync(buffer.AsMemory(0, count));
					}
					else
					{
						settingMemory?.Write(buffer, 0, count);
					}
					entrySlice.Advance(count);
				}
				if (actual != entry.Length || ~crc != entry.Crc32)
				{
					throw new InvalidDataException("Invalid size or CRC32 for ZIP entry: " + entry.FullName);
				}
				entrySlice.Complete();
				if (isMarker)
				{
					result.HasMarker = true;
				}
				if (isSetting)
				{
					result.Settings[name] = settingMemory.ToArray();
				}
				settingMemory?.Dispose();
				if (isSupportedFile)
				{
					if (name.EndsWith(".brc", StringComparison.OrdinalIgnoreCase) && result.Files.ContainsKey(name))
					{
						name = MakeUniqueRecordName(name, new HashSet<string>(result.Files.Keys, StringComparer.OrdinalIgnoreCase));
					}
					result.Files[name] = new StagedFile(name, stagedPath);
				}
				index++;
			}
			if (!result.HasMarker)
			{
				throw new InvalidDataException("This ZIP file is not a Car Scanner backup (BACKUP marker missing).");
			}
			checkProgress.Complete();
			result2 = result;
		}
		return result2;
	}

	private static string GetEntryFileName(string zipName)
	{
		if (string.IsNullOrEmpty(zipName))
		{
			return "";
		}
		string text = zipName.Replace('\\', '/');
		int num = text.LastIndexOf('/');
		string text2 = ((num < 0) ? text : text.Substring(num + 1));
		if (text2 == "." || text2 == ".." || text2.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
		{
			return "";
		}
		return text2;
	}

	private static bool IsSupportedBackupFile(string name)
	{
		if (!name.Equals("drivecyclesv2.db.bak", StringComparison.OrdinalIgnoreCase) && !name.Equals("garage.json", StringComparison.OrdinalIgnoreCase) && !name.Equals("coding.bak", StringComparison.OrdinalIgnoreCase) && !name.EndsWith(".v1bak", StringComparison.OrdinalIgnoreCase) && !name.EndsWith(".brc", StringComparison.OrdinalIgnoreCase))
		{
			return name.EndsWith("drivecycles.bin", StringComparison.OrdinalIgnoreCase);
		}
		return true;
	}

	private static async Task RestoreFileAsync(StagedFile file, Action<long>? onCopied = null)
	{
		string destination = (file.Name.Equals("coding.bak", StringComparison.OrdinalIgnoreCase) ? Path.Combine(FileSystemHelper.LocalPublicPath, file.Name) : FileSystemHelper.GetLocalFilePath(file.Name));
		string directoryName = Path.GetDirectoryName(destination);
		if (!string.IsNullOrEmpty(directoryName))
		{
			Directory.CreateDirectory(directoryName);
		}
		string tempPath = destination + "." + Guid.NewGuid().ToString("N") + ".tmp";
		try
		{
			await using (FileStream source = new FileStream(file.Path, FileMode.Open, FileAccess.Read, FileShare.Read, 65536, useAsync: true))
			{
				await using FileStream output = new FileStream(tempPath, FileMode.CreateNew, FileAccess.Write, FileShare.None, 65536, useAsync: true);
				await CopyStreamWithProgressAsync(source, output, onCopied);
			}
			File.Move(tempPath, destination, overwrite: true);
		}
		finally
		{
			TryDelete(tempPath);
		}
	}

	public static bool IsBackupValid(Stream stream)
	{
		return ZipContainsEntry(stream, "BACKUP");
	}

	public static bool ZipContainsEntry(Stream stream, string entry)
	{
		if (stream == null || !stream.CanSeek)
		{
			return false;
		}
		long position = stream.Position;
		try
		{
			stream.Seek(0L, SeekOrigin.Begin);
			using ZipArchive zipArchive = new ZipArchive(stream, ZipArchiveMode.Read, leaveOpen: true);
			return zipArchive.Entries.Any((ZipArchiveEntry zipArchiveEntry) => string.Equals(zipArchiveEntry.FullName, entry, StringComparison.Ordinal));
		}
		catch (Exception ex)
		{
			Log("ZipContainsEntry: " + ex);
			return false;
		}
		finally
		{
			try
			{
				stream.Seek(position, SeekOrigin.Begin);
			}
			catch
			{
			}
		}
	}

	private static uint[] CreateCrcTable()
	{
		uint[] array = new uint[256];
		for (uint num = 0u; num < 256; num++)
		{
			uint num2 = num;
			for (int num3 = 0; num3 < 8; num3++)
			{
				num2 = (num2 >> 1) ^ (uint)(((num2 & 1) != 0) ? (-306674912) : 0);
			}
			array[num] = num2;
		}
		return array;
	}

	private static uint UpdateCrc32(uint crc, ReadOnlySpan<byte> bytes)
	{
		ReadOnlySpan<byte> readOnlySpan = bytes;
		for (int num = 0; num < readOnlySpan.Length; num++)
		{
			byte b2 = readOnlySpan[num];
			crc = (crc >> 8) ^ CrcTable[(crc ^ b2) & 0xFF];
		}
		return crc;
	}

	private static string CreateWorkDirectory(string prefix)
	{
		string text = Path.Combine(FileSystemHelper.LocalCachePath, prefix + "-" + Guid.NewGuid().ToString("N"));
		Directory.CreateDirectory(text);
		return text;
	}

	private static void TryDelete(string path)
	{
		try
		{
			if (File.Exists(path))
			{
				File.Delete(path);
			}
		}
		catch (Exception ex)
		{
			Log("Temporary file cleanup failed: " + ex);
		}
	}

	private static void TryDeleteDirectory(string path)
	{
		try
		{
			if (Directory.Exists(path))
			{
				Directory.Delete(path, recursive: true);
			}
		}
		catch (Exception ex)
		{
			Log("Temporary directory cleanup failed: " + ex);
		}
	}

	private static void Log(string message)
	{
		try
		{
			LifecycleLogger.Log("[BACKUP] " + message, "Log", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Backup\\BackupManager.cs", 732, writeToLog: true);
		}
		catch
		{
		}
	}
}
