using CarScannerMaui.Settings;

namespace CarScannerMaui.Coding.DB.MQB;

public class RKDSEcu
{
	public string Name { get; set; }

	public string Address { get; set; }

	public string Version { get; set; }

	public byte Type { get; set; }

	private RKDSEcu(string name, string address, string version, byte type)
	{
		Name = name;
		Address = address;
		Version = version;
		Type = type;
	}

	public static RKDSEcu[] GetECUs()
	{
		if (!SharedSettings.Current.ShowExperimental)
		{
			return new RKDSEcu[4]
			{
				new RKDSEcu("3AA907273D", "7FC000", "2B", 116),
				new RKDSEcu("3AA907273F", "7E0800", "24", 162),
				new RKDSEcu("3AA907273H", "7E0800", "2B", 116),
				new RKDSEcu("5Q0907273B", "7E0800", "22", 34)
			};
		}
		return new RKDSEcu[5]
		{
			new RKDSEcu("3AA907273D", "7FC000", "2B", 116),
			new RKDSEcu("3AA907273F", "7E0800", "24", 162),
			new RKDSEcu("3AA907273H", "7E0800", "2B", 116),
			new RKDSEcu("5Q0907273B", "7E0800", "22", 34),
			new RKDSEcu("5Q0907273F", "7E0800", "22", 34)
		};
	}
}
