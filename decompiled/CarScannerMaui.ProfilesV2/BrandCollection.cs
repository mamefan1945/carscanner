using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;

namespace CarScannerMaui.ProfilesV2;

public class BrandCollection : ObservableCollection<OBDReaderProfileV2>, INotifyPropertyChanged
{
	private string _Name;

	public string Name
	{
		get
		{
			return _Name;
		}
		set
		{
			_Name = value;
			OnPropertyChanged(new PropertyChangedEventArgs("Name"));
		}
	}

	public BrandCollection()
	{
	}

	public BrandCollection(IEnumerable<OBDReaderProfileV2> profiles)
		: base(profiles)
	{
	}

	public BrandCollection(List<OBDReaderProfileV2> profiles)
		: base(profiles)
	{
	}

	public BrandCollection(string name)
		: this()
	{
		Name = name;
	}

	public BrandCollection(string name, IEnumerable<OBDReaderProfileV2> profiles)
		: this(profiles)
	{
		Name = name;
	}

	public BrandCollection(string name, List<OBDReaderProfileV2> profiles)
		: this(profiles)
	{
		Name = name;
	}

	public void Sort()
	{
		this.FirstOrDefault((OBDReaderProfileV2 oBDReaderProfileV) => oBDReaderProfileV.Name == "OBD-II / EOBD");
	}
}
