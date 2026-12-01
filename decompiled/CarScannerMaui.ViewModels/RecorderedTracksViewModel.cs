using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Linq;
using CarScannerMaui.Common;
using CarScannerMaui.DataRecorder;
using CarScannerMaui.PlatformAdapters;
using CarScannerMaui.Settings;
using Newtonsoft.Json;

namespace CarScannerMaui.ViewModels;

public class RecorderedTracksViewModel : INotifyPropertyChanged
{
	private bool _IsSelectionMode;

	private ObservableCollection<FileToRecordProxy> _RecorderedTracks = new ObservableCollection<FileToRecordProxy>();

	public bool IsSelectionMode
	{
		get
		{
			return _IsSelectionMode;
		}
		set
		{
			if (value != _IsSelectionMode)
			{
				_IsSelectionMode = value;
				PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("IsSelectionMode"));
			}
		}
	}

	public ObservableCollection<FileToRecordProxy> RecorderedTracks => _RecorderedTracks;

	public event PropertyChangedEventHandler PropertyChanged;

	private List<FileToRecordProxy> LoadFilesFromFolder(string folder_path)
	{
		string[] files = Directory.GetFiles(folder_path);
		IEnumerable<string> enumerable = files.Where((string path) => Path.GetExtension(path).ToLowerInvariant() == ".br2");
		bool flag = false;
		foreach (string item in enumerable)
		{
			try
			{
				string destFileName = item.Substring(0, item.Length - 2) + "rc";
				File.Move(item, destFileName, overwrite: true);
				flag = true;
			}
			catch (Exception)
			{
			}
		}
		foreach (string item2 in files.Where((string path) => Path.GetExtension(path).ToLowerInvariant() == ".bc"))
		{
			try
			{
				string destFileName2 = item2.Replace(".bc", ".brc");
				File.Move(item2, destFileName2, overwrite: true);
				flag = true;
			}
			catch (Exception)
			{
			}
		}
		if (flag)
		{
			files = Directory.GetFiles(folder_path);
		}
		List<FileToRecordProxy> list = (from filepath in files.Where((string path) =>
			{
				string text = Path.GetExtension(path).ToLowerInvariant();
				return (text == ".rec" || text == ".brc") ? true : false;
			})
			where filepath != null
			select new FileToRecordProxy(filepath)).ToList();
		foreach (FileToRecordProxy item3 in list)
		{
			try
			{
				item3.LoadSizeAndCreationTime();
			}
			catch (Exception)
			{
			}
		}
		if (!SharedSettings.Current.ShowExperimental)
		{
			foreach (FileToRecordProxy item4 in list.Where((FileToRecordProxy fileToRecordProxy) => fileToRecordProxy.SizeLoaded && fileToRecordProxy.Size == "0 B").ToList())
			{
				list.Remove(item4);
			}
		}
		if (list == null)
		{
			return new List<FileToRecordProxy>(0);
		}
		return list;
	}

	public void LoadListV2()
	{
		if (OperatingSystem.IsAndroid())
		{
			try
			{
				PlatformHelper.DroidService?.FileMigrator_MigrateRecords(null);
			}
			catch (Exception)
			{
			}
		}
		if (OperatingSystem.IsIOS())
		{
			MigrateFiles_iOS();
		}
		List<FileToRecordProxy> fileToRecordProxies = new List<FileToRecordProxy>();
		List<string> list = new List<string>(3)
		{
			FileSystemHelper.LocalStoragePath,
			Path.Combine(FileSystemHelper.LocalStoragePath, "TrackRecords")
		};
		if (OperatingSystem.IsIOS())
		{
			list.Add(FileSystemHelper.LocalPublicPath);
		}
		string externalStoragePath = FileSystemHelper.ExternalStoragePath;
		if (externalStoragePath != null)
		{
			string item = Path.Combine(externalStoragePath, "records");
			list.Add(item);
		}
		foreach (string item2 in list)
		{
			try
			{
				if (Directory.Exists(item2))
				{
					List<FileToRecordProxy> list2 = LoadFilesFromFolder(item2);
					if (list2 != null && list2.Count > 0)
					{
						fileToRecordProxies.AddRange(list2);
					}
				}
			}
			catch (Exception)
			{
			}
		}
		foreach (FileToRecordProxy item3 in fileToRecordProxies.Where((FileToRecordProxy fileToRecordProxy) => fileToRecordProxy.SizeBytes == 0).ToList())
		{
			try
			{
				File.Delete(item3.Path);
			}
			catch (Exception)
			{
			}
			fileToRecordProxies.Remove(item3);
		}
		fileToRecordProxies = fileToRecordProxies.OrderByDescending((FileToRecordProxy fileToRecordProxy) => fileToRecordProxy.Name, NaturalStringComparer.Instance).ToList();
		int num = 20;
		if (fileToRecordProxies.Count < 20)
		{
			num = fileToRecordProxies.Count;
		}
		for (int num2 = 0; num2 < num; num2++)
		{
			try
			{
				fileToRecordProxies[num2].LoadMeta();
			}
			catch (Exception)
			{
			}
		}
		MainThreadHelper.InvokeOnMainThread(() =>
		{
			RecorderedTracks.Clear();
			foreach (FileToRecordProxy item4 in fileToRecordProxies)
			{
				RecorderedTracks.Add(item4);
			}
		});
	}

	public static CarScannerMaui.DataRecorder.DataRecorder LoadRecorderFromFile(string filepath, bool roundValues)
	{
		try
		{
			using FileStream stream = File.OpenRead(filepath);
			JsonSerializer jsonSerializer = new JsonSerializer();
			using StreamReader reader = new StreamReader(stream);
			using JsonTextReader reader2 = new JsonTextReader(reader);
			jsonSerializer.Culture = CultureInfo.InvariantCulture;
			CarScannerMaui.DataRecorder.DataRecorder dataRecorder = jsonSerializer.Deserialize<CarScannerMaui.DataRecorder.DataRecorder>(reader2);
			dataRecorder.Records = dataRecorder.Records.OrderBy((DataRecord dataRecord) => dataRecord.Name).ToList();
			dataRecorder.Synchronize();
			if (roundValues)
			{
				DataRecordContainer.RoundValues(dataRecorder);
			}
			return dataRecorder;
		}
		catch (Exception)
		{
			return null;
		}
	}

	private void MigrateFiles_iOS()
	{
		if (!Directory.Exists(FileSystemHelper.LocalStoragePath) || !Directory.Exists(FileSystemHelper.LocalPublicPath))
		{
			return;
		}
		string[] array = (from path in Directory.GetFiles(FileSystemHelper.LocalStoragePath)
			where Path.GetExtension(path).Equals(".brc", StringComparison.OrdinalIgnoreCase)
			select path).ToArray();
		foreach (string text in array)
		{
			try
			{
				string fileName = Path.GetFileName(text);
				string destFileName = Path.Combine(FileSystemHelper.LocalPublicPath, fileName);
				File.Move(text, destFileName, overwrite: true);
			}
			catch (Exception)
			{
			}
		}
	}
}
