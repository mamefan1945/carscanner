using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CarScannerMaui.PlatformAdapters;
using Microsoft.Maui.Storage;

namespace CarScannerMaui.Common;

public static class FileSystemHelper
{
	public static string LocalStoragePath => FileSystem.Current.AppDataDirectory;

	public static string LocalPublicPath
	{
		get
		{
			if (OperatingSystem.IsIOS())
			{
				return Environment.GetFolderPath(Environment.SpecialFolder.Personal);
			}
			return LocalStoragePath;
		}
	}

	public static string LocalCachePath => FileSystem.Current.CacheDirectory;

	public static string LocalStoragePathXF
	{
		get
		{
			if (OperatingSystem.IsIOS())
			{
				return Environment.GetFolderPath(Environment.SpecialFolder.Personal);
			}
			return LocalStoragePath;
		}
	}

	public static string ExternalStoragePath
	{
		get
		{
			if (OperatingSystem.IsAndroid())
			{
				string getExternalStoragePath = PlatformHelper.DroidService.GetExternalStoragePath;
				if (getExternalStoragePath != null)
				{
					if (getExternalStoragePath.EndsWith("/files") || getExternalStoragePath.EndsWith("/files/"))
					{
						return getExternalStoragePath;
					}
					return null;
				}
				return null;
			}
			return null;
		}
	}

	public static string GetLocalFilePathXF(string filename)
	{
		return Path.Combine(LocalStoragePathXF, filename);
	}

	public static bool LocalFileExists(string filename)
	{
		return File.Exists(GetLocalFilePath(filename));
	}

	public static string GetCacheFilePath(string filename)
	{
		return Path.Combine(LocalCachePath, filename);
	}

	public static string GetExternalOrLocalFilePath(string filename)
	{
		string text = ExternalStoragePath;
		if (text == null)
		{
			text = LocalStoragePath;
		}
		return Path.Combine(text, filename);
	}

	public static string GetLocalFilePath(string filename)
	{
		if (filename == null)
		{
			return LocalStoragePath;
		}
		string extension = Path.GetExtension(filename);
		if (".brc".Equals(extension, StringComparison.OrdinalIgnoreCase))
		{
			if (OperatingSystem.IsIOS())
			{
				return Path.Combine(LocalPublicPath, filename);
			}
			try
			{
				string externalStoragePath = ExternalStoragePath;
				if (externalStoragePath != null)
				{
					string text = Path.Combine(externalStoragePath, "records");
					if (!Directory.Exists(text))
					{
						try
						{
							Directory.CreateDirectory(text);
						}
						catch (Exception)
						{
							text = LocalStoragePath;
						}
					}
					return Path.Combine(text, filename);
				}
			}
			catch (Exception)
			{
			}
		}
		else if (".cbz".Equals(extension, StringComparison.OrdinalIgnoreCase))
		{
			try
			{
				string externalStoragePath2 = ExternalStoragePath;
				if (externalStoragePath2 != null)
				{
					string text2 = Path.Combine(externalStoragePath2, "backup");
					if (!Directory.Exists(text2))
					{
						Directory.CreateDirectory(text2);
					}
					return Path.Combine(text2, filename);
				}
			}
			catch (Exception)
			{
			}
		}
		return Path.Combine(LocalStoragePath, filename);
	}

	public static string[] GetLocalFiles()
	{
		return Directory.GetFiles(LocalStoragePath);
	}

	public static string[] GetLocalFolders()
	{
		return Directory.GetDirectories(LocalStoragePath);
	}

	public static string[] FindLocalFiles(string filename)
	{
		List<string> list = new List<string>(4) { LocalStoragePath, LocalStoragePathXF, LocalPublicPath }.Where((string value) => !string.IsNullOrWhiteSpace(value)).Distinct().ToList();
		List<string> list2 = new List<string>();
		foreach (string item in list)
		{
			if (Directory.Exists(item))
			{
				try
				{
					IEnumerable<string> collection = Directory.EnumerateFiles(item, filename, SearchOption.AllDirectories);
					list2.AddRange(collection);
				}
				catch (UnauthorizedAccessException)
				{
				}
				catch (DirectoryNotFoundException)
				{
				}
				catch (IOException)
				{
				}
			}
		}
		return list2.Distinct().ToArray();
	}

	public static void PrintAllFiles(string rootDirectory)
	{
		if (!Directory.Exists(rootDirectory))
		{
			return;
		}
		try
		{
			foreach (string item in Directory.EnumerateFiles(rootDirectory, "*", SearchOption.AllDirectories))
			{
				_ = item;
			}
		}
		catch (Exception)
		{
		}
	}
}
