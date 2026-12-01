using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using CarScannerMaui.Common;
using CarScannerMaui.OBD2.PIDS;
using Microsoft.Maui.Graphics;

namespace CarScannerMaui.OBD2;

public class Mode6Test
{
	private bool _TestPassed;

	private static Dictionary<string, string> MonitorNames = new Dictionary<string, string>(82);

	public bool IsPro => true;

	public bool TestPassed
	{
		get
		{
			return _TestPassed;
		}
		private set
		{
			_TestPassed = value;
		}
	}

	public Color TestColor
	{
		get
		{
			if (!TestPassed)
			{
				return Colors.Red;
			}
			return Colors.Black;
		}
	}

	public string MonitorName { get; set; }

	public string TestId { get; set; }

	public double TestValue { get; set; }

	public double MinValue { get; set; }

	public double MaxValue { get; set; }

	public int ValuePosition { get; set; }

	public string Cmd { get; set; }

	public bool IsCan { get; private set; }

	public int TestType { get; private set; }

	public UnitsHelper.Units Units { get; set; }

	public string UnitsValue => UnitsHelper.GetCaption(Units);

	public void CheckTestPassed()
	{
		if (MinValue <= MaxValue)
		{
			if (TestValue >= MinValue && TestValue <= MaxValue)
			{
				TestPassed = true;
			}
			else
			{
				TestPassed = false;
			}
		}
		else if (TestValue >= MinValue)
		{
			TestPassed = true;
		}
		else
		{
			TestPassed = false;
		}
	}

	public static List<Mode6Test> DecodeFromBytes(string cmd, byte[] data, bool IsCan)
	{
		List<Mode6Test> list = new List<Mode6Test>();
		using (MemoryStream memoryStream = new MemoryStream(data))
		{
			if (IsCan)
			{
				while (memoryStream.Position + 9 <= memoryStream.Length)
				{
					Mode6Test item = DecodeCANFromStream(memoryStream, cmd);
					list.Add(item);
				}
			}
			else
			{
				while (memoryStream.Position + 6 <= memoryStream.Length)
				{
					Mode6Test item2 = DecodeSAEKWPFromStream(memoryStream, cmd);
					list.Add(item2);
				}
			}
		}
		return list;
	}

	public static Mode6Test DecodeSAEKWPFromStream(Stream stream, string cmd)
	{
		Mode6Test mode6Test = new Mode6Test();
		mode6Test.Cmd = cmd;
		mode6Test.IsCan = false;
		int num = stream.ReadByte();
		int num2 = stream.ReadByte();
		byte[] array = new byte[2];
		mode6Test.ValuePosition = (int)stream.Position;
		stream.Read(array, 0, array.Length);
		byte[] array2 = new byte[2];
		stream.Read(array2, 0, array2.Length);
		int num3 = BitHelpers.SetBit((byte)num2, 7, value: false);
		switch (num)
		{
		case 1:
			mode6Test.TestId = Translate.GetString("m6t_" + num);
			break;
		case 2:
			mode6Test.TestId = Translate.GetString("m6t_" + num);
			break;
		case 3:
			mode6Test.TestId = Translate.GetString("m6t_" + num);
			break;
		case 4:
			mode6Test.TestId = Translate.GetString("m6t_" + num);
			break;
		case 5:
			mode6Test.TestId = Translate.GetString("m6t_" + num);
			break;
		case 6:
			mode6Test.TestId = Translate.GetString("m6t_" + num);
			break;
		case 7:
			mode6Test.TestId = Translate.GetString("m6t_" + num);
			break;
		case 8:
			mode6Test.TestId = Translate.GetString("m6t_" + num);
			break;
		case 9:
			mode6Test.TestId = Translate.GetString("m6t_" + num);
			break;
		case 10:
			mode6Test.TestId = Translate.GetString("m6t_" + num);
			break;
		case 11:
			mode6Test.TestId = Translate.GetString("m6t_" + num);
			break;
		case 12:
			mode6Test.TestId = Translate.GetString("m6t_" + num);
			break;
		default:
			mode6Test.TestId = Translate.GetString("m6t_default");
			break;
		}
		mode6Test.TestId = mode6Test.TestId + Translate.GetString("m6t_MID") + cmd.Substring(2);
		mode6Test.MonitorName = mode6Test.TestId;
		mode6Test.TestId = Translate.GetString("m6t_ComponentId") + num3.ToString("X2", CultureInfo.InvariantCulture);
		if (num2 >= 128)
		{
			mode6Test.MaxValue = 0.0;
			mode6Test.MinValue = array2[0] * 256 + array2[1];
		}
		else
		{
			mode6Test.MinValue = 0.0;
			mode6Test.MaxValue = array2[0] * 256 + array2[1];
		}
		mode6Test.TestValue = array[0] * 256 + array[1];
		mode6Test.CheckTestPassed();
		return mode6Test;
	}

	public static Mode6Test DecodeCANFromStream(Stream stream, string cmd)
	{
		Mode6Test mode6Test = new Mode6Test();
		mode6Test.Cmd = cmd;
		stream.ReadByte();
		int num = stream.ReadByte();
		int num2 = stream.ReadByte();
		byte[] array = new byte[2];
		mode6Test.ValuePosition = (int)stream.Position;
		stream.Read(array, 0, array.Length);
		byte[] array2 = new byte[2];
		stream.Read(array2, 0, array2.Length);
		byte[] array3 = new byte[2];
		stream.Read(array3, 0, array3.Length);
		mode6Test.IsCan = true;
		mode6Test.TestType = num2;
		mode6Test.MonitorName = GetMonitorNameFromCommand(cmd);
		switch (num)
		{
		case 1:
			mode6Test.TestId = Translate.GetString("m6t_" + num);
			break;
		case 2:
			mode6Test.TestId = Translate.GetString("m6t_" + num);
			break;
		case 3:
			mode6Test.TestId = Translate.GetString("m6t_" + num);
			break;
		case 4:
			mode6Test.TestId = Translate.GetString("m6t_" + num);
			break;
		case 5:
			mode6Test.TestId = Translate.GetString("m6t_" + num);
			break;
		case 6:
			mode6Test.TestId = Translate.GetString("m6t_" + num);
			break;
		case 7:
			mode6Test.TestId = Translate.GetString("m6t_" + num);
			break;
		case 8:
			mode6Test.TestId = Translate.GetString("m6t_" + num);
			break;
		case 9:
			mode6Test.TestId = Translate.GetString("m6t_" + num);
			break;
		case 10:
			mode6Test.TestId = Translate.GetString("m6t_" + num);
			break;
		case 11:
			mode6Test.TestId = Translate.GetString("m6t_" + num);
			break;
		case 12:
			mode6Test.TestId = Translate.GetString("m6t_" + num);
			break;
		default:
			mode6Test.TestId = Translate.GetString("m6t_default");
			break;
		}
		mode6Test.TestId = mode6Test.TestId + Translate.GetString("m6t_TID") + num.ToString("X2", CultureInfo.InvariantCulture);
		if (num2 < 128)
		{
			mode6Test.TestValue = array[0] * 256 + array[1];
			mode6Test.MinValue = array2[0] * 256 + array2[1];
			mode6Test.MaxValue = array3[0] * 256 + array3[1];
			switch (num2)
			{
			case 1:
				mode6Test.Units = UnitsHelper.Units.None;
				break;
			case 2:
				mode6Test.Units = UnitsHelper.Units.None;
				mode6Test.TestValue /= 10.0;
				mode6Test.MinValue /= 10.0;
				mode6Test.MaxValue /= 10.0;
				break;
			case 3:
				mode6Test.Units = UnitsHelper.Units.None;
				mode6Test.TestValue /= 100.0;
				mode6Test.MinValue /= 100.0;
				mode6Test.MaxValue /= 100.0;
				break;
			case 4:
				mode6Test.Units = UnitsHelper.Units.None;
				mode6Test.TestValue /= 1000.0;
				mode6Test.MinValue /= 1000.0;
				mode6Test.MaxValue /= 1000.0;
				break;
			case 5:
			{
				mode6Test.Units = UnitsHelper.Units.None;
				double max51 = 1.999;
				mode6Test.TestValue = Calculate(mode6Test.TestValue, max51);
				mode6Test.MinValue = Calculate(mode6Test.MinValue, max51);
				mode6Test.MaxValue = Calculate(mode6Test.MaxValue, max51);
				break;
			}
			case 6:
			{
				mode6Test.Units = UnitsHelper.Units.None;
				double max50 = 19.988;
				mode6Test.TestValue = Calculate(mode6Test.TestValue, max50);
				mode6Test.MinValue = Calculate(mode6Test.MinValue, max50);
				mode6Test.MaxValue = Calculate(mode6Test.MaxValue, max50);
				break;
			}
			case 7:
			{
				mode6Test.Units = UnitsHelper.Units.rpm;
				double max49 = 16383.75;
				mode6Test.TestValue = Calculate(mode6Test.TestValue, max49);
				mode6Test.MinValue = Calculate(mode6Test.MinValue, max49);
				mode6Test.MaxValue = Calculate(mode6Test.MaxValue, max49);
				break;
			}
			case 8:
			{
				mode6Test.Units = UnitsHelper.Units.kmh;
				double max48 = 655.35;
				mode6Test.TestValue = Calculate(mode6Test.TestValue, max48);
				mode6Test.MinValue = Calculate(mode6Test.MinValue, max48);
				mode6Test.MaxValue = Calculate(mode6Test.MaxValue, max48);
				break;
			}
			case 9:
				mode6Test.Units = UnitsHelper.Units.kmh;
				break;
			case 10:
			{
				mode6Test.Units = UnitsHelper.Units.volts;
				double max47 = 7.995;
				mode6Test.TestValue = Calculate(mode6Test.TestValue, max47);
				mode6Test.MinValue = Calculate(mode6Test.MinValue, max47);
				mode6Test.MaxValue = Calculate(mode6Test.MaxValue, max47);
				break;
			}
			case 11:
			{
				mode6Test.Units = UnitsHelper.Units.volts;
				double max46 = 65.535;
				mode6Test.TestValue = Calculate(mode6Test.TestValue, max46);
				mode6Test.MinValue = Calculate(mode6Test.MinValue, max46);
				mode6Test.MaxValue = Calculate(mode6Test.MaxValue, max46);
				break;
			}
			case 12:
			{
				mode6Test.Units = UnitsHelper.Units.volts;
				double max45 = 655.35;
				mode6Test.TestValue = Calculate(mode6Test.TestValue, max45);
				mode6Test.MinValue = Calculate(mode6Test.MinValue, max45);
				mode6Test.MaxValue = Calculate(mode6Test.MaxValue, max45);
				break;
			}
			case 13:
			{
				mode6Test.Units = UnitsHelper.Units.mA;
				double max44 = 255.996;
				mode6Test.TestValue = Calculate(mode6Test.TestValue, max44);
				mode6Test.MinValue = Calculate(mode6Test.MinValue, max44);
				mode6Test.MaxValue = Calculate(mode6Test.MaxValue, max44);
				break;
			}
			case 14:
			{
				mode6Test.Units = UnitsHelper.Units.mA;
				double max43 = 65535.0;
				mode6Test.TestValue = Calculate(mode6Test.TestValue, max43);
				mode6Test.MinValue = Calculate(mode6Test.MinValue, max43);
				mode6Test.MaxValue = Calculate(mode6Test.MaxValue, max43);
				break;
			}
			case 15:
			{
				mode6Test.Units = UnitsHelper.Units.mA;
				double max42 = 655350.0;
				mode6Test.TestValue = Calculate(mode6Test.TestValue, max42);
				mode6Test.MinValue = Calculate(mode6Test.MinValue, max42);
				mode6Test.MaxValue = Calculate(mode6Test.MaxValue, max42);
				break;
			}
			case 16:
			{
				mode6Test.Units = UnitsHelper.Units.seconds;
				double max41 = 65.535;
				mode6Test.TestValue = Calculate(mode6Test.TestValue, max41);
				mode6Test.MinValue = Calculate(mode6Test.MinValue, max41);
				mode6Test.MaxValue = Calculate(mode6Test.MaxValue, max41);
				break;
			}
			case 17:
			{
				mode6Test.Units = UnitsHelper.Units.seconds;
				double max40 = 6553.5;
				mode6Test.TestValue = Calculate(mode6Test.TestValue, max40);
				mode6Test.MinValue = Calculate(mode6Test.MinValue, max40);
				mode6Test.MaxValue = Calculate(mode6Test.MaxValue, max40);
				break;
			}
			case 18:
			{
				mode6Test.Units = UnitsHelper.Units.seconds;
				double max39 = 65.535;
				mode6Test.TestValue = Calculate(mode6Test.TestValue, max39);
				mode6Test.MinValue = Calculate(mode6Test.MinValue, max39);
				mode6Test.MaxValue = Calculate(mode6Test.MaxValue, max39);
				break;
			}
			case 19:
			{
				mode6Test.Units = UnitsHelper.Units.Ohm;
				double max38 = 65.535;
				mode6Test.TestValue = Calculate(mode6Test.TestValue, max38);
				mode6Test.MinValue = Calculate(mode6Test.MinValue, max38);
				mode6Test.MaxValue = Calculate(mode6Test.MaxValue, max38);
				break;
			}
			case 20:
			{
				mode6Test.Units = UnitsHelper.Units.kOhm;
				double max37 = 65.535;
				mode6Test.TestValue = Calculate(mode6Test.TestValue, max37);
				mode6Test.MinValue = Calculate(mode6Test.MinValue, max37);
				mode6Test.MaxValue = Calculate(mode6Test.MaxValue, max37);
				break;
			}
			case 21:
			{
				mode6Test.Units = UnitsHelper.Units.MOhm;
				double max36 = 65.535;
				mode6Test.TestValue = Calculate(mode6Test.TestValue, max36);
				mode6Test.MinValue = Calculate(mode6Test.MinValue, max36);
				mode6Test.MaxValue = Calculate(mode6Test.MaxValue, max36);
				break;
			}
			case 22:
			{
				mode6Test.Units = UnitsHelper.Units.celicium;
				double max35 = 6553.5;
				double min35 = -40.0;
				mode6Test.TestValue = Calculate(mode6Test.TestValue, max35, min35);
				mode6Test.MinValue = Calculate(mode6Test.MinValue, max35, min35);
				mode6Test.MaxValue = Calculate(mode6Test.MaxValue, max35, min35);
				break;
			}
			case 23:
			{
				mode6Test.Units = UnitsHelper.Units.kPa;
				double max34 = 655.35;
				double min34 = 0.0;
				mode6Test.TestValue = Calculate(mode6Test.TestValue, max34, min34);
				mode6Test.MinValue = Calculate(mode6Test.MinValue, max34, min34);
				mode6Test.MaxValue = Calculate(mode6Test.MaxValue, max34, min34);
				break;
			}
			case 24:
			{
				mode6Test.Units = UnitsHelper.Units.kPa;
				double max33 = 766.7595;
				double min33 = 0.0;
				mode6Test.TestValue = Calculate(mode6Test.TestValue, max33, min33);
				mode6Test.MinValue = Calculate(mode6Test.MinValue, max33, min33);
				mode6Test.MaxValue = Calculate(mode6Test.MaxValue, max33, min33);
				break;
			}
			case 25:
			{
				mode6Test.Units = UnitsHelper.Units.kPa;
				double max32 = 5177.265;
				double min32 = 0.0;
				mode6Test.TestValue = Calculate(mode6Test.TestValue, max32, min32);
				mode6Test.MinValue = Calculate(mode6Test.MinValue, max32, min32);
				mode6Test.MaxValue = Calculate(mode6Test.MaxValue, max32, min32);
				break;
			}
			case 26:
			{
				mode6Test.Units = UnitsHelper.Units.kPa;
				double max31 = 65535.0;
				double min31 = 0.0;
				mode6Test.TestValue = Calculate(mode6Test.TestValue, max31, min31);
				mode6Test.MinValue = Calculate(mode6Test.MinValue, max31, min31);
				mode6Test.MaxValue = Calculate(mode6Test.MaxValue, max31, min31);
				break;
			}
			case 27:
			{
				mode6Test.Units = UnitsHelper.Units.kPa;
				double max30 = 655350.0;
				double min30 = 0.0;
				mode6Test.TestValue = Calculate(mode6Test.TestValue, max30, min30);
				mode6Test.MinValue = Calculate(mode6Test.MinValue, max30, min30);
				mode6Test.MaxValue = Calculate(mode6Test.MaxValue, max30, min30);
				break;
			}
			case 28:
			{
				mode6Test.Units = UnitsHelper.Units.grads;
				double max29 = 655.35;
				double min29 = 0.0;
				mode6Test.TestValue = Calculate(mode6Test.TestValue, max29, min29);
				mode6Test.MinValue = Calculate(mode6Test.MinValue, max29, min29);
				mode6Test.MaxValue = Calculate(mode6Test.MaxValue, max29, min29);
				break;
			}
			case 29:
			{
				mode6Test.Units = UnitsHelper.Units.grads;
				double max28 = 32767.5;
				double min28 = 0.0;
				mode6Test.TestValue = Calculate(mode6Test.TestValue, max28, min28);
				mode6Test.MinValue = Calculate(mode6Test.MinValue, max28, min28);
				mode6Test.MaxValue = Calculate(mode6Test.MaxValue, max28, min28);
				break;
			}
			case 30:
			{
				mode6Test.Units = UnitsHelper.Units.None;
				double max27 = 1.999;
				double min27 = 0.0;
				mode6Test.TestValue = Calculate(mode6Test.TestValue, max27, min27);
				mode6Test.MinValue = Calculate(mode6Test.MinValue, max27, min27);
				mode6Test.MaxValue = Calculate(mode6Test.MaxValue, max27, min27);
				break;
			}
			case 31:
			{
				mode6Test.Units = UnitsHelper.Units.None;
				double max26 = 32767.75;
				double min26 = 0.0;
				mode6Test.TestValue = Calculate(mode6Test.TestValue, max26, min26);
				mode6Test.MinValue = Calculate(mode6Test.MinValue, max26, min26);
				mode6Test.MaxValue = Calculate(mode6Test.MaxValue, max26, min26);
				break;
			}
			case 32:
			{
				mode6Test.Units = UnitsHelper.Units.None;
				double max25 = 255.993;
				double min25 = 0.0;
				mode6Test.TestValue = Calculate(mode6Test.TestValue, max25, min25);
				mode6Test.MinValue = Calculate(mode6Test.MinValue, max25, min25);
				mode6Test.MaxValue = Calculate(mode6Test.MaxValue, max25, min25);
				break;
			}
			case 33:
			{
				mode6Test.Units = UnitsHelper.Units.Hz;
				double max24 = 65.535;
				double min24 = 0.0;
				mode6Test.TestValue = Calculate(mode6Test.TestValue, max24, min24);
				mode6Test.MinValue = Calculate(mode6Test.MinValue, max24, min24);
				mode6Test.MaxValue = Calculate(mode6Test.MaxValue, max24, min24);
				break;
			}
			case 34:
			{
				mode6Test.Units = UnitsHelper.Units.Hz;
				double max23 = 65535.0;
				double min23 = 0.0;
				mode6Test.TestValue = Calculate(mode6Test.TestValue, max23, min23);
				mode6Test.MinValue = Calculate(mode6Test.MinValue, max23, min23);
				mode6Test.MaxValue = Calculate(mode6Test.MaxValue, max23, min23);
				break;
			}
			case 35:
			{
				mode6Test.Units = UnitsHelper.Units.MHz;
				double max22 = 65.535;
				double min22 = 0.0;
				mode6Test.TestValue = Calculate(mode6Test.TestValue, max22, min22);
				mode6Test.MinValue = Calculate(mode6Test.MinValue, max22, min22);
				mode6Test.MaxValue = Calculate(mode6Test.MaxValue, max22, min22);
				break;
			}
			case 36:
			{
				mode6Test.Units = UnitsHelper.Units.None;
				double max21 = 65535.0;
				double min21 = 0.0;
				mode6Test.TestValue = Calculate(mode6Test.TestValue, max21, min21);
				mode6Test.MinValue = Calculate(mode6Test.MinValue, max21, min21);
				mode6Test.MaxValue = Calculate(mode6Test.MaxValue, max21, min21);
				break;
			}
			case 37:
			{
				mode6Test.Units = UnitsHelper.Units.km;
				double max20 = 65535.0;
				double min20 = 0.0;
				mode6Test.TestValue = Calculate(mode6Test.TestValue, max20, min20);
				mode6Test.MinValue = Calculate(mode6Test.MinValue, max20, min20);
				mode6Test.MaxValue = Calculate(mode6Test.MaxValue, max20, min20);
				break;
			}
			case 38:
			{
				mode6Test.Units = UnitsHelper.Units.Vms;
				double max19 = 6.5535;
				double min19 = 0.0;
				mode6Test.TestValue = Calculate(mode6Test.TestValue, max19, min19);
				mode6Test.MinValue = Calculate(mode6Test.MinValue, max19, min19);
				mode6Test.MaxValue = Calculate(mode6Test.MaxValue, max19, min19);
				break;
			}
			case 39:
			{
				mode6Test.Units = UnitsHelper.Units.grams_sec;
				double max18 = 655.35;
				double min18 = 0.0;
				mode6Test.TestValue = Calculate(mode6Test.TestValue, max18, min18);
				mode6Test.MinValue = Calculate(mode6Test.MinValue, max18, min18);
				mode6Test.MaxValue = Calculate(mode6Test.MaxValue, max18, min18);
				break;
			}
			case 40:
			{
				mode6Test.Units = UnitsHelper.Units.grams_sec;
				double max17 = 65535.0;
				double min17 = 0.0;
				mode6Test.TestValue = Calculate(mode6Test.TestValue, max17, min17);
				mode6Test.MinValue = Calculate(mode6Test.MinValue, max17, min17);
				mode6Test.MaxValue = Calculate(mode6Test.MaxValue, max17, min17);
				break;
			}
			case 41:
			{
				mode6Test.Units = UnitsHelper.Units.Pa_sec;
				double max16 = 16384.0;
				double min16 = 0.0;
				mode6Test.TestValue = Calculate(mode6Test.TestValue, max16, min16);
				mode6Test.MinValue = Calculate(mode6Test.MinValue, max16, min16);
				mode6Test.MaxValue = Calculate(mode6Test.MaxValue, max16, min16);
				break;
			}
			case 42:
			{
				mode6Test.Units = UnitsHelper.Units.kg_h;
				double max15 = 65.535;
				double min15 = 0.0;
				mode6Test.TestValue = Calculate(mode6Test.TestValue, max15, min15);
				mode6Test.MinValue = Calculate(mode6Test.MinValue, max15, min15);
				mode6Test.MaxValue = Calculate(mode6Test.MaxValue, max15, min15);
				break;
			}
			case 43:
			{
				mode6Test.Units = UnitsHelper.Units.None;
				double max14 = 65535.0;
				double min14 = 0.0;
				mode6Test.TestValue = Calculate(mode6Test.TestValue, max14, min14);
				mode6Test.MinValue = Calculate(mode6Test.MinValue, max14, min14);
				mode6Test.MaxValue = Calculate(mode6Test.MaxValue, max14, min14);
				break;
			}
			case 44:
			{
				mode6Test.Units = UnitsHelper.Units.g_cyl;
				double max13 = 655.35;
				double min13 = 0.0;
				mode6Test.TestValue = Calculate(mode6Test.TestValue, max13, min13);
				mode6Test.MinValue = Calculate(mode6Test.MinValue, max13, min13);
				mode6Test.MaxValue = Calculate(mode6Test.MaxValue, max13, min13);
				break;
			}
			case 45:
			{
				mode6Test.Units = UnitsHelper.Units.g_stroke;
				double max12 = 655.35;
				double min12 = 0.0;
				mode6Test.TestValue = Calculate(mode6Test.TestValue, max12, min12);
				mode6Test.MinValue = Calculate(mode6Test.MinValue, max12, min12);
				mode6Test.MaxValue = Calculate(mode6Test.MaxValue, max12, min12);
				break;
			}
			case 46:
				mode6Test.Units = UnitsHelper.Units.None;
				break;
			case 47:
			{
				mode6Test.Units = UnitsHelper.Units.percent;
				double max11 = 655.35;
				double min11 = 0.0;
				mode6Test.TestValue = Calculate(mode6Test.TestValue, max11, min11);
				mode6Test.MinValue = Calculate(mode6Test.MinValue, max11, min11);
				mode6Test.MaxValue = Calculate(mode6Test.MaxValue, max11, min11);
				break;
			}
			case 48:
			{
				mode6Test.Units = UnitsHelper.Units.percent;
				double max10 = 100.00641;
				double min10 = 0.0;
				mode6Test.TestValue = Calculate(mode6Test.TestValue, max10, min10);
				mode6Test.MinValue = Calculate(mode6Test.MinValue, max10, min10);
				mode6Test.MaxValue = Calculate(mode6Test.MaxValue, max10, min10);
				break;
			}
			case 49:
			{
				mode6Test.Units = UnitsHelper.Units.liters;
				double max9 = 65.535;
				double min9 = 0.0;
				mode6Test.TestValue = Calculate(mode6Test.TestValue, max9, min9);
				mode6Test.MinValue = Calculate(mode6Test.MinValue, max9, min9);
				mode6Test.MaxValue = Calculate(mode6Test.MaxValue, max9, min9);
				break;
			}
			case 50:
			{
				mode6Test.Units = UnitsHelper.Units.mm;
				double max8 = 50.77;
				double min8 = 0.0;
				mode6Test.TestValue = Calculate(mode6Test.TestValue, max8, min8);
				mode6Test.MinValue = Calculate(mode6Test.MinValue, max8, min8);
				mode6Test.MaxValue = Calculate(mode6Test.MaxValue, max8, min8);
				break;
			}
			case 51:
			{
				mode6Test.Units = UnitsHelper.Units.None;
				double max7 = 16.0;
				double min7 = 0.0;
				mode6Test.TestValue = Calculate(mode6Test.TestValue, max7, min7);
				mode6Test.MinValue = Calculate(mode6Test.MinValue, max7, min7);
				mode6Test.MaxValue = Calculate(mode6Test.MaxValue, max7, min7);
				break;
			}
			case 52:
			{
				mode6Test.Units = UnitsHelper.Units.minutes;
				double max6 = 65535.0;
				double min6 = 0.0;
				mode6Test.TestValue = Calculate(mode6Test.TestValue, max6, min6);
				mode6Test.MinValue = Calculate(mode6Test.MinValue, max6, min6);
				mode6Test.MaxValue = Calculate(mode6Test.MaxValue, max6, min6);
				break;
			}
			case 53:
			{
				mode6Test.Units = UnitsHelper.Units.seconds;
				double max5 = 655.35;
				double min5 = 0.0;
				mode6Test.TestValue = Calculate(mode6Test.TestValue, max5, min5);
				mode6Test.MinValue = Calculate(mode6Test.MinValue, max5, min5);
				mode6Test.MaxValue = Calculate(mode6Test.MaxValue, max5, min5);
				break;
			}
			case 54:
			{
				mode6Test.Units = UnitsHelper.Units.gramms;
				double max4 = 655.35;
				double min4 = 0.0;
				mode6Test.TestValue = Calculate(mode6Test.TestValue, max4, min4);
				mode6Test.MinValue = Calculate(mode6Test.MinValue, max4, min4);
				mode6Test.MaxValue = Calculate(mode6Test.MaxValue, max4, min4);
				break;
			}
			case 55:
			{
				mode6Test.Units = UnitsHelper.Units.gramms;
				double max3 = 6553.5;
				double min3 = 0.0;
				mode6Test.TestValue = Calculate(mode6Test.TestValue, max3, min3);
				mode6Test.MinValue = Calculate(mode6Test.MinValue, max3, min3);
				mode6Test.MaxValue = Calculate(mode6Test.MaxValue, max3, min3);
				break;
			}
			case 56:
			{
				mode6Test.Units = UnitsHelper.Units.gramms;
				double max2 = 65535.0;
				double min2 = 0.0;
				mode6Test.TestValue = Calculate(mode6Test.TestValue, max2, min2);
				mode6Test.MinValue = Calculate(mode6Test.MinValue, max2, min2);
				mode6Test.MaxValue = Calculate(mode6Test.MaxValue, max2, min2);
				break;
			}
			case 57:
			{
				mode6Test.Units = UnitsHelper.Units.percent;
				double max = 327.67;
				double min = 0.0;
				mode6Test.TestValue = Calculate(mode6Test.TestValue, max, min);
				mode6Test.MinValue = Calculate(mode6Test.MinValue, max, min);
				mode6Test.MaxValue = Calculate(mode6Test.MaxValue, max, min);
				break;
			}
			default:
				mode6Test.Units = UnitsHelper.Units.None;
				break;
			}
		}
		else
		{
			mode6Test.TestValue = BytesToShort(array);
			mode6Test.MinValue = BytesToShort(array2);
			mode6Test.MaxValue = BytesToShort(array3);
			switch (num2)
			{
			case 129:
				mode6Test.Units = UnitsHelper.Units.None;
				break;
			case 130:
				mode6Test.Units = UnitsHelper.Units.None;
				FixSigned(mode6Test, 0.1);
				break;
			case 131:
				mode6Test.Units = UnitsHelper.Units.None;
				FixSigned(mode6Test, 0.01);
				break;
			case 132:
				mode6Test.Units = UnitsHelper.Units.None;
				FixSigned(mode6Test, 0.001);
				break;
			case 133:
				mode6Test.Units = UnitsHelper.Units.None;
				FixSigned(mode6Test, 3.05E-05);
				break;
			case 134:
				mode6Test.Units = UnitsHelper.Units.None;
				FixSigned(mode6Test, 0.000305);
				break;
			case 138:
				mode6Test.Units = UnitsHelper.Units.volts;
				FixSigned(mode6Test, 122.0);
				break;
			case 139:
				mode6Test.Units = UnitsHelper.Units.volts;
				FixSigned(mode6Test, 0.001);
				break;
			case 140:
				mode6Test.Units = UnitsHelper.Units.volts;
				FixSigned(mode6Test, 0.01);
				break;
			case 141:
				mode6Test.Units = UnitsHelper.Units.mA;
				FixSigned(mode6Test, 1.0 / 256.0);
				break;
			case 142:
				mode6Test.Units = UnitsHelper.Units.mA;
				FixSigned(mode6Test, 1E-06);
				break;
			case 144:
				mode6Test.Units = UnitsHelper.Units.ms;
				break;
			case 150:
				mode6Test.Units = UnitsHelper.Units.celicium;
				FixSigned(mode6Test, 0.1);
				break;
			case 156:
				mode6Test.Units = UnitsHelper.Units.grads;
				FixSigned(mode6Test, 0.01);
				break;
			case 157:
				mode6Test.Units = UnitsHelper.Units.grads;
				FixSigned(mode6Test, 0.5);
				break;
			case 168:
				mode6Test.Units = UnitsHelper.Units.grams_sec;
				break;
			case 169:
				mode6Test.Units = UnitsHelper.Units.Pa_sec;
				FixSigned(mode6Test, 0.25);
				break;
			case 175:
				mode6Test.Units = UnitsHelper.Units.percent;
				FixSigned(mode6Test, 0.01);
				break;
			case 176:
				mode6Test.Units = UnitsHelper.Units.percent;
				FixSigned(mode6Test, 0.003052);
				break;
			case 177:
				mode6Test.Units = UnitsHelper.Units.mV_sec;
				FixSigned(mode6Test, 2.0);
				break;
			case 253:
				mode6Test.Units = UnitsHelper.Units.kPa;
				FixSigned(mode6Test, 0.001);
				break;
			case 254:
				mode6Test.Units = UnitsHelper.Units.Pa;
				FixSigned(mode6Test, 0.25);
				break;
			default:
				mode6Test.Units = UnitsHelper.Units.None;
				break;
			}
		}
		mode6Test.CheckTestPassed();
		return mode6Test;
	}

	private static double Calculate(double value, double max)
	{
		return value * max / 65535.0;
	}

	private static void FixSigned(Mode6Test m6t, double scale)
	{
		m6t.TestValue *= scale;
		m6t.MinValue *= scale;
		m6t.MaxValue *= scale;
	}

	private static double Calculate(double value, double max, double min)
	{
		double num = Math.Abs(min) + Math.Abs(max);
		return value * num / 65535.0;
	}

	private static void FillDictionary()
	{
		MonitorNames.Add("01", Translate.GetString("m6t_dict_01"));
		MonitorNames.Add("02", Translate.GetString("m6t_dict_02"));
		MonitorNames.Add("03", Translate.GetString("m6t_dict_03"));
		MonitorNames.Add("04", Translate.GetString("m6t_dict_04"));
		MonitorNames.Add("05", Translate.GetString("m6t_dict_05"));
		MonitorNames.Add("06", Translate.GetString("m6t_dict_06"));
		MonitorNames.Add("07", Translate.GetString("m6t_dict_07"));
		MonitorNames.Add("08", Translate.GetString("m6t_dict_08"));
		MonitorNames.Add("09", Translate.GetString("m6t_dict_09"));
		MonitorNames.Add("0A", Translate.GetString("m6t_dict_0A"));
		MonitorNames.Add("0B", Translate.GetString("m6t_dict_0B"));
		MonitorNames.Add("0C", Translate.GetString("m6t_dict_0C"));
		MonitorNames.Add("0D", Translate.GetString("m6t_dict_0D"));
		MonitorNames.Add("0E", Translate.GetString("m6t_dict_0E"));
		MonitorNames.Add("0F", Translate.GetString("m6t_dict_0F"));
		MonitorNames.Add("10", Translate.GetString("m6t_dict_10"));
		MonitorNames.Add("21", Translate.GetString("m6t_dict_21"));
		MonitorNames.Add("22", Translate.GetString("m6t_dict_22"));
		MonitorNames.Add("23", Translate.GetString("m6t_dict_23"));
		MonitorNames.Add("24", Translate.GetString("m6t_dict_24"));
		MonitorNames.Add("31", Translate.GetString("m6t_dict_31"));
		MonitorNames.Add("32", Translate.GetString("m6t_dict_32"));
		MonitorNames.Add("33", Translate.GetString("m6t_dict_33"));
		MonitorNames.Add("34", Translate.GetString("m6t_dict_34"));
		MonitorNames.Add("35", Translate.GetString("m6t_dict_35"));
		MonitorNames.Add("36", Translate.GetString("m6t_dict_36"));
		MonitorNames.Add("37", Translate.GetString("m6t_dict_37"));
		MonitorNames.Add("38", Translate.GetString("m6t_dict_38"));
		MonitorNames.Add("39", Translate.GetString("m6t_dict_39"));
		MonitorNames.Add("3A", Translate.GetString("m6t_dict_3A"));
		MonitorNames.Add("3B", Translate.GetString("m6t_dict_3B"));
		MonitorNames.Add("3C", Translate.GetString("m6t_dict_3C"));
		MonitorNames.Add("3D", Translate.GetString("m6t_dict_3D"));
		MonitorNames.Add("41", Translate.GetString("m6t_dict_41"));
		MonitorNames.Add("42", Translate.GetString("m6t_dict_42"));
		MonitorNames.Add("43", Translate.GetString("m6t_dict_43"));
		MonitorNames.Add("44", Translate.GetString("m6t_dict_44"));
		MonitorNames.Add("45", Translate.GetString("m6t_dict_45"));
		MonitorNames.Add("46", Translate.GetString("m6t_dict_46"));
		MonitorNames.Add("47", Translate.GetString("m6t_dict_47"));
		MonitorNames.Add("48", Translate.GetString("m6t_dict_48"));
		MonitorNames.Add("49", Translate.GetString("m6t_dict_49"));
		MonitorNames.Add("4A", Translate.GetString("m6t_dict_4A"));
		MonitorNames.Add("4B", Translate.GetString("m6t_dict_4B"));
		MonitorNames.Add("4C", Translate.GetString("m6t_dict_4C"));
		MonitorNames.Add("4D", Translate.GetString("m6t_dict_4D"));
		MonitorNames.Add("4E", Translate.GetString("m6t_dict_4E"));
		MonitorNames.Add("4F", Translate.GetString("m6t_dict_4F"));
		MonitorNames.Add("50", Translate.GetString("m6t_dict_50"));
		MonitorNames.Add("61", Translate.GetString("m6t_dict_61"));
		MonitorNames.Add("62", Translate.GetString("m6t_dict_62"));
		MonitorNames.Add("63", Translate.GetString("m6t_dict_63"));
		MonitorNames.Add("64", Translate.GetString("m6t_dict_64"));
		MonitorNames.Add("71", Translate.GetString("m6t_dict_71"));
		MonitorNames.Add("72", Translate.GetString("m6t_dict_72"));
		MonitorNames.Add("73", Translate.GetString("m6t_dict_73"));
		MonitorNames.Add("74", Translate.GetString("m6t_dict_74"));
		MonitorNames.Add("81", Translate.GetString("m6t_dict_81"));
		MonitorNames.Add("82", Translate.GetString("m6t_dict_82"));
		MonitorNames.Add("83", Translate.GetString("m6t_dict_83"));
		MonitorNames.Add("84", Translate.GetString("m6t_dict_84"));
		MonitorNames.Add("85", Translate.GetString("m6t_dict_85"));
		MonitorNames.Add("86", Translate.GetString("m6t_dict_86"));
		MonitorNames.Add("90", Translate.GetString("m6t_dict_90"));
		MonitorNames.Add("91", Translate.GetString("m6t_dict_91"));
		MonitorNames.Add("98", Translate.GetString("m6t_dict_98"));
		MonitorNames.Add("99", Translate.GetString("m6t_dict_99"));
		MonitorNames.Add("A1", Translate.GetString("m6t_dict_A1"));
		MonitorNames.Add("A2", Translate.GetString("m6t_dict_A2"));
		MonitorNames.Add("A3", Translate.GetString("m6t_dict_A3"));
		MonitorNames.Add("A4", Translate.GetString("m6t_dict_A4"));
		MonitorNames.Add("A5", Translate.GetString("m6t_dict_A5"));
		MonitorNames.Add("A6", Translate.GetString("m6t_dict_A6"));
		MonitorNames.Add("A7", Translate.GetString("m6t_dict_A7"));
		MonitorNames.Add("A8", Translate.GetString("m6t_dict_A8"));
		MonitorNames.Add("A9", Translate.GetString("m6t_dict_A9"));
		MonitorNames.Add("AA", Translate.GetString("m6t_dict_AA"));
		MonitorNames.Add("AB", Translate.GetString("m6t_dict_AB"));
		MonitorNames.Add("AC", Translate.GetString("m6t_dict_AC"));
		MonitorNames.Add("AD", Translate.GetString("m6t_dict_AD"));
		MonitorNames.Add("B0", Translate.GetString("m6t_dict_B0"));
		MonitorNames.Add("B1", Translate.GetString("m6t_dict_B1"));
	}

	private static short BytesToShort(byte[] bytes)
	{
		return (short)(bytes[0] * 256 + bytes[1]);
	}

	private static string GetMonitorNameFromCommand(string cmd)
	{
		if (MonitorNames.Count == 0)
		{
			FillDictionary();
		}
		string text = cmd.Substring(2);
		if (MonitorNames.ContainsKey(text))
		{
			return MonitorNames[text] + " - MID$" + text;
		}
		return "Manufacture defined monitor ID - $" + text;
	}

	public static CustomPID CreateCustomPidFromMode6Test(Mode6Test m6t)
	{
		CustomPID customPID = new CustomPID(m6t.MonitorName, m6t.MonitorName, m6t.Cmd, "", "", m6t.Units, m6t.MinValue, m6t.MaxValue, "", "", IsAction: false, Roles.None, CustomPIDType.Formula, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false);
		string letterFromPosition = CustomPID.GetLetterFromPosition(m6t.ValuePosition);
		string letterFromPosition2 = CustomPID.GetLetterFromPosition(m6t.ValuePosition + 1);
		string formula = letterFromPosition + "*256+" + letterFromPosition2;
		if (m6t.IsCan)
		{
			customPID.Formula = GetFormulaForCan(m6t, letterFromPosition, letterFromPosition2);
		}
		else
		{
			customPID.Formula = formula;
		}
		return customPID;
	}

	private static string GetFormulaForCan(Mode6Test m6t, string A, string B)
	{
		string empty = string.Empty;
		string empty2 = string.Empty;
		if (m6t.TestType < 128)
		{
			empty = A + "*256+" + B;
			switch (m6t.TestType)
			{
			case 1:
				m6t.Units = UnitsHelper.Units.None;
				empty2 = empty;
				break;
			case 2:
				m6t.Units = UnitsHelper.Units.None;
				empty2 = empty + "/10";
				break;
			case 3:
				m6t.Units = UnitsHelper.Units.None;
				empty2 = empty + "/100";
				break;
			case 4:
				m6t.Units = UnitsHelper.Units.None;
				empty2 = empty + "/100";
				break;
			case 5:
			{
				m6t.Units = UnitsHelper.Units.None;
				double test_max16 = 1.999;
				empty2 = BuildCANFormula(empty, test_max16);
				break;
			}
			case 6:
			{
				m6t.Units = UnitsHelper.Units.None;
				double test_max15 = 19.988;
				empty2 = BuildCANFormula(empty, test_max15);
				break;
			}
			case 7:
			{
				m6t.Units = UnitsHelper.Units.rpm;
				double test_max14 = 16383.75;
				empty2 = BuildCANFormula(empty, test_max14);
				break;
			}
			case 8:
			{
				m6t.Units = UnitsHelper.Units.kmh;
				double test_max13 = 655.35;
				empty2 = BuildCANFormula(empty, test_max13);
				break;
			}
			case 9:
				empty2 = empty;
				m6t.Units = UnitsHelper.Units.kmh;
				break;
			case 10:
			{
				m6t.Units = UnitsHelper.Units.volts;
				double test_max12 = 7.995;
				empty2 = BuildCANFormula(empty, test_max12);
				break;
			}
			case 11:
			{
				m6t.Units = UnitsHelper.Units.volts;
				double test_max11 = 65.535;
				empty2 = BuildCANFormula(empty, test_max11);
				break;
			}
			case 12:
			{
				m6t.Units = UnitsHelper.Units.volts;
				double test_max10 = 655.35;
				empty2 = BuildCANFormula(empty, test_max10);
				break;
			}
			case 13:
			{
				m6t.Units = UnitsHelper.Units.mA;
				double test_max9 = 255.996;
				empty2 = BuildCANFormula(empty, test_max9);
				break;
			}
			case 14:
			{
				m6t.Units = UnitsHelper.Units.mA;
				double test_max8 = 65535.0;
				empty2 = BuildCANFormula(empty, test_max8);
				break;
			}
			case 15:
			{
				m6t.Units = UnitsHelper.Units.mA;
				double test_max7 = 655350.0;
				empty2 = BuildCANFormula(empty, test_max7);
				break;
			}
			case 16:
			{
				m6t.Units = UnitsHelper.Units.seconds;
				double test_max6 = 65.535;
				empty2 = BuildCANFormula(empty, test_max6);
				break;
			}
			case 17:
			{
				m6t.Units = UnitsHelper.Units.seconds;
				double test_max5 = 6553.5;
				empty2 = BuildCANFormula(empty, test_max5);
				break;
			}
			case 18:
			{
				m6t.Units = UnitsHelper.Units.seconds;
				double test_max4 = 65.535;
				empty2 = BuildCANFormula(empty, test_max4);
				break;
			}
			case 19:
			{
				m6t.Units = UnitsHelper.Units.Ohm;
				double test_max3 = 65.535;
				empty2 = BuildCANFormula(empty, test_max3);
				break;
			}
			case 20:
			{
				m6t.Units = UnitsHelper.Units.kOhm;
				double test_max2 = 65.535;
				empty2 = BuildCANFormula(empty, test_max2);
				break;
			}
			case 21:
			{
				m6t.Units = UnitsHelper.Units.MOhm;
				double test_max = 65.535;
				empty2 = BuildCANFormula(empty, test_max);
				break;
			}
			case 22:
			{
				m6t.Units = UnitsHelper.Units.celicium;
				double max35 = 6553.5;
				double min35 = -40.0;
				empty2 = BuildCANFormula(empty, max35, min35);
				break;
			}
			case 23:
			{
				m6t.Units = UnitsHelper.Units.kPa;
				double max34 = 655.35;
				double min34 = 0.0;
				empty2 = BuildCANFormula(empty, max34, min34);
				break;
			}
			case 24:
			{
				m6t.Units = UnitsHelper.Units.kPa;
				double max33 = 766.7595;
				double min33 = 0.0;
				empty2 = BuildCANFormula(empty, max33, min33);
				break;
			}
			case 25:
			{
				m6t.Units = UnitsHelper.Units.kPa;
				double max32 = 5177.265;
				double min32 = 0.0;
				empty2 = BuildCANFormula(empty, max32, min32);
				break;
			}
			case 26:
			{
				m6t.Units = UnitsHelper.Units.kPa;
				double max31 = 65535.0;
				double min31 = 0.0;
				empty2 = BuildCANFormula(empty, max31, min31);
				break;
			}
			case 27:
			{
				m6t.Units = UnitsHelper.Units.kPa;
				double max30 = 655350.0;
				double min30 = 0.0;
				empty2 = BuildCANFormula(empty, max30, min30);
				break;
			}
			case 28:
			{
				m6t.Units = UnitsHelper.Units.grads;
				double max29 = 655.35;
				double min29 = 0.0;
				empty2 = BuildCANFormula(empty, max29, min29);
				break;
			}
			case 29:
			{
				m6t.Units = UnitsHelper.Units.grads;
				double max28 = 32767.5;
				double min28 = 0.0;
				empty2 = BuildCANFormula(empty, max28, min28);
				break;
			}
			case 30:
			{
				m6t.Units = UnitsHelper.Units.None;
				double max27 = 1.999;
				double min27 = 0.0;
				empty2 = BuildCANFormula(empty, max27, min27);
				break;
			}
			case 31:
			{
				m6t.Units = UnitsHelper.Units.None;
				double max26 = 32767.75;
				double min26 = 0.0;
				empty2 = BuildCANFormula(empty, max26, min26);
				break;
			}
			case 32:
			{
				m6t.Units = UnitsHelper.Units.None;
				double max25 = 255.993;
				double min25 = 0.0;
				empty2 = BuildCANFormula(empty, max25, min25);
				break;
			}
			case 33:
			{
				m6t.Units = UnitsHelper.Units.Hz;
				double max24 = 65.535;
				double min24 = 0.0;
				empty2 = BuildCANFormula(empty, max24, min24);
				break;
			}
			case 34:
			{
				m6t.Units = UnitsHelper.Units.Hz;
				double max23 = 65535.0;
				double min23 = 0.0;
				empty2 = BuildCANFormula(empty, max23, min23);
				break;
			}
			case 35:
			{
				m6t.Units = UnitsHelper.Units.MHz;
				double max22 = 65.535;
				double min22 = 0.0;
				empty2 = BuildCANFormula(empty, max22, min22);
				break;
			}
			case 36:
			{
				m6t.Units = UnitsHelper.Units.None;
				double max21 = 65535.0;
				double min21 = 0.0;
				empty2 = BuildCANFormula(empty, max21, min21);
				break;
			}
			case 37:
			{
				m6t.Units = UnitsHelper.Units.km;
				double max20 = 65535.0;
				double min20 = 0.0;
				empty2 = BuildCANFormula(empty, max20, min20);
				break;
			}
			case 38:
			{
				m6t.Units = UnitsHelper.Units.Vms;
				double max19 = 6.5535;
				double min19 = 0.0;
				empty2 = BuildCANFormula(empty, max19, min19);
				break;
			}
			case 39:
			{
				m6t.Units = UnitsHelper.Units.grams_sec;
				double max18 = 655.35;
				double min18 = 0.0;
				empty2 = BuildCANFormula(empty, max18, min18);
				break;
			}
			case 40:
			{
				m6t.Units = UnitsHelper.Units.grams_sec;
				double max17 = 65535.0;
				double min17 = 0.0;
				empty2 = BuildCANFormula(empty, max17, min17);
				break;
			}
			case 41:
			{
				m6t.Units = UnitsHelper.Units.Pa_sec;
				double max16 = 16384.0;
				double min16 = 0.0;
				empty2 = BuildCANFormula(empty, max16, min16);
				break;
			}
			case 42:
			{
				m6t.Units = UnitsHelper.Units.kg_h;
				double max15 = 65.535;
				double min15 = 0.0;
				empty2 = BuildCANFormula(empty, max15, min15);
				break;
			}
			case 43:
			{
				m6t.Units = UnitsHelper.Units.None;
				double max14 = 65535.0;
				double min14 = 0.0;
				empty2 = BuildCANFormula(empty, max14, min14);
				break;
			}
			case 44:
			{
				m6t.Units = UnitsHelper.Units.g_cyl;
				double max13 = 655.35;
				double min13 = 0.0;
				empty2 = BuildCANFormula(empty, max13, min13);
				break;
			}
			case 45:
			{
				m6t.Units = UnitsHelper.Units.g_stroke;
				double max12 = 655.35;
				double min12 = 0.0;
				empty2 = BuildCANFormula(empty, max12, min12);
				break;
			}
			case 46:
				m6t.Units = UnitsHelper.Units.None;
				empty2 = empty;
				break;
			case 47:
			{
				m6t.Units = UnitsHelper.Units.percent;
				double max11 = 655.35;
				double min11 = 0.0;
				empty2 = BuildCANFormula(empty, max11, min11);
				break;
			}
			case 48:
			{
				m6t.Units = UnitsHelper.Units.percent;
				double max10 = 100.00641;
				double min10 = 0.0;
				empty2 = BuildCANFormula(empty, max10, min10);
				break;
			}
			case 49:
			{
				m6t.Units = UnitsHelper.Units.liters;
				double max9 = 65.535;
				double min9 = 0.0;
				empty2 = BuildCANFormula(empty, max9, min9);
				break;
			}
			case 50:
			{
				m6t.Units = UnitsHelper.Units.mm;
				double max8 = 50.77;
				double min8 = 0.0;
				empty2 = BuildCANFormula(empty, max8, min8);
				break;
			}
			case 51:
			{
				m6t.Units = UnitsHelper.Units.None;
				double max7 = 16.0;
				double min7 = 0.0;
				empty2 = BuildCANFormula(empty, max7, min7);
				break;
			}
			case 52:
			{
				m6t.Units = UnitsHelper.Units.minutes;
				double max6 = 65535.0;
				double min6 = 0.0;
				empty2 = BuildCANFormula(empty, max6, min6);
				break;
			}
			case 53:
			{
				m6t.Units = UnitsHelper.Units.seconds;
				double max5 = 655.35;
				double min5 = 0.0;
				empty2 = BuildCANFormula(empty, max5, min5);
				break;
			}
			case 54:
			{
				m6t.Units = UnitsHelper.Units.gramms;
				double max4 = 655.35;
				double min4 = 0.0;
				empty2 = BuildCANFormula(empty, max4, min4);
				break;
			}
			case 55:
			{
				m6t.Units = UnitsHelper.Units.gramms;
				double max3 = 6553.5;
				double min3 = 0.0;
				empty2 = BuildCANFormula(empty, max3, min3);
				break;
			}
			case 56:
			{
				m6t.Units = UnitsHelper.Units.gramms;
				double max2 = 65535.0;
				double min2 = 0.0;
				empty2 = BuildCANFormula(empty, max2, min2);
				break;
			}
			case 57:
			{
				m6t.Units = UnitsHelper.Units.percent;
				double max = 327.67;
				double min = 0.0;
				empty2 = BuildCANFormula(empty, max, min);
				break;
			}
			default:
				m6t.Units = UnitsHelper.Units.None;
				empty2 = empty;
				break;
			}
		}
		else
		{
			empty = A + "," + B;
			switch (m6t.TestType)
			{
			case 129:
				m6t.Units = UnitsHelper.Units.None;
				empty2 = BuildCANFormulaSigned(empty, 1.0);
				break;
			case 130:
				m6t.Units = UnitsHelper.Units.None;
				empty2 = BuildCANFormulaSigned(empty, 0.1);
				break;
			case 131:
				m6t.Units = UnitsHelper.Units.None;
				empty2 = BuildCANFormulaSigned(empty, 0.01);
				break;
			case 132:
				m6t.Units = UnitsHelper.Units.None;
				empty2 = BuildCANFormulaSigned(empty, 0.001);
				break;
			case 133:
				m6t.Units = UnitsHelper.Units.None;
				empty2 = BuildCANFormulaSigned(empty, 3.05E-05);
				break;
			case 134:
				m6t.Units = UnitsHelper.Units.None;
				empty2 = BuildCANFormulaSigned(empty, 0.000305);
				break;
			case 138:
				m6t.Units = UnitsHelper.Units.volts;
				empty2 = BuildCANFormulaSigned(empty, 122.0);
				break;
			case 139:
				m6t.Units = UnitsHelper.Units.volts;
				empty2 = BuildCANFormulaSigned(empty, 0.001);
				break;
			case 140:
				m6t.Units = UnitsHelper.Units.volts;
				empty2 = BuildCANFormulaSigned(empty, 0.01);
				break;
			case 141:
				m6t.Units = UnitsHelper.Units.mA;
				empty2 = BuildCANFormulaSigned(empty, 1.0 / 256.0);
				break;
			case 142:
				m6t.Units = UnitsHelper.Units.mA;
				empty2 = BuildCANFormulaSigned(empty, 1E-06);
				break;
			case 144:
				m6t.Units = UnitsHelper.Units.seconds;
				empty2 = BuildCANFormulaSigned(empty, 1.0);
				break;
			case 150:
				m6t.Units = UnitsHelper.Units.celicium;
				empty2 = BuildCANFormulaSigned(empty, 0.1);
				break;
			case 156:
				m6t.Units = UnitsHelper.Units.grads;
				empty2 = BuildCANFormulaSigned(empty, 0.01);
				break;
			case 157:
				m6t.Units = UnitsHelper.Units.grads;
				empty2 = BuildCANFormulaSigned(empty, 0.5);
				break;
			case 168:
				m6t.Units = UnitsHelper.Units.grams_sec;
				empty2 = BuildCANFormulaSigned(empty, 1.0);
				break;
			case 169:
				m6t.Units = UnitsHelper.Units.Pa_sec;
				empty2 = BuildCANFormulaSigned(empty, 0.25);
				break;
			case 175:
				m6t.Units = UnitsHelper.Units.percent;
				empty2 = BuildCANFormulaSigned(empty, 0.01);
				break;
			case 176:
				m6t.Units = UnitsHelper.Units.percent;
				empty2 = BuildCANFormulaSigned(empty, 0.003052);
				break;
			case 177:
				m6t.Units = UnitsHelper.Units.mV_sec;
				empty2 = BuildCANFormulaSigned(empty, 2.0);
				break;
			case 253:
				m6t.Units = UnitsHelper.Units.kPa;
				empty2 = BuildCANFormulaSigned(empty, 0.001);
				break;
			case 254:
				m6t.Units = UnitsHelper.Units.Pa;
				empty2 = BuildCANFormulaSigned(empty, 0.25);
				break;
			default:
				m6t.Units = UnitsHelper.Units.None;
				empty2 = (empty2 = BuildCANFormulaSigned(empty, 1.0));
				break;
			}
		}
		return empty2;
	}

	private static string BuildCANFormula(string AB, double test_max)
	{
		return $"({AB})*{test_max.ToString(CultureInfo.InvariantCulture)}/65535";
	}

	private static string BuildCANFormula(string AB, double max, double min)
	{
		return $"({AB})*{(Math.Abs(min) + Math.Abs(max)).ToString(CultureInfo.InvariantCulture)}/65535";
	}

	private static string BuildCANFormulaSigned(string AB, double scaling)
	{
		return $"ShortSigned({AB})*{scaling.ToString(CultureInfo.InvariantCulture)}";
	}
}
