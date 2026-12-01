using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using CarScannerMaui.Common;
using SQLite;
using SQLitePCL;

namespace CarScannerMaui.DriveCyclesV2;

public sealed class DriveCycleDatabase
{
	public const int CurrentSchemaVersion = 1;

	private static Lazy<DriveCycleDatabase> _lazy = new Lazy<DriveCycleDatabase>(() => new DriveCycleDatabase());

	private readonly SemaphoreSlim _initGate = new SemaphoreSlim(1, 1);

	private bool _initialized;

	private readonly SemaphoreSlim _backupGate = new SemaphoreSlim(1, 1);

	public static string GetDBPath => FileSystemHelper.GetLocalFilePath("drivecyclesv2.db");

	public static DriveCycleDatabase Instance => _lazy.Value;

	public SQLiteAsyncConnection Connection { get; private set; }

	public static void Reset()
	{
		_lazy = new Lazy<DriveCycleDatabase>(() => new DriveCycleDatabase());
		DriveCycleRepository.Reset();
	}

	private DriveCycleDatabase()
	{
	}

	public async Task InitializeAsync()
	{
		if (_initialized)
		{
			return;
		}
		await _initGate.WaitAsync().ConfigureAwait(continueOnCapturedContext: false);
		try
		{
			if (!_initialized)
			{
				Batteries_V2.Init();
				string getDBPath = GetDBPath;
				SQLiteOpenFlags sQLiteOpenFlags = SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.Create | SQLiteOpenFlags.SharedCache;
				Connection = new SQLiteAsyncConnection(getDBPath, sQLiteOpenFlags);
				await ApplyPragmasAsync().ConfigureAwait(continueOnCapturedContext: false);
				await Connection.RunInTransactionAsync((SQLiteConnection conn) =>
				{
					conn.CreateTable<TripRow>();
					conn.Execute("CREATE INDEX IF NOT EXISTS ix_trips_car_start ON trips(car_id, started_utc_ms);");
					conn.Execute("CREATE INDEX IF NOT EXISTS ix_trips_started   ON trips(started_utc_ms);");
					conn.Execute("CREATE TABLE IF NOT EXISTS meta (key TEXT PRIMARY KEY, value TEXT NOT NULL);");
				}).ConfigureAwait(continueOnCapturedContext: false);
				int num = await GetSchemaVersionAsync().ConfigureAwait(continueOnCapturedContext: false);
				if (num == 0)
				{
					await SetSchemaVersionAsync(1).ConfigureAwait(continueOnCapturedContext: false);
				}
				else if (num < 1)
				{
					await RunMigrationsAsync(num).ConfigureAwait(continueOnCapturedContext: false);
					await SetSchemaVersionAsync(1).ConfigureAwait(continueOnCapturedContext: false);
				}
				_initialized = true;
			}
		}
		catch (Exception)
		{
		}
		finally
		{
			_initGate.Release();
		}
	}

	private async Task ApplyPragmasAsync()
	{
		await Connection.ExecuteScalarAsync<string>("PRAGMA journal_mode=WAL;", Array.Empty<object>()).ConfigureAwait(continueOnCapturedContext: false);
		await Connection.ExecuteAsync("PRAGMA synchronous=NORMAL;").ConfigureAwait(continueOnCapturedContext: false);
		await Connection.ExecuteAsync("PRAGMA foreign_keys=ON;").ConfigureAwait(continueOnCapturedContext: false);
		await Connection.ExecuteScalarAsync<long>("PRAGMA busy_timeout=5000", Array.Empty<object>()).ConfigureAwait(continueOnCapturedContext: false);
	}

	private async Task<int> GetSchemaVersionAsync()
	{
		try
		{
			int result;
			return int.TryParse(await Connection.ExecuteScalarAsync<string>("SELECT value FROM meta WHERE key = 'schema_version' LIMIT 1;", Array.Empty<object>()).ConfigureAwait(continueOnCapturedContext: false), out result) ? result : 0;
		}
		catch
		{
			return 0;
		}
	}

	private Task SetSchemaVersionAsync(int version)
	{
		return Connection.ExecuteAsync("INSERT INTO meta(key, value) VALUES('schema_version', @p0) ON CONFLICT(key) DO UPDATE SET value = @p0;", version.ToString());
	}

	private async Task RunMigrationsAsync(int fromVersion)
	{
		await Task.CompletedTask;
	}

	public async Task CreateDBBackup(string outputPath)
	{
		if (string.IsNullOrWhiteSpace(outputPath))
		{
			throw new ArgumentException("outputPath is null or empty.", "outputPath");
		}
		await InitializeAsync().ConfigureAwait(continueOnCapturedContext: false);
		await _backupGate.WaitAsync().ConfigureAwait(continueOnCapturedContext: false);
		try
		{
			string directoryName = Path.GetDirectoryName(outputPath);
			if (!string.IsNullOrEmpty(directoryName) && !Directory.Exists(directoryName))
			{
				Directory.CreateDirectory(directoryName);
			}
			if (File.Exists(outputPath))
			{
				File.Delete(outputPath);
			}
			string text = outputPath.Replace("'", "''");
			string text2 = "VACUUM INTO '" + text + "';";
			await Connection.ExecuteAsync(text2).ConfigureAwait(continueOnCapturedContext: false);
		}
		finally
		{
			_backupGate.Release();
		}
	}

	public async Task RestoreDBFromBackup(string backupPath, Action<long>? onBytesCopied = null)
	{
		if (string.IsNullOrWhiteSpace(backupPath))
		{
			throw new ArgumentException("backupPath is null or empty.", "backupPath");
		}
		if (!File.Exists(backupPath))
		{
			throw new FileNotFoundException("Backup file not found.", backupPath);
		}
		await _backupGate.WaitAsync().ConfigureAwait(continueOnCapturedContext: false);
		try
		{
			await InitializeAsync().ConfigureAwait(continueOnCapturedContext: false);
			string dbPath = GetDBPath;
			try
			{
				if (Connection != null)
				{
					await Connection.CloseAsync().ConfigureAwait(continueOnCapturedContext: false);
				}
			}
			catch (Exception)
			{
			}
			string path = dbPath + "-wal";
			string path2 = dbPath + "-shm";
			TryDeleteFile(path);
			TryDeleteFile(path2);
			string directoryName = Path.GetDirectoryName(dbPath);
			if (!string.IsNullOrEmpty(directoryName) && !Directory.Exists(directoryName))
			{
				Directory.CreateDirectory(directoryName);
			}
			TryDeleteFile(dbPath);
			await using (FileStream source = new FileStream(backupPath, FileMode.Open, FileAccess.Read, FileShare.Read, 65536, useAsync: true))
			{
				await using FileStream destination = new FileStream(dbPath, FileMode.Create, FileAccess.Write, FileShare.None, 65536, useAsync: true);
				byte[] buffer = new byte[65536];
				while (true)
				{
					int num;
					int bytesRead = (num = await source.ReadAsync(buffer.AsMemory()));
					if (num <= 0)
					{
						break;
					}
					await destination.WriteAsync(buffer.AsMemory(0, bytesRead));
					onBytesCopied?.Invoke(bytesRead);
				}
				await destination.FlushAsync();
			}
			Reset();
			await Instance.InitializeAsync().ConfigureAwait(continueOnCapturedContext: false);
		}
		finally
		{
			_backupGate.Release();
		}
	}

	private static void TryDeleteFile(string path)
	{
		try
		{
			if (File.Exists(path))
			{
				File.Delete(path);
			}
		}
		catch
		{
		}
	}

	public async Task RecreateAsync()
	{
		await _backupGate.WaitAsync().ConfigureAwait(continueOnCapturedContext: false);
		try
		{
			try
			{
				if (Connection != null)
				{
					await Connection.CloseAsync().ConfigureAwait(continueOnCapturedContext: false);
				}
			}
			catch
			{
			}
			string getDBPath = GetDBPath;
			try
			{
				if (File.Exists(getDBPath))
				{
					string? path = Path.GetDirectoryName(getDBPath) ?? string.Empty;
					string? fileName = Path.GetFileName(getDBPath);
					string text = DateTime.UtcNow.ToString("yyyyMMdd_HHmmss");
					string path2 = fileName + ".corrupt_" + text;
					string text2 = Path.Combine(path, path2);
					if (File.Exists(text2))
					{
						File.Delete(text2);
					}
					File.Move(getDBPath, text2);
				}
				TryDeleteFile(getDBPath + "-wal");
				TryDeleteFile(getDBPath + "-shm");
			}
			catch
			{
			}
			Reset();
			await Instance.InitializeAsync().ConfigureAwait(continueOnCapturedContext: false);
		}
		finally
		{
			_backupGate.Release();
		}
	}
}
