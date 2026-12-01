using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using CarScannerMaui.Common;

namespace CarScannerMaui.Coding.DB.MQB;

public class RKDSGenerator : INotifyPropertyChanged
{
	private bool _IsComfortVisible;

	private bool _IsIndividualVisible;

	private int _TiresetsCount = 1;

	public ObservableCollection<RKDSTireset> Tiresets { get; private set; } = new ObservableCollection<RKDSTireset>();

	public bool IsComfortVisible
	{
		get
		{
			return _IsComfortVisible;
		}
		set
		{
			_IsComfortVisible = value;
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("IsComfortVisible"));
		}
	}

	public bool IsIndividualVisible
	{
		get
		{
			return _IsIndividualVisible;
		}
		set
		{
			_IsIndividualVisible = value;
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("IsIndividualVisible"));
		}
	}

	public RKDSTireset IndividualTireset { get; set; }

	public int TiresetsCount
	{
		get
		{
			return _TiresetsCount;
		}
		set
		{
			if (_TiresetsCount != value)
			{
				_TiresetsCount = value;
				PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("TiresetsCount"));
				while (Tiresets.Count > TiresetsCount)
				{
					Tiresets.RemoveAt(Tiresets.Count - 1);
				}
				while (Tiresets.Count < TiresetsCount)
				{
					RKDSTireset item = new RKDSTireset
					{
						Name = "#" + Tiresets.Count
					};
					Tiresets.Add(item);
				}
			}
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public RKDSGenerator()
	{
		IsIndividualVisible = false;
		RKDSTireset item = new RKDSTireset
		{
			Name = "Standard",
			FrontFull = 2.6,
			RearFull = 2.8,
			FrontPartial = 2.3,
			RearPartial = 2.3,
			FrontComfort = 25.5,
			RearComfort = 25.5
		};
		RKDSTireset item2 = new RKDSTireset
		{
			Name = "Comfort",
			FrontFull = 2.1,
			RearFull = 2.1,
			FrontPartial = 2.1,
			RearPartial = 2.1,
			FrontComfort = 25.5,
			RearComfort = 25.5
		};
		Tiresets.Add(item);
		Tiresets.Add(item2);
		_TiresetsCount = 2;
		IndividualTireset = new RKDSTireset
		{
			Name = "Individual",
			FrontFull = 25.5,
			RearFull = 25.5,
			FrontPartial = 25.5,
			RearPartial = 25.5,
			FrontComfort = 25.5,
			RearComfort = 25.5
		};
	}

	public byte[] Generate(RKDSEcu ecu)
	{
		List<RKDSTireset> list = Tiresets.ToList();
		return Generate(ecu, list.ToArray());
	}

	public byte[] Generate(RKDSEcu ecu, RKDSTireset[] tireSets)
	{
		MemoryStream memoryStream = new MemoryStream();
		memoryStream.WriteByte(ecu.Type);
		memoryStream.WriteByte(0);
		RKDSTireset rKDSTireset = new RKDSTireset
		{
			Name = "",
			FrontComfort = 25.5,
			FrontFull = 25.5,
			FrontPartial = 25.5,
			RearComfort = 25.5,
			RearFull = 25.5,
			RearPartial = 25.5
		};
		for (int i = 0; i < 10; i++)
		{
			if (i < tireSets.Length)
			{
				byte[] bytes = tireSets[i].GetBytes(ecu.Name);
				memoryStream.Write(bytes, 0, bytes.Length);
			}
			else
			{
				byte[] bytes2 = rKDSTireset.GetBytes(ecu.Name);
				memoryStream.Write(bytes2, 0, bytes2.Length);
			}
		}
		if (IsIndividualVisible)
		{
			byte[] bytes3 = IndividualTireset.GetBytes(ecu.Name);
			memoryStream.Write(bytes3, 0, bytes3.Length);
		}
		else
		{
			rKDSTireset.Name = "Individual";
			byte[] bytes4 = rKDSTireset.GetBytes(ecu.Name);
			memoryStream.Write(bytes4, 0, bytes4.Length);
		}
		for (int j = 0; j < 555; j++)
		{
			memoryStream.WriteByte(byte.MaxValue);
		}
		memoryStream.WriteByte((byte)ecu.Version[0]);
		memoryStream.WriteByte((byte)ecu.Version[1]);
		byte[] array = memoryStream.ToArray();
		byte[] second = Crc32.Calculate(array);
		return array.Concat(second).ToArray();
	}
}
