using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using CarScannerMaui.Common;
using CarScannerMaui.Settings;
using Microsoft.Maui.Storage;

namespace CarScannerMaui.ProfilesV2;

internal static class ProfileV8UpdateService
{
	private static readonly object StateLock = new object();

	private static readonly string[] EmbeddedFiles = new string[5] { "profiles_cat", "profiles_db_0", "profiles_db_1", "profiles_db_2", "profiles_db_3" };

	private static bool _initialized;

	private static string _embeddedFingerprint = "";

	private static string Root => Path.Combine(FileSystem.AppDataDirectory, "profiles_v8");

	private static string LegacyCacheRoot => Path.Combine(FileSystem.CacheDirectory, "profiles_v8");

	private static string ActiveFile => Path.Combine(Root, "active.txt");

	private static string BaseFile => Path.Combine(Root, "embedded_base.txt");

	private static bool IsVersion(string? value)
	{
		if (!string.IsNullOrWhiteSpace(value) && value.Length <= 64)
		{
			int num = value.Count((char c2) => c2 == '.');
			Version result;
			if (num >= 2 && num <= 3 && value.All((char c2) => (c2 >= '0' && c2 <= '9') || c2 == '.'))
			{
				return Version.TryParse(value, out result);
			}
		}
		return false;
	}

	private static string ComputeEmbeddedFingerprint()
	{
		using IncrementalHash incrementalHash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
		string[] embeddedFiles = EmbeddedFiles;
		foreach (string text in embeddedFiles)
		{
			using Stream source = PackageFileReader.OpenFileStream(text) ?? throw new FileNotFoundException("Missing embedded profile resource: " + text);
			incrementalHash.AppendData(Encoding.UTF8.GetBytes(text + "\n"));
			incrementalHash.AppendData(SHA256.HashData(source));
		}
		return Convert.ToHexString(incrementalHash.GetHashAndReset());
	}

	private static void WriteActiveMarker(string version)
	{
		string text = ActiveFile + ".tmp";
		File.WriteAllText(text, App.Version + "\n" + version + "\n" + _embeddedFingerprint + "\n", new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
		File.Move(text, ActiveFile, overwrite: true);
	}

	private static bool ValidateStoredSet(string directory)
	{
		try
		{
			string path = Path.Combine(directory, "manifest.json");
			if (!File.Exists(path))
			{
				return false;
			}
			using FileStream stream = File.OpenRead(path);
			ProfileV8UpdateManifest profileV8UpdateManifest = ProfileV8UpdateManifest.Read(stream);
			if (Directory.GetFiles(directory).Length != profileV8UpdateManifest.Files.Count + 1)
			{
				return false;
			}
			foreach (ProfileV8FileInfo file in profileV8UpdateManifest.Files)
			{
				using FileStream stream2 = File.OpenRead(Path.Combine(directory, file.Name));
				VerifyDigest(stream2, file.Size, file.Sha256, file.Name);
			}
			using FileStream packed = File.OpenRead(Path.Combine(directory, "profiles_cat"));
			ProfileDatabaseV8.ReadCatalog(packed);
			return true;
		}
		catch (Exception)
		{
			return false;
		}
	}

	internal static void EnsureStorageReady()
	{
		lock (StateLock)
		{
			if (_initialized)
			{
				return;
			}
			Directory.CreateDirectory(Root);
			_embeddedFingerprint = ComputeEmbeddedFingerprint();
			bool flag = false;
			bool flag2 = File.Exists(BaseFile);
			if (flag2)
			{
				string[] array = File.ReadAllLines(BaseFile);
				flag = array.Length != 2 || array[0] != App.Version || array[1] != _embeddedFingerprint;
			}
			string[] array2 = (File.Exists(ActiveFile) ? File.ReadAllLines(ActiveFile) : null);
			if (array2 != null)
			{
				int num = array2.Length;
				bool flag3 = ((num < 2 || num > 3) ? true : false);
				if (flag3 || array2[0] != App.Version || !IsVersion(array2[1]) || (array2.Length == 3 && array2[2] != _embeddedFingerprint))
				{
					flag = true;
				}
				else if (array2.Length == 2 && !flag2)
				{
					flag = true;
				}
				else if (!flag && !ValidateStoredSet(Path.Combine(Root, App.Version, array2[1])))
				{
					flag = true;
				}
			}
			bool flag4 = File.Exists(Path.Combine(LegacyCacheRoot, "active.txt"));
			if (flag)
			{
				if (File.Exists(ActiveFile))
				{
					File.Delete(ActiveFile);
				}
				CleanupObsoleteVersions(null);
			}
			else
			{
				if ((array2 != null && array2.Length == 2) & flag2)
				{
					WriteActiveMarker(array2[1]);
				}
				string keepDirectory = null;
				if (File.Exists(ActiveFile))
				{
					string[] array3 = File.ReadAllLines(ActiveFile);
					if (array3.Length == 3 && array3[0] == App.Version && array3[2] == _embeddedFingerprint)
					{
						keepDirectory = Path.Combine(Root, array3[0], array3[1]);
					}
				}
				CleanupObsoleteVersions(keepDirectory);
			}
			foreach (string item in Directory.EnumerateDirectories(Root, "download_*"))
			{
				try
				{
					Directory.Delete(item, recursive: true);
				}
				catch (IOException)
				{
				}
				catch (UnauthorizedAccessException)
				{
				}
			}
			if (Directory.Exists(LegacyCacheRoot) && !Path.GetFullPath(LegacyCacheRoot).Equals(Path.GetFullPath(Root), StringComparison.Ordinal))
			{
				try
				{
					Directory.Delete(LegacyCacheRoot, recursive: true);
				}
				catch (IOException)
				{
				}
				catch (UnauthorizedAccessException)
				{
				}
			}
			if ((flag || !flag2) | flag4)
			{
				SharedSettings.Current.LastTimeDBUpdateChecked = 0L;
			}
			if (flag || !flag2 || (flag4 && array2 == null))
			{
				SharedSettings.Current.ForceProfileUpdateScheduled = true;
			}
			string text = BaseFile + ".tmp";
			File.WriteAllText(text, App.Version + "\n" + _embeddedFingerprint + "\n", new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
			File.Move(text, BaseFile, overwrite: true);
			_initialized = true;
		}
	}

	private static (string Version, string Path, ProfileV8UpdateManifest Manifest)? Active()
	{
		EnsureStorageReady();
		lock (StateLock)
		{
			if (!File.Exists(ActiveFile))
			{
				return null;
			}
			try
			{
				string[] array = File.ReadAllLines(ActiveFile);
				if (array.Length != 3 || array[0] != App.Version || !IsVersion(array[1]) || array[2] != _embeddedFingerprint)
				{
					return null;
				}
				string dir = Path.Combine(Root, array[0], array[1]);
				if (!File.Exists(Path.Combine(dir, "profiles_cat")) || !File.Exists(Path.Combine(dir, "manifest.json")))
				{
					return null;
				}
				ProfileV8UpdateManifest profileV8UpdateManifest;
				using (FileStream stream = File.OpenRead(Path.Combine(dir, "manifest.json")))
				{
					profileV8UpdateManifest = ProfileV8UpdateManifest.Read(stream);
				}
				if (profileV8UpdateManifest.Files.Any((ProfileV8FileInfo profileV8FileInfo) => !File.Exists(Path.Combine(dir, profileV8FileInfo.Name))))
				{
					return null;
				}
				return (array[1], dir, profileV8UpdateManifest);
			}
			catch
			{
				return null;
			}
		}
	}

	public static string GetUpdateVersion()
	{
		return Active()?.Version ?? "";
	}

	public static bool HasActiveUpdate()
	{
		return Active().HasValue;
	}

	public static Stream? OpenCatalog()
	{
		(string, string, ProfileV8UpdateManifest)? tuple = Active();
		if (tuple.HasValue)
		{
			return File.OpenRead(Path.Combine(tuple.Value.Item2, "profiles_cat"));
		}
		return null;
	}

	public static Stream? OpenDiff(int shard)
	{
		if (shard < 0 || shard > 3)
		{
			throw new ArgumentOutOfRangeException("shard");
		}
		(string, string, ProfileV8UpdateManifest)? tuple = Active();
		string text = "profiles_db_" + shard;
		if (!tuple.HasValue || tuple.Value.Item3.Find(text) == null)
		{
			return null;
		}
		return File.OpenRead(Path.Combine(tuple.Value.Item2, text));
	}

	public static void ValidateDiffHeader(int shard, Stream decodedDiff)
	{
		if (shard < 0 || shard > 3)
		{
			throw new ArgumentOutOfRangeException("shard");
		}
		if ((Active() ?? throw new InvalidDataException("No active v8 update")).Manifest.Find("profiles_db_" + shard) == null || !decodedDiff.CanSeek)
		{
			throw new InvalidDataException("Invalid or absent v8 update file");
		}
		long position = decodedDiff.Position;
		try
		{
			using BinaryReader binaryReader = new BinaryReader(decodedDiff, Encoding.UTF8, leaveOpen: true);
			if (decodedDiff.Length - decodedDiff.Position < 12)
			{
				throw new InvalidDataException("Truncated update header");
			}
			byte[] array = binaryReader.ReadBytes(4);
			long num = binaryReader.ReadInt64();
			if (array.Length != 4 || num <= 0 || num > 134217728)
			{
				throw new InvalidDataException("Invalid reconstructed container size");
			}
		}
		finally
		{
			decodedDiff.Position = position;
		}
	}

	public static void ValidateRebuiltShardSize(Stream reconstructed)
	{
		if (!reconstructed.CanSeek || reconstructed.Length <= 0 || reconstructed.Length > 134217728)
		{
			throw new InvalidDataException("Invalid reconstructed container size");
		}
		reconstructed.Position = 0L;
	}

	public static void DeleteUpdated()
	{
		EnsureStorageReady();
		lock (StateLock)
		{
			if (File.Exists(ActiveFile))
			{
				File.Delete(ActiveFile);
			}
		}
		CleanupObsoleteVersions(null);
	}

	public static bool VerifyUpdated()
	{
		(string, string, ProfileV8UpdateManifest)? tuple = Active();
		if (!tuple.HasValue)
		{
			return false;
		}
		try
		{
			foreach (ProfileV8FileInfo file in tuple.Value.Item3.Files)
			{
				using FileStream fileStream = File.OpenRead(Path.Combine(tuple.Value.Item2, file.Name));
				VerifyDigest(fileStream, file.Size, file.Sha256, file.Name);
				if (file.Name == "profiles_cat")
				{
					fileStream.Position = 0L;
					ProfileDatabaseV8.ReadCatalog(fileStream);
				}
			}
			return true;
		}
		catch
		{
			DeleteUpdated();
			return false;
		}
	}

	private static void VerifyDigest(Stream stream, long expectedLength, string expectedHash, string name)
	{
		if (stream.Length != expectedLength || Convert.ToHexString(SHA256.HashData(stream)) != expectedHash)
		{
			throw new InvalidDataException("Size or SHA-256 mismatch: " + name);
		}
	}

	private static bool CleanupObsoleteVersions(string? keepDirectory)
	{
		if (!Directory.Exists(Root))
		{
			return true;
		}
		bool result = true;
		string text = ((keepDirectory == null) ? null : Path.GetFullPath(keepDirectory));
		foreach (string item in Directory.EnumerateDirectories(Root))
		{
			if (Path.GetFileName(item).StartsWith("download_", StringComparison.Ordinal))
			{
				continue;
			}
			try
			{
				foreach (string item2 in Directory.EnumerateDirectories(item))
				{
					if (text == null || !string.Equals(Path.GetFullPath(item2), text, StringComparison.Ordinal))
					{
						try
						{
							Directory.Delete(item2, recursive: true);
						}
						catch (IOException)
						{
							result = false;
						}
						catch (UnauthorizedAccessException)
						{
							result = false;
						}
					}
				}
				if (!Directory.EnumerateFileSystemEntries(item).Any())
				{
					Directory.Delete(item);
				}
			}
			catch (IOException)
			{
				result = false;
			}
			catch (UnauthorizedAccessException)
			{
				result = false;
			}
		}
		return result;
	}

	public static async Task<bool> DownloadAsync(string urlBase, string version, long expectedSize, IProgress<string>? progress, CancellationToken cancellationToken)
	{
		if (!IsVersion(version) || expectedSize <= 0 || expectedSize > 536870912)
		{
			return false;
		}
		EnsureStorageReady();
		Directory.CreateDirectory(Root);
		string staging = Path.Combine(Root, "download_" + Guid.NewGuid().ToString("N"));
		Directory.CreateDirectory(staging);
		try
		{
			string zipPath = Path.Combine(staging, "download.zip");
			progress?.Report("Downloading profiles ZIP...");
			await using (FileStream destination = File.Create(zipPath))
			{
				await HttpDownloader.DownloadFileAsync($"{urlBase}/profiles/{App.Version}/{version}_p.db", null, cancellationToken, destination);
			}
			cancellationToken.ThrowIfCancellationRequested();
			if (new FileInfo(zipPath).Length != expectedSize)
			{
				throw new InvalidDataException("ZIP size differs from ver.txt");
			}
			using (ZipArchive archive = ZipFile.OpenRead(zipPath))
			{
				ZipArchiveEntry manifestEntry = archive.GetEntry("manifest.json") ?? throw new InvalidDataException("Missing manifest.json");
				if (manifestEntry.Length <= 0 || manifestEntry.Length > 131072)
				{
					throw new InvalidDataException("Invalid manifest size");
				}
				ProfileV8UpdateManifest manifest;
				using (Stream stream = manifestEntry.Open())
				{
					manifest = ProfileV8UpdateManifest.Read(stream);
				}
				HashSet<string> expectedNames = new HashSet<string>(manifest.Files.Select((ProfileV8FileInfo profileV8FileInfo) => profileV8FileInfo.Name), StringComparer.Ordinal) { "manifest.json" };
				if (archive.Entries.Count != expectedNames.Count || archive.Entries.Any((ZipArchiveEntry zipArchiveEntry2) => !expectedNames.Remove(zipArchiveEntry2.FullName)) || expectedNames.Count != 0)
				{
					throw new InvalidDataException("ZIP entries do not match the listed files");
				}
				cancellationToken.ThrowIfCancellationRequested();
				using (Stream input = manifestEntry.Open())
				{
					using FileStream destination = File.Create(Path.Combine(staging, "manifest.json"));
					await input.CopyToAsync(destination, cancellationToken);
				}
				if (new FileInfo(Path.Combine(staging, "manifest.json")).Length != manifestEntry.Length)
				{
					throw new InvalidDataException("Truncated manifest.json");
				}
				foreach (ProfileV8FileInfo info in manifest.Files)
				{
					ZipArchiveEntry zipArchiveEntry = archive.GetEntry(info.Name) ?? throw new InvalidDataException("Missing ZIP entry: " + info.Name);
					if (zipArchiveEntry.Length != info.Size)
					{
						throw new InvalidDataException("ZIP entry size mismatch: " + info.Name);
					}
					string target = Path.Combine(staging, info.Name);
					using (Stream input = zipArchiveEntry.Open())
					{
						using FileStream destination = File.Create(target);
						await input.CopyToAsync(destination, cancellationToken);
					}
					using FileStream stream2 = File.OpenRead(target);
					VerifyDigest(stream2, info.Size, info.Sha256, info.Name);
				}
			}
			progress?.Report("Checking profiles catalogue...");
			using (FileStream packed = File.OpenRead(Path.Combine(staging, "profiles_cat")))
			{
				ProfileDatabaseV8.ReadCatalog(packed);
			}
			cancellationToken.ThrowIfCancellationRequested();
			string text = Path.Combine(Root, App.Version, version);
			Directory.CreateDirectory(Path.GetDirectoryName(text));
			if (Directory.Exists(text))
			{
				if (Active()?.Path == text && VerifyUpdated())
				{
					bool flag = CleanupObsoleteVersions(text);
					progress?.Report(flag ? "v8 update already active; previous updates removed." : "v8 update active; some old files could not be deleted (will retry on a future update).");
					return true;
				}
				if (Directory.Exists(text))
				{
					Directory.Delete(text, recursive: true);
				}
			}
			File.Delete(zipPath);
			Directory.Move(staging, text);
			lock (StateLock)
			{
				WriteActiveMarker(version);
			}
			bool flag2 = CleanupObsoleteVersions(text);
			progress?.Report(flag2 ? "v8 update ready; old update directories removed. Only listed files are active." : "v8 update ready; some old files could not be deleted. Only listed files are active.");
			return true;
		}
		catch (OperationCanceledException)
		{
			throw;
		}
		catch (Exception)
		{
			return false;
		}
		finally
		{
			if (Directory.Exists(staging))
			{
				try
				{
					Directory.Delete(staging, recursive: true);
				}
				catch
				{
				}
			}
		}
	}
}
