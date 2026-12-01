using System;
using System.Collections.Generic;
using System.Linq;
using CarScannerMaui.Common;

namespace CarScannerMaui.Coding.DB.MQB;

internal class FPAModel
{
	private byte[] data;

	private List<FPAControl> _Controls;

	public List<FPAProfile> Profiles { get; set; }

	public List<FPAControl> Controls
	{
		get
		{
			return _Controls;
		}
		set
		{
			_Controls = value;
		}
	}

	public string Version { get; set; }

	public FPAProfile Profile1 => Profiles[0];

	public FPAProfile Profile2 => Profiles[1];

	public FPAProfile Profile3 => Profiles[2];

	public FPAProfile Profile4 => Profiles[3];

	public FPAProfile Profile5 => Profiles[4];

	public FPAProfile Profile6 => Profiles[5];

	public FPAProfile Profile7 => Profiles[6];

	public FPAProfile Profile8 => Profiles[7];

	public FPAProfile Profile9 => Profiles[8];

	public FPAProfile Profile10 => Profiles[9];

	public FPAProfile Profile11 => Profiles[10];

	public FPAProfile Profile12 => Profiles[11];

	public FPAModel(byte[] data, string version)
	{
		Version = version;
		this.data = data;
		Profiles = new List<FPAProfile>();
		for (int i = 0; i < 12; i++)
		{
			FPAProfile item = new FPAProfile(i, data);
			Profiles.Add(item);
		}
		Controls = FPAControl.GetControlsForSavingAfterRestart(data);
	}

	public byte[] GetBytes()
	{
		byte[] array = data.ToArray();
		foreach (FPAProfile profile in Profiles)
		{
			profile.ApplyToBytes(array);
		}
		for (int i = 0; i < Controls.Count; i++)
		{
			byte[] saveOnRestartBytes = Controls[i].GetSaveOnRestartBytes();
			array[722 + i * 2] = saveOnRestartBytes[0];
			array[722 + i * 2 + 1] = saveOnRestartBytes[1];
		}
		byte[] array2 = new byte[array.Length - 4];
		Array.Copy(array, array2, array2.Length);
		byte[] array3 = Crc32.Calculate(array2);
		Array.Reverse(array3);
		return array2.Concat(array3).ToArray();
	}
}
