using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using CarScannerMaui.Common;
using CarScannerMaui.OBD2.PIDS;
using CarScannerMaui.Settings;
using Newtonsoft.Json;

namespace CarScannerMaui.ViewModels;

public class DriveCycle
{
	private bool WasStarted;

	private object distanceLock = new object();

	private long lastDistanceTicks = -1L;

	private double lastDistance = -1.0;

	private long lastFuelTicks = -1L;

	private double lastFuel = -1.0;

	private object fuelLock = new object();

	private TimeSpan EllapsedSinceConnection = TimeSpan.Zero;

	private TimeSpan LastRecordTime = TimeSpan.Zero;

	private const byte DriveCycleStartTag = 254;

	private const byte DriveCycleEndTag = byte.MaxValue;

	public double Distance { get; set; }

	public double FuelUsed { get; set; }

	public double EnergyUsed { get; set; }

	public decimal FuelPricePerL { get; set; }

	public DateTime TimeStarted { get; set; }

	public DateTime TimeFinished { get; set; }

	[JsonIgnore]
	public double AvgFuelConsumption
	{
		get
		{
			double result = FuelUsed * 100.0 / Distance;
			if (double.IsInfinity(result))
			{
				return 0.0;
			}
			return result;
		}
	}

	[JsonIgnore]
	public double AvgSpeed
	{
		get
		{
			double result = Distance / Duration.TotalHours;
			if (double.IsInfinity(result))
			{
				return 0.0;
			}
			return result;
		}
	}

	[JsonIgnore]
	public double AvgSpeedUserUnits => UnitsHelper.GetValue(AvgSpeed, UnitsHelper.Units.kmh);

	[JsonIgnore]
	public double AvgFuelConsumptionUserUnits => UnitsHelper.GetValue(AvgFuelConsumption, UnitsHelper.Units.liters100km);

	[JsonIgnore]
	public double FuelUsedUserUnits => UnitsHelper.GetValue(FuelUsed, UnitsHelper.Units.liters);

	[JsonIgnore]
	public double DistanceUserUnits => UnitsHelper.GetValue(Distance, UnitsHelper.Units.km);

	[JsonIgnore]
	public decimal TotalFuelPrice => (decimal)FuelUsed * FuelPricePerL;

	[JsonIgnore]
	public virtual TimeSpan Duration => new TimeSpan(TimeFinished.Ticks - TimeStarted.Ticks);

	public string DistanceUnits => UnitsHelper.GetCaption(UnitsHelper.Units.km);

	public string FuelUsedUnits => UnitsHelper.GetCaption(UnitsHelper.Units.liters);

	public string FuelConsumptionsUnits => UnitsHelper.GetCaption(UnitsHelper.Units.liters100km);

	public string SpeedUnits => UnitsHelper.GetCaption(UnitsHelper.Units.kmh);

	public string FuelPriceUnits => SharedSettings.Current.Currency;

	private DriveCycle()
	{
	}

	public void RecordDistance(double distance, TimeSpan timeStamp)
	{
		lock (distanceLock)
		{
			if (lastDistanceTicks != timeStamp.Ticks || lastDistance != distance)
			{
				lastDistanceTicks = timeStamp.Ticks;
				Distance += distance;
				if (!WasStarted)
				{
					SetupStartTime(timeStamp);
				}
				LastRecordTime = timeStamp;
			}
		}
	}

	public void RecordFuel(double fuel, TimeSpan timeStamp)
	{
		lock (fuelLock)
		{
			if (lastFuelTicks != timeStamp.Ticks || lastFuel != fuel)
			{
				lastFuelTicks = timeStamp.Ticks;
				FuelUsed += fuel;
				if (!WasStarted)
				{
					SetupStartTime(timeStamp);
				}
				LastRecordTime = timeStamp;
			}
		}
	}

	private void SetupStartTime(TimeSpan timeStamp)
	{
		TimeStarted = DateTimeNowHelper.NowSafe;
		EllapsedSinceConnection = timeStamp;
		WasStarted = true;
	}

	public void SetFinishTime()
	{
		TimeFinished = new DateTime(TimeStarted.Ticks + LastRecordTime.Ticks - EllapsedSinceConnection.Ticks);
	}

	private static string GetFilename(DriveCycle dc)
	{
		return dc.TimeStarted.ToString("yyyy-MM-dd HH-mm-ss", CultureInfo.InvariantCulture) + ".dc";
	}

	private void WriteBIN_V1(BinaryWriter writer)
	{
		writer.BaseStream.Position = writer.BaseStream.Length;
		writer.Write((byte)254);
		writer.Write((byte)1);
		writer.Write(Distance);
		writer.Write(FuelUsed);
		writer.Write(FuelPricePerL);
		writer.Write(TimeStarted.Ticks);
		writer.Write(TimeFinished.Ticks);
		writer.Write(byte.MaxValue);
	}

	private void WriteBIN_V2(BinaryWriter writer)
	{
		writer.BaseStream.Position = writer.BaseStream.Length;
		writer.Write((byte)254);
		writer.Write((byte)2);
		writer.Write(Distance);
		writer.Write(FuelUsed);
		writer.Write(EnergyUsed);
		writer.Write(FuelPricePerL);
		writer.Write(TimeStarted.Ticks);
		writer.Write(TimeFinished.Ticks);
		writer.Write(byte.MaxValue);
	}

	private static DriveCycle ReadBIN_V2(BinaryReader br)
	{
		DriveCycle driveCycle = new DriveCycle();
		driveCycle.Distance = br.ReadDouble();
		driveCycle.FuelUsed = br.ReadDouble();
		driveCycle.EnergyUsed = br.ReadDouble();
		driveCycle.FuelPricePerL = br.ReadDecimal();
		driveCycle.TimeStarted = new DateTime(br.ReadInt64());
		driveCycle.TimeFinished = new DateTime(br.ReadInt64());
		if (br.ReadByte() == byte.MaxValue)
		{
			return driveCycle;
		}
		return null;
	}

	private static DriveCycle ReadBIN_V1(BinaryReader br)
	{
		DriveCycle driveCycle = new DriveCycle();
		long position = br.BaseStream.Position;
		driveCycle.Distance = br.ReadDouble();
		driveCycle.FuelUsed = br.ReadDouble();
		driveCycle.FuelPricePerL = br.ReadDecimal();
		driveCycle.TimeStarted = new DateTime(br.ReadInt64());
		driveCycle.TimeFinished = new DateTime(br.ReadInt64());
		if (br.ReadByte() == byte.MaxValue)
		{
			return driveCycle;
		}
		br.BaseStream.Seek(position, SeekOrigin.Begin);
		return ReadBIN_V2(br);
	}

	public static List<DriveCycle> LoadDriveCycles(string filename = "drivecycles.bin")
	{
		List<DriveCycle> list = new List<DriveCycle>(128);
		try
		{
			using FileStream fileStream = File.OpenRead(FileSystemHelper.GetLocalFilePath(filename));
			using MemoryStream memoryStream = new MemoryStream((int)fileStream.Length);
			fileStream.CopyTo(memoryStream);
			memoryStream.Seek(0L, SeekOrigin.Begin);
			using BinaryReader binaryReader = new BinaryReader(memoryStream, Encoding.UTF8);
			while (binaryReader.BaseStream.Position < binaryReader.BaseStream.Length)
			{
				if (binaryReader.ReadByte() != 254)
				{
					continue;
				}
				int num = binaryReader.ReadByte();
				if (num != 1 && num == 2)
				{
					DriveCycle driveCycle = ReadBIN_V2(binaryReader);
					if (driveCycle != null)
					{
						int num2 = list.Count - 1;
						if (num2 >= 0 && list[num2].TimeStarted.Ticks == driveCycle.TimeStarted.Ticks)
						{
							list[num2] = driveCycle;
						}
						else
						{
							list.Add(driveCycle);
						}
					}
					continue;
				}
				DriveCycle driveCycle2 = ReadBIN_V1(binaryReader);
				if (driveCycle2 != null)
				{
					int num3 = list.Count - 1;
					if (num3 >= 0 && list[num3].TimeStarted.Ticks == driveCycle2.TimeStarted.Ticks)
					{
						list[num3] = driveCycle2;
					}
					else
					{
						list.Add(driveCycle2);
					}
				}
			}
		}
		catch (Exception)
		{
		}
		return list;
	}

	public static async Task<IEnumerable<DriveCycle>> LoadDriveCyclesAsync()
	{
		return await Task.Run(() => LoadDriveCycles());
	}

	private static async Task<bool> RestoreFromBackupFile()
	{
		try
		{
			string localFilePath = FileSystemHelper.GetLocalFilePath("drivecycles.bin.bak");
			if (!File.Exists(localFilePath))
			{
				return false;
			}
			if (File.Exists(FileSystemHelper.GetLocalFilePath("drivecycles.bin")))
			{
				try
				{
					File.Delete(FileSystemHelper.GetLocalFilePath("drivecycles.bin"));
				}
				catch (Exception)
				{
				}
			}
			File.Move(localFilePath, FileSystemHelper.GetLocalFilePath("drivecycles.bin"), overwrite: true);
			return true;
		}
		catch (Exception)
		{
			return false;
		}
	}
}
