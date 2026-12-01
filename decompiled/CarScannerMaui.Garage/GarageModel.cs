using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using CarScannerMaui.Common;
using CarScannerMaui.DriveCyclesV2.DB;
using CarScannerMaui.Pages;
using CarScannerMaui.Settings;
using Newtonsoft.Json;

namespace CarScannerMaui.Garage;

public class GarageModel : INotifyPropertyChanged
{
	private MyCar _CurrentCar;

	public ObservableCollection<MyCar> Cars { get; private set; } = new ObservableCollection<MyCar>();

	public MyCar CurrentCar
	{
		get
		{
			return _CurrentCar;
		}
		set
		{
			if (_CurrentCar != value)
			{
				_CurrentCar = value;
				PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("CurrentCar"));
			}
		}
	}

	public event PropertyChangedEventHandler? PropertyChanged;

	public async Task Initialize(bool saveCurrent = true)
	{
		_ = 5;
		try
		{
			LifecycleLogger.Log($"GarageModel.Initialize: started, SharedSettings.CurrentCarId={SharedSettings.Current.CurrentCarId}", "Initialize", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Garage\\GarageModel.cs", 42);
			bool value = await CarRepository.Instance.ExistsCarAsync(SharedSettings.Current.CurrentCarId);
			LifecycleLogger.Log($"GarageModel.Initialize: ExistsCarAsync(CurrentCarId)={value}", "Initialize", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Garage\\GarageModel.cs", 46);
			await CarRepository.Instance.EnsureCarsIntegrityAsync();
			List<MyCar> _cars = await CarRepository.Instance.GetCarsLight();
			LifecycleLogger.Log($"GarageModel.Initialize: GetCarsLight returned count={_cars?.Count ?? (-1)}", "Initialize", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Garage\\GarageModel.cs", 51);
			if (_cars == null || _cars.Count == 0)
			{
				LifecycleLogger.Log("GarageModel.Initialize: Cars == null or empty, creating new car", "Initialize", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Garage\\GarageModel.cs", 57);
				_cars = new List<MyCar>();
				MyCar car = new MyCar();
				car.Id = SharedSettings.Current.CurrentCarId;
				car.Name = Translate.GetString("Garage_MY_CAR");
				car.Year = DateTime.Now.Year;
				car.LoadFromCurrentSettings();
				await CarRepository.Instance.AddCar(car);
				_cars.Add(car);
				CurrentCar = car;
				LifecycleLogger.Log($"GarageModel.Initialize: Created new car: {car.Name} Id={car.Id}", "Initialize", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Garage\\GarageModel.cs", 72);
			}
			else
			{
				MyCar car = _cars.FirstOrDefault((MyCar myCar) => myCar.Id == SharedSettings.Current.CurrentCarId);
				if (car != null)
				{
					LifecycleLogger.Log($"GarageModel.Initialize: CurrentCar found in DB: {car.Name} #{car.Id}", "Initialize", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Garage\\GarageModel.cs", 81);
					car.LoadFromCurrentSettings();
					await CarRepository.Instance.UpdateCar(car);
					CurrentCar = car;
				}
				else
				{
					LifecycleLogger.Log($"GarageModel.Initialize: CurrentCarId {SharedSettings.Current.CurrentCarId} not found in DB, creating fallback car", "Initialize", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Garage\\GarageModel.cs", 91);
					MyCar newCar = new MyCar
					{
						Id = SharedSettings.Current.CurrentCarId,
						Name = "Unknown car",
						Year = DateTime.Now.Year
					};
					await CarRepository.Instance.AddCar(newCar);
					CurrentCar = newCar;
					_cars.Add(newCar);
					LifecycleLogger.Log($"GarageModel.Initialize: fallback car added: {newCar.Name} #{newCar.Id}", "Initialize", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Garage\\GarageModel.cs", 106);
				}
			}
			Cars.Clear();
			foreach (MyCar item in _cars)
			{
				Cars.Add(item);
			}
			LifecycleLogger.Log("GarageModel.Initialize: Cars list = " + string.Join("; ", Cars.Select((MyCar myCar) => $"{myCar.Name} #{myCar.Id}")), "Initialize", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Garage\\GarageModel.cs", 118);
		}
		catch (Exception ex)
		{
			LifecycleLogger.Log("GarageModel.Initialize Exception: " + ex, "Initialize", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Garage\\GarageModel.cs", 124, writeToLog: true);
		}
		if (CurrentCar == null)
		{
			LifecycleLogger.Log("GarageModel.Initialize: CurrentCar == null", "Initialize", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Garage\\GarageModel.cs", 129, writeToLog: true);
		}
		else
		{
			LifecycleLogger.Log($"GarageModel.Initialize: CurrentCar == {CurrentCar.Name} #{CurrentCar.Id}", "Initialize", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Garage\\GarageModel.cs", 133);
		}
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("CurrentCar"));
	}

	private static async Task ConvertFromJsonStreamToDB(Stream jsonStream)
	{
		if (jsonStream == null)
		{
			return;
		}
		try
		{
			List<MyCar> _cars = DeserializeFromStream<List<MyCar>>(jsonStream);
			if (_cars == null || _cars.Count == 0)
			{
				return;
			}
			await CarRepository.Instance.DeleteAllCarsAsync(deleteDriveCycles: false);
			foreach (MyCar item in _cars)
			{
				await CarRepository.Instance.AddCar(item);
			}
		}
		catch (Exception)
		{
		}
	}

	public static async Task ConvertFromJsonBackupToDB()
	{
		string[] array = FileSystemHelper.FindLocalFiles("garage.json.v1bak");
		if (array == null || array.Length == 0)
		{
			return;
		}
		string path = array[0];
		try
		{
			using FileStream stream = File.OpenRead(path);
			SharedSettings.Current.DashboardV2 = "";
			await ConvertFromJsonStreamToDB(stream);
			await new GarageModel().RestoreFromBackup();
		}
		catch (Exception)
		{
		}
	}

	public static async Task ConvertJsonToDB()
	{
		string[] array = new string[3]
		{
			FileSystemHelper.GetLocalFilePathXF("garage.json"),
			FileSystemHelper.GetLocalFilePath("garage.json"),
			Path.Combine(FileSystemHelper.LocalPublicPath, "garage.json")
		};
		string[] array2 = array;
		foreach (string filepath in array2)
		{
			try
			{
				if (!File.Exists(filepath))
				{
					continue;
				}
				using (FileStream stream = File.OpenRead(filepath))
				{
					await ConvertFromJsonStreamToDB(stream);
				}
				goto IL_0115;
			}
			catch (Exception)
			{
				goto IL_0115;
			}
			IL_0115:
			try
			{
				if (File.Exists(filepath))
				{
					File.Move(filepath, filepath + ".v1bak", overwrite: true);
				}
			}
			catch (Exception)
			{
			}
			try
			{
				if (File.Exists(filepath))
				{
					File.Delete(filepath);
				}
			}
			catch (Exception)
			{
			}
		}
	}

	private static T DeserializeFromStream<T>(Stream stream)
	{
		JsonSerializer jsonSerializer = new JsonSerializer();
		using StreamReader reader = new StreamReader(stream);
		using JsonTextReader reader2 = new JsonTextReader(reader);
		return jsonSerializer.Deserialize<T>(reader2);
	}

	public async Task<bool> RestoreFromBackup()
	{
		_ = 2;
		try
		{
			List<MyCar> list = await CarRepository.Instance.GetCarsLight();
			if (list != null && list.Count > 0)
			{
				long id = list[0].Id;
				await (await CarRepository.Instance.GetCarById(id)).ApplyToSettings();
				return true;
			}
		}
		catch (Exception)
		{
		}
		SimpleMainPage.Instance.UpdateMainButtons();
		return false;
	}

	public async Task<Tuple<bool, string>> ApplyToSettings(MyCar carLight)
	{
		if (carLight == null)
		{
			LifecycleLogger.Log("GarageModel.ApplyToSettings: carLight == null", "ApplyToSettings", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Garage\\GarageModel.cs", 293);
			return new Tuple<bool, string>(item1: false, "carLight == null");
		}
		LifecycleLogger.Log($"GarageModel.ApplyToSettings: requested car id={carLight.Id}, name={carLight.Name}", "ApplyToSettings", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Garage\\GarageModel.cs", 297);
		MyCar myCar = await CarRepository.Instance.GetCarById(carLight.Id);
		if (myCar != null)
		{
			LifecycleLogger.Log($"GarageModel.ApplyToSettings: DB car found id={myCar.Id}, name={myCar.Name}, settings_string_len={((myCar.SettingsString == null) ? (-1) : myCar.SettingsString.Length)}", "ApplyToSettings", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Garage\\GarageModel.cs", 305);
			Tuple<bool, string> tuple = await myCar.ApplyToSettings();
			LifecycleLogger.Log($"GarageModel.ApplyToSettings: result={tuple.Item1}, err={tuple.Item2}, SharedSettings.CurrentCarId={SharedSettings.Current.CurrentCarId}", "ApplyToSettings", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Garage\\GarageModel.cs", 311);
			return tuple;
		}
		LifecycleLogger.Log($"GarageModel.ApplyToSettings: Car with id {carLight.Id} not found in DB", "ApplyToSettings", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Garage\\GarageModel.cs", 319);
		return new Tuple<bool, string>(item1: false, $"Car with id {carLight.Id} not found");
	}

	internal async Task AddNewCar(string carName, int year)
	{
		MyCar car = new MyCar
		{
			Name = carName,
			Year = year,
			Id = DateTime.UtcNow.Ticks
		};
		await CarRepository.Instance.AddCar(car);
		Cars.Add(car);
	}

	internal async Task DeleteCar(MyCar car)
	{
		if (car != null)
		{
			LifecycleLogger.Log($"GarageModel.DeleteCar: removing {car.Name} #{car.Id}", "DeleteCar", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Garage\\GarageModel.cs", 344, writeToLog: true);
			await CarRepository.Instance.DeleteCar(car);
			Cars.Remove(car);
			LifecycleLogger.Log($"GarageModel.DeleteCar: removed from collection, Cars.Count={Cars.Count}", "DeleteCar", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Garage\\GarageModel.cs", 349);
		}
	}

	internal async Task UpdateCarNameOrYear(MyCar car)
	{
		MyCar myCar = await CarRepository.Instance.GetCarById(car.Id);
		if (myCar != null)
		{
			myCar.Name = car.Name;
			myCar.Year = car.Year;
			await CarRepository.Instance.UpdateCar(myCar);
			SimpleMainPage.Instance?.UpdateMainButtons();
		}
	}
}
