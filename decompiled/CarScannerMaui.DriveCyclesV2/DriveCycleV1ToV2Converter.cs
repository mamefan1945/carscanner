using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using CarScannerMaui.Common;
using CarScannerMaui.DriveCyclesV2.DB;
using CarScannerMaui.Garage;
using CarScannerMaui.Settings;
using CarScannerMaui.ViewModels;

namespace CarScannerMaui.DriveCyclesV2;

internal class DriveCycleV1ToV2Converter
{
	public static async Task ConvertAllFiles()
	{
		string[] paths = new string[3]
		{
			FileSystemHelper.LocalStoragePath,
			FileSystemHelper.LocalStoragePathXF,
			FileSystemHelper.LocalPublicPath
		};
		paths = paths.Distinct().ToArray();
		List<MyCar> cars = await CarRepository.Instance.GetCarsLight();
		string[] array = paths;
		for (int num = 0; num < array.Length; num++)
		{
			await ConvertFilesForExistingCars(array[num], cars);
		}
	}

	public static async Task ConvertFilesForExistingCars(string path, IList<MyCar> cars)
	{
		if (string.IsNullOrEmpty(path) || !Directory.Exists(path))
		{
			return;
		}
		string[] files = Directory.GetFiles(path);
		files = files.Where((string text) => text.EndsWith("drivecycles.bin")).ToArray();
		string[] array = files;
		foreach (string file in array)
		{
			try
			{
				string fileName = Path.GetFileName(file);
				long id = -1L;
				if (fileName == "drivecycles.bin" || fileName == "drivecycles.bin.v1bak")
				{
					id = SharedSettings.Current.CurrentCarId;
					goto IL_010b;
				}
				string[] array2 = fileName.Split(new char[1] { '_' }, StringSplitOptions.RemoveEmptyEntries);
				if (array2 == null || array2.Length == 0 || long.TryParse(array2[0], CultureInfo.InvariantCulture, out id))
				{
					goto IL_010b;
				}
				continue;
				IL_010b:
				if (cars.Any((MyCar myCar) => myCar.Id == id))
				{
					await ConvertSingleFile(id, file);
				}
				goto IL_0193;
			}
			catch (Exception)
			{
				goto IL_0193;
			}
			continue;
			IL_0193:
			try
			{
				if (File.Exists(file))
				{
					File.Move(file, file + ".v1bak", overwrite: true);
				}
			}
			catch (Exception)
			{
			}
		}
	}

	internal static async Task ForceConvertFromV1Backup()
	{
		string[] array = FileSystemHelper.FindLocalFiles("*.v1bak");
		if (array == null || array.Length == 0)
		{
			return;
		}
		string[] array2 = array;
		foreach (string text in array2)
		{
			long carId = SharedSettings.Current.CurrentCarId;
			string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(text);
			if (fileNameWithoutExtension != "drivecycles.bin.v1bak" && fileNameWithoutExtension.Contains('-') && long.TryParse(fileNameWithoutExtension.Split(new char[1] { '_' }, StringSplitOptions.RemoveEmptyEntries)[0], CultureInfo.InvariantCulture, out var result))
			{
				carId = result;
			}
			await ConvertSingleFile(carId, text);
		}
	}

	private static async Task ConvertSingleFile(long carId, string filename)
	{
		List<DriveCycle> list = DriveCycle.LoadDriveCycles(filename);
		foreach (DriveCycle item in list)
		{
			try
			{
				DriveCycleV2 trip = new DriveCycleV2
				{
					CarId = carId,
					DateTimeStartedUtc = new DateTimeOffset(item.TimeStarted.ToUniversalTime()).ToUnixTimeMilliseconds(),
					DateTimeFinishedUtc = new DateTimeOffset(item.TimeFinished.ToUniversalTime()).ToUnixTimeMilliseconds(),
					DistanceTotal_mm = (long)Math.Round(item.Distance * 1000000.0),
					DistanceICE_mm = (long)Math.Round(item.Distance * 1000000.0),
					FuelUsed_ul = (long)Math.Round(item.FuelUsed * 1000000.0),
					FuelPricePerL = item.FuelPricePerL,
					TotalTimeTicks = item.TimeFinished.Ticks - item.TimeStarted.Ticks,
					DrivingTimeTicks = item.TimeFinished.Ticks - item.TimeStarted.Ticks
				};
				await DriveCycleRepository.Instance.AddOrUpdateTripIfFinishedLaterAsync(trip);
			}
			catch (Exception)
			{
			}
		}
	}
}
