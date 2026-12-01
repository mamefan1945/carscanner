using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using CarScannerMaui.Garage;
using CarScannerMaui.Settings;
using SQLite;

namespace CarScannerMaui.DriveCyclesV2.DB;

public sealed class CarRepository
{
	private sealed class CarLightRow
	{
		[Column("id")]
		public long Id { get; set; }

		[Column("name")]
		public string Name { get; set; }

		[Column("year")]
		public int Year { get; set; }
	}

	private static readonly Lazy<CarRepository> _lazy = new Lazy<CarRepository>(() => new CarRepository());

	private readonly SemaphoreSlim _writeGate = new SemaphoreSlim(1, 1);

	private bool _initialized;

	public static CarRepository Instance => _lazy.Value;

	private CarRepository()
	{
	}

	public async Task InitializeAsync()
	{
		if (!_initialized)
		{
			await DriveCycleDatabase.Instance.InitializeAsync().ConfigureAwait(continueOnCapturedContext: false);
			await DriveCycleDatabase.Instance.Connection.RunInTransactionAsync((SQLiteConnection inner) =>
			{
				inner.Execute("\r\nCREATE TABLE IF NOT EXISTS cars(\r\n    id               INTEGER PRIMARY KEY,   -- без AUTOINCREMENT\r\n    name             TEXT    NOT NULL,\r\n    year             INTEGER NOT NULL,\r\n    settings_string  TEXT\r\n);");
				inner.Execute("CREATE INDEX IF NOT EXISTS ix_cars_name ON cars(name);");
			}).ConfigureAwait(continueOnCapturedContext: false);
			_initialized = true;
		}
	}

	public async Task AddCar(MyCar car)
	{
		if (car == null)
		{
			throw new ArgumentNullException("car");
		}
		if (car.Id <= 0)
		{
			throw new ArgumentException("Car.Id must be set (e.g. DateTime.UtcNow.Ticks).", "car");
		}
		if (string.IsNullOrWhiteSpace(car.Name))
		{
			throw new ArgumentException("Name is required.", "car");
		}
		await InitializeAsync().ConfigureAwait(continueOnCapturedContext: false);
		await _writeGate.WaitAsync().ConfigureAwait(continueOnCapturedContext: false);
		try
		{
			int num = await DriveCycleDatabase.Instance.Connection.ExecuteAsync("INSERT INTO cars(id, name, year, settings_string) VALUES(?, ?, ?, ?);", car.Id, car.Name, car.Year, car.SettingsString ?? string.Empty).ConfigureAwait(continueOnCapturedContext: false);
			LifecycleLogger.Log($"CarRepository.AddCar: id={car.Id}, name={car.Name}, year={car.Year}, affected={num}", "AddCar", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\DriveCyclesV2\\DB\\CarRepository.cs", 60, writeToLog: true);
			if (num == 0)
			{
				throw new InvalidOperationException($"Insert car failed, affected=0, carId={car.Id}");
			}
		}
		catch (Exception ex)
		{
			LifecycleLogger.Log("CarRepository.AddCar Exception=" + ex, "AddCar", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\DriveCyclesV2\\DB\\CarRepository.cs", 72, writeToLog: true);
			throw;
		}
		finally
		{
			_writeGate.Release();
		}
	}

	public async Task DeleteCar(MyCar car)
	{
		if (car == null)
		{
			throw new ArgumentNullException("car");
		}
		await DeleteCarById(car.Id).ConfigureAwait(continueOnCapturedContext: false);
	}

	public async Task DeleteCarById(long carId)
	{
		if (carId <= 0)
		{
			return;
		}
		await InitializeAsync().ConfigureAwait(continueOnCapturedContext: false);
		await _writeGate.WaitAsync().ConfigureAwait(continueOnCapturedContext: false);
		try
		{
			int tripsDeleted = await DriveCycleRepository.Instance.DeleteTripsForCarAsync(carId).ConfigureAwait(continueOnCapturedContext: false);
			int num = await DriveCycleDatabase.Instance.Connection.ExecuteAsync("DELETE FROM cars WHERE id = ?;", carId).ConfigureAwait(continueOnCapturedContext: false);
			LifecycleLogger.Log($"CarRepository.DeleteCarById: id={carId}, tripsDeleted={tripsDeleted}, affected={num}", "DeleteCarById", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\DriveCyclesV2\\DB\\CarRepository.cs", 100, writeToLog: true);
			if (num == 0)
			{
				throw new InvalidOperationException($"Delete car failed, carId={carId}, affected=0");
			}
		}
		catch (Exception ex)
		{
			LifecycleLogger.Log("CarRepository.DeleteCarById Exception=" + ex, "DeleteCarById", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\DriveCyclesV2\\DB\\CarRepository.cs", 112, writeToLog: true);
			throw;
		}
		finally
		{
			_writeGate.Release();
		}
	}

	public async Task UpdateCar(MyCar car)
	{
		if (car == null)
		{
			throw new ArgumentNullException("car");
		}
		if (car.Id <= 0)
		{
			throw new ArgumentException("Car.Id must be set.", "car");
		}
		await InitializeAsync().ConfigureAwait(continueOnCapturedContext: false);
		await _writeGate.WaitAsync().ConfigureAwait(continueOnCapturedContext: false);
		try
		{
			int num = await DriveCycleDatabase.Instance.Connection.ExecuteAsync("UPDATE cars SET name = ?, year = ?, settings_string = ? WHERE id = ?;", car.Name, car.Year, car.SettingsString ?? string.Empty, car.Id).ConfigureAwait(continueOnCapturedContext: false);
			LifecycleLogger.Log($"CarRepository.UpdateCar: id={car.Id}, name={car.Name}, year={car.Year}, affected={num}", "UpdateCar", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\DriveCyclesV2\\DB\\CarRepository.cs", 136, writeToLog: true);
			if (num == 0)
			{
				throw new InvalidOperationException($"Car with Id={car.Id} not found.");
			}
		}
		catch (Exception ex)
		{
			LifecycleLogger.Log("CarRepository.UpdateCar Exception=" + ex, "UpdateCar", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\DriveCyclesV2\\DB\\CarRepository.cs", 148, writeToLog: true);
			throw;
		}
		finally
		{
			_writeGate.Release();
		}
	}

	public async Task<List<MyCar>> GetCarsLight()
	{
		await InitializeAsync().ConfigureAwait(continueOnCapturedContext: false);
		List<CarLightRow> list = await DriveCycleDatabase.Instance.Connection.QueryAsync<CarLightRow>("SELECT id AS id, name AS name, year AS year FROM cars ORDER BY name COLLATE NOCASE;", Array.Empty<object>()).ConfigureAwait(continueOnCapturedContext: false);
		List<MyCar> list2 = new List<MyCar>(list.Count);
		foreach (CarLightRow item in list)
		{
			list2.Add(new MyCar
			{
				Id = item.Id,
				Name = item.Name,
				Year = item.Year
			});
		}
		return list2;
	}

	public async Task<IList<MyCar>> GetCars()
	{
		await InitializeAsync().ConfigureAwait(continueOnCapturedContext: false);
		return await DriveCycleDatabase.Instance.Connection.QueryAsync<MyCar>("SELECT id, name, year, COALESCE(settings_string,'') AS settings_string FROM cars ORDER BY name COLLATE NOCASE;", Array.Empty<object>()).ConfigureAwait(continueOnCapturedContext: false);
	}

	public async Task<MyCar> GetCarById(long id)
	{
		await InitializeAsync().ConfigureAwait(continueOnCapturedContext: false);
		MyCar myCar = await DriveCycleDatabase.Instance.Connection.FindWithQueryAsync<MyCar>("SELECT id, name, year, COALESCE(settings_string,'') AS settings_string FROM cars WHERE id = ? LIMIT 1;", new object[1] { id }).ConfigureAwait(continueOnCapturedContext: false);
		LifecycleLogger.Log($"CarRepository.GetCarById: requestedId={id}, found={((myCar == null) ? "null" : (myCar.Name + " #" + myCar.Id))}", "GetCarById", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\DriveCyclesV2\\DB\\CarRepository.cs", 203, writeToLog: true);
		return myCar;
	}

	public async Task<int> DeleteAllCarsAsync(bool deleteDriveCycles = true)
	{
		await InitializeAsync().ConfigureAwait(continueOnCapturedContext: false);
		await _writeGate.WaitAsync().ConfigureAwait(continueOnCapturedContext: false);
		try
		{
			if (deleteDriveCycles)
			{
				await DriveCycleRepository.Instance.DeleteAllTripsAsync().ConfigureAwait(continueOnCapturedContext: false);
			}
			return await DriveCycleDatabase.Instance.Connection.ExecuteAsync("DELETE FROM cars;").ConfigureAwait(continueOnCapturedContext: false);
		}
		finally
		{
			_writeGate.Release();
		}
	}

	public async Task<bool> ExistsCarAsync(long id)
	{
		await InitializeAsync().ConfigureAwait(continueOnCapturedContext: false);
		int num = await DriveCycleDatabase.Instance.Connection.ExecuteScalarAsync<int>("SELECT COUNT(1) FROM cars WHERE id = ?;", new object[1] { id }).ConfigureAwait(continueOnCapturedContext: false);
		LifecycleLogger.Log($"CarRepository.ExistsCarAsync: id={id}, count={num}", "ExistsCarAsync", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\DriveCyclesV2\\DB\\CarRepository.cs", 240, writeToLog: true);
		return num > 0;
	}

	public async Task<int> EnsureCarsIntegrityAsync()
	{
		await InitializeAsync().ConfigureAwait(continueOnCapturedContext: false);
		await _writeGate.WaitAsync().ConfigureAwait(continueOnCapturedContext: false);
		try
		{
			SQLiteAsyncConnection connection = DriveCycleDatabase.Instance.Connection;
			int addedCount = 0;
			await connection.RunInTransactionAsync((SQLiteConnection inner) =>
			{
				string text = Translate.GetString("Garage_MY_CAR");
				int year = DateTime.Now.Year;
				string text2 = "";
				foreach (long item in inner.QueryScalars<long>("SELECT DISTINCT car_id FROM trips WHERE car_id > 0;", Array.Empty<object>()))
				{
					int num = inner.Execute("INSERT OR IGNORE INTO cars(id, name, year, settings_string)\r\n                              VALUES(?, ?, ?, ?);", item, $"{text} #{item}", year, text2);
					addedCount += num;
				}
				long currentCarId = SharedSettings.Current.CurrentCarId;
				if (currentCarId > 0)
				{
					int num2 = inner.Execute("INSERT OR IGNORE INTO cars(id, name, year, settings_string)\r\n                              VALUES(?, ?, ?, ?);", currentCarId, text + " (#" + currentCarId.ToString("X") + ")", year, text2);
					addedCount += num2;
				}
			}).ConfigureAwait(continueOnCapturedContext: false);
			LifecycleLogger.Log($"CarRepository.EnsureCarsIntegrityAsync added {addedCount} missing cars", "EnsureCarsIntegrityAsync", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\DriveCyclesV2\\DB\\CarRepository.cs", 303, writeToLog: true);
			return addedCount;
		}
		catch (Exception ex)
		{
			LifecycleLogger.Log("CarRepository.EnsureCarsIntegrityAsync Exception=" + ex.ToString(), "EnsureCarsIntegrityAsync", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\DriveCyclesV2\\DB\\CarRepository.cs", 312, writeToLog: true);
			return 0;
		}
		finally
		{
			_writeGate.Release();
		}
	}
}
