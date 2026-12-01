using System;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using CarScannerMaui.DataRecorder;

namespace CarScannerMaui.ViewModels;

public class FileToRecordProxy : INotifyPropertyChanged
{
	private bool _IsSelected;

	private string _Size = "";

	private string _VIN = "";

	private string _CarName = "";

	private string _Device = "";

	private string _ConnectionProfile = "";

	public string NameWithSize
	{
		get
		{
			if (!string.IsNullOrEmpty(Size))
			{
				return Name + " [" + Size + "]";
			}
			return Name;
		}
	}

	public bool IsSelected
	{
		get
		{
			return _IsSelected;
		}
		set
		{
			if (_IsSelected != value)
			{
				_IsSelected = value;
				PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("IsSelected"));
			}
		}
	}

	public string Path { get; private set; }

	public string Name => System.IO.Path.GetFileNameWithoutExtension(Path);

	public string Size
	{
		get
		{
			return _Size;
		}
		set
		{
			if (!(_Size == value))
			{
				_Size = value;
				OnPropertyChanged("Size");
				OnPropertyChanged("NameWithSize");
			}
		}
	}

	public long SizeBytes { get; private set; } = -1L;

	public string VIN
	{
		get
		{
			return _VIN;
		}
		set
		{
			if (!(_VIN == value))
			{
				_VIN = value;
				OnPropertyChanged("VIN");
			}
		}
	}

	public string CarName
	{
		get
		{
			return _CarName;
		}
		set
		{
			if (!(_CarName == value))
			{
				_CarName = value;
				OnPropertyChanged("CarName");
			}
		}
	}

	public string Device
	{
		get
		{
			return _Device;
		}
		set
		{
			if (!(_Device == value))
			{
				_Device = value;
				OnPropertyChanged("Device");
			}
		}
	}

	public string ConnectionProfile
	{
		get
		{
			return _ConnectionProfile;
		}
		set
		{
			if (!(_ConnectionProfile == value))
			{
				_ConnectionProfile = value;
				OnPropertyChanged("ConnectionProfile");
			}
		}
	}

	public bool SizeLoaded { get; private set; }

	public bool MetaLoaded { get; private set; }

	public DateTime CreationTime { get; private set; } = DateTime.MinValue;

	public event PropertyChangedEventHandler PropertyChanged;

	public FileToRecordProxy(string filepath)
	{
		Path = filepath;
	}

	protected void OnPropertyChanged(string name)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
	}

	public void UpdateFilePath(string path)
	{
		Path = path;
		OnPropertyChanged("Name");
		OnPropertyChanged("NameWithSize");
	}

	public void LoadSizeAndCreationTime()
	{
		try
		{
			FileInfo fileInfo = new FileInfo(Path);
			long length = fileInfo.Length;
			CreationTime = fileInfo.CreationTime;
			SizeBytes = length;
			if (length == 0L)
			{
				Size = "0 B";
			}
			else if (length < 1024)
			{
				Size = length + " B";
			}
			else if (length < 1048576)
			{
				Size = length / 1024 + " KB";
			}
			else
			{
				double value = (double)length / 1048576.0;
				Size = Math.Round(value, 2).ToString(CultureInfo.InvariantCulture) + " MB";
			}
			SizeLoaded = true;
		}
		catch (Exception)
		{
		}
	}

	public void LoadMeta()
	{
		try
		{
			string path = Path;
			if (System.IO.Path.GetExtension(path).ToLowerInvariant() == ".brc" && BRCHelper.GetVersion(path) == BRCHelper.BRCType.V2)
			{
				try
				{
					DataRecordContainer dataRecordContainer = DataRecordContainer.LoadFromFile(path, readOnlyTitle: true, roundValues: false);
					VIN = dataRecordContainer.VIN;
					CarName = dataRecordContainer.CarName;
					Device = dataRecordContainer.Device;
					ConnectionProfile = dataRecordContainer.ConnectionProfile;
					return;
				}
				catch (Exception)
				{
					return;
				}
			}
		}
		catch (Exception)
		{
		}
	}
}
