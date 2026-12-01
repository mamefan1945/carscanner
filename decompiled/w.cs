using System;
using System.Linq;
using CarScannerMaui;
using CarScannerMaui.Common;
using CarScannerMaui.ProfilesV2;
using CarScannerMaui.Settings;
using CarScannerMaui.ViewModels;

[BabelProtect]
public static class w
{
	public static bool a()
	{
		if (SharedSettings.Current.ForceProfileUpdateScheduled && 0 == 0)
		{
			return true;
		}
		string latestVersion = SharedSettings.Current.LatestVersion;
		if (App.Version == latestVersion && 0 == 0)
		{
			return false;
		}
		return true;
	}

	public static void b()
	{
		string latestVersion = SharedSettings.Current.LatestVersion;
		if ((ae.b(App.Version, latestVersion) ? 1 : 0) != 0 || SharedSettings.Current.ForceProfileUpdateScheduled)
		{
			c();
		}
	}

	public static void c()
	{
		bool flag = false;
		try
		{
			ProfileV2Model profileV2Model = new ProfileV2Model();
			string profileUpdateAlias = SharedSettings.Current.ProfileUpdateAlias;
			if (!string.IsNullOrEmpty(profileUpdateAlias) || 1 == 0)
			{
				OBDReaderProfileV2 profileForUpdate = profileV2Model.GetProfileForUpdate(profileUpdateAlias);
				if (profileForUpdate != null && 0 == 0)
				{
					d(profileForUpdate);
				}
			}
			else
			{
				OBDReaderProfileV2 profileForUpdate2 = profileV2Model.GetProfileForUpdate(SharedSettings.Current.SelectedProfileName);
				if (profileForUpdate2 != null && 0 == 0)
				{
					SharedSettings current = SharedSettings.Current;
					string text = profileForUpdate2.Brands.FirstOrDefault();
					if (text == null || 1 == 0)
					{
						text = SharedSettings.Current.SelectedBrand;
					}
					current.SelectedBrand = text;
					while (true)
					{
						int num = af.c(64);
						int num2 = 15;
						while (true)
						{
							num2 ^= 0x47;
							while (true)
							{
								IL_00c5:
								int num3 = al.ab(74);
								while (true)
								{
									switch (num3 ^ 0x46)
									{
									case 70:
										break;
									default:
										goto IL_00c5;
									case 68:
										goto IL_00d0;
									case 69:
										goto IL_00eb;
									}
									break;
									IL_00d0:
									switch (num2)
									{
									case 72:
										break;
									default:
										goto IL_00e6;
									case 70:
										goto IL_00fb;
									case 71:
										goto end_IL_009f;
									}
									goto IL_0096;
									IL_00fb:
									switch (num)
									{
									case 59:
										goto IL_0131;
									case 60:
										goto IL_0148;
									case 61:
										goto IL_0161;
									case 62:
										goto end_IL_011a;
									}
									num2 = 0;
									break;
									IL_0161:
									SharedSettings.Current.ProfileUpdateAlias = profileForUpdate2.UpdateAliases[0];
									num = 3;
									goto IL_0096;
									IL_0148:
									SharedSettings.Current.SelectedProfileV2Name = profileForUpdate2.Name;
									num = 6;
									goto IL_0096;
									IL_0131:
									SharedSettings.Current.SelectedProfileName = "";
									num = 0;
									goto IL_0096;
									IL_00eb:
									num2 = af.c(64);
									num3 = 0;
									continue;
									IL_00e6:
									num3 = 3;
									continue;
									IL_0096:
									num ^= 0x3D;
									goto IL_00eb;
								}
								break;
							}
							continue;
							end_IL_009f:
							break;
						}
						continue;
						end_IL_011a:
						break;
					}
					d(profileForUpdate2);
				}
			}
			flag = true;
		}
		catch (Exception)
		{
		}
		finally
		{
			if (flag && 0 == 0)
			{
				SharedSettings.Current.LatestVersion = App.Version;
				SharedSettings.Current.ForceProfileUpdateScheduled = false;
			}
		}
	}

	private static void d(OBDReaderProfileV2 profile)
	{
		OBDReaderProfileV2.ImportProfilePids(profile);
		while (true)
		{
			int num = al.ab(73);
			int num2 = -6;
			while (true)
			{
				switch (num2 ^ 0x4E)
				{
				case -76:
					num ^= 0x52;
					goto default;
				default:
					num2 = al.ac(79);
					continue;
				case -78:
					switch (num)
					{
					default:
						num2 = -3;
						continue;
					case -83:
						SharedSettings.Current.DTCReadingModeV2 = profile.DTCReadingModeV2;
						num = -28;
						break;
					case -82:
						SharedSettings.Current.ForceOnlyOneProtocol = profile.ForceOnlyOneProtocol;
						num = -30;
						break;
					case -81:
						SharedSettings.Current.BrandForDTC = profile.BrandForDTC;
						num = -27;
						break;
					case -80:
						SharedSettings.Current.RequestECUInfo = profile.RequestECUInfo;
						num = -25;
						break;
					case -79:
						SharedSettings.Current.DTCClearingSequence = profile.DTCClearingSequence;
						num = -4;
						break;
					case -78:
						if (SharedSettings.Current.ToyotaJDMMode21)
						{
							num = -22;
							break;
						}
						goto IL_01a9;
					case -77:
						SharedSettings.Current.DTCClearingModeV2 = profile.DTCClearingModeV2;
						num = -29;
						break;
					case -76:
						SharedSettings.Current.ResponseMarkerLength = profile.ResponseMarkerLength;
						num = -3;
						break;
					case -75:
						SharedSettings.Current.Mode01Prefix = profile.Mode01Prefix;
						num = al.ac(83);
						break;
					case -74:
						SharedSettings.Current.DTCReadingSequence = profile.DTCReadingSequence;
						num = -31;
						break;
					case -73:
						SharedSettings.Current.ProfileHasPids = profile.ProfileHasPids;
						num = -32;
						break;
					case -72:
						{
							if (0 == 0)
							{
								SharedSettings.Current.Mode01Prefix = af.a(23103);
							}
							goto IL_01a9;
						}
						IL_01a9:
						SharedSettings.Current.SelectedProfileName = profile.Name;
						while (true)
						{
							int num3 = al.ac(82);
							while (true)
							{
								switch (num3 ^ 0x53)
								{
								case 83:
									if (string.IsNullOrEmpty(SharedSettings.Current.ProfileUpdateAlias))
									{
										num3 = 5;
										continue;
									}
									return;
								case 84:
									CustomPIDViewModel.ReloadAll();
									num3 = af.c(59);
									continue;
								case 85:
									SharedSettings.Current.SelectedProfileV2Name = profile.Name;
									num3 = 7;
									continue;
								case 86:
									if (0 == 0)
									{
										SharedSettings.Current.ProfileUpdateAlias = profile.UpdateAliases[0];
									}
									return;
								}
								break;
							}
						}
					}
					goto case -76;
				case -77:
					break;
				}
				break;
			}
		}
	}
}
