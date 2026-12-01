using CarScannerMaui.Settings;

namespace CarScannerMaui;

public class LiveDataPageSettings
{
	public int ChartsVisible { get; set; }

	public int PIDId0 { get; set; }

	public int PIDId1 { get; set; }

	public int PIDId2 { get; set; }

	public int PIDId3 { get; set; }

	public int PIDId0_DoubleFormat { get; set; } = 2;

	public int PIDId1_DoubleFormat { get; set; } = 2;

	public int PIDId2_DoubleFormat { get; set; } = 2;

	public int PIDId3_DoubleFormat { get; set; } = 2;

	private LiveDataPageSettings()
	{
	}

	public static LiveDataPageSettings Load()
	{
		return new LiveDataPageSettings
		{
			ChartsVisible = SharedSettings.Current.ChartsVisible,
			PIDId0 = SharedSettings.Current.LiveDataPIDId0,
			PIDId1 = SharedSettings.Current.LiveDataPIDId1,
			PIDId2 = SharedSettings.Current.LiveDataPIDId2,
			PIDId3 = SharedSettings.Current.LiveDataPIDId3,
			PIDId0_DoubleFormat = SharedSettings.Current.LiveDataPIDId0_DoubleFormat,
			PIDId1_DoubleFormat = SharedSettings.Current.LiveDataPIDId1_DoubleFormat,
			PIDId2_DoubleFormat = SharedSettings.Current.LiveDataPIDId2_DoubleFormat,
			PIDId3_DoubleFormat = SharedSettings.Current.LiveDataPIDId3_DoubleFormat
		};
	}

	public void Save(LiveDataPageSettings ldps)
	{
		SharedSettings.Current.ChartsVisible = ldps.ChartsVisible;
		SharedSettings.Current.LiveDataPIDId0 = ldps.PIDId0;
		SharedSettings.Current.LiveDataPIDId1 = ldps.PIDId1;
		SharedSettings.Current.LiveDataPIDId2 = ldps.PIDId2;
		SharedSettings.Current.LiveDataPIDId3 = ldps.PIDId3;
		SharedSettings.Current.LiveDataPIDId0_DoubleFormat = PIDId0_DoubleFormat;
		SharedSettings.Current.LiveDataPIDId1_DoubleFormat = PIDId1_DoubleFormat;
		SharedSettings.Current.LiveDataPIDId2_DoubleFormat = PIDId2_DoubleFormat;
		SharedSettings.Current.LiveDataPIDId3_DoubleFormat = PIDId3_DoubleFormat;
	}

	public void Save()
	{
		Save(this);
	}
}
