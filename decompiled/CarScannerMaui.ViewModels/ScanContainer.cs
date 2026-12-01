using System.Collections.Generic;
using System.ComponentModel;
using Newtonsoft.Json;

namespace CarScannerMaui.ViewModels;

internal class ScanContainer : List<ResultContainer>, INotifyPropertyChanged
{
	private string brand = "";

	private string model = "";

	private string year = "";

	private string otherInfo = "";

	public string Task { get; set; }

	public string Brand
	{
		get
		{
			return brand;
		}
		set
		{
			brand = value;
			OnPropertyChanged("Brand");
		}
	}

	public string Model
	{
		get
		{
			return model;
		}
		set
		{
			model = value;
			OnPropertyChanged("Model");
		}
	}

	public string Year
	{
		get
		{
			return year;
		}
		set
		{
			year = value;
			OnPropertyChanged("Year");
		}
	}

	public string OtherInfo
	{
		get
		{
			return otherInfo;
		}
		set
		{
			otherInfo = value;
			OnPropertyChanged("OtherInfo");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	private void OnPropertyChanged(string name)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
	}

	public string GetJson()
	{
		string text = JsonConvert.SerializeObject(this);
		return $"Scan task = {Task}\nBrand = {Brand}\nModel = {Model}\nYear = {Year}\nInfo = {OtherInfo}\r\n" + text;
	}
}
