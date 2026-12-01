using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using CarScannerMaui.Common;
using CarScannerMaui.Settings;

namespace CarScannerMaui.ProfilesV2;

public class ProfileV2Model
{
	private readonly ProfileDatabaseV8 _db;

	private readonly List<OBDReaderProfileV2> _legacyLoaded = new List<OBDReaderProfileV2>();

	private static string _baseUrl = "https://node4.carscanner.info";

	private static bool _serverSelected;

	public ObservableCollection<string> Brands { get; } = new ObservableCollection<string>();

	public bool BrandsLoaded { get; private set; }

	public bool ProfilesLoaded { get; private set; }

	public ProfileV2Model()
	{
		_db = new ProfileDatabaseV8();
		foreach (string brandName in _db.BrandNames)
		{
			Brands.Add(brandName);
		}
		Brands.Add(Translate.GetString("profile_OtherBrand"));
		BrandsLoaded = true;
	}

	public List<ProfileCatalogFitmentV8> GetCatalogProfilesForBrandWithFilter(string brand, string filter, bool includeExperimental = false)
	{
		List<ProfileCatalogFitmentV8> source;
		if (brand == Translate.GetString("profile_OtherBrand"))
		{
			ProfileCatalogFitmentV8 profileCatalogFitmentV = _db.FindByAlias("f133a2bb2f1a44de97371e08c70f9ad9");
			source = ((profileCatalogFitmentV == null) ? new List<ProfileCatalogFitmentV8>() : new List<ProfileCatalogFitmentV8>
			{
				new ProfileCatalogFitmentV8
				{
					Brand = brand,
					Name = profileCatalogFitmentV.Name,
					Description = profileCatalogFitmentV.Description,
					Aliases = profileCatalogFitmentV.Aliases,
					Shard = profileCatalogFitmentV.Shard,
					IsExperimental = profileCatalogFitmentV.IsExperimental
				}
			});
		}
		else
		{
			source = _db.GetFitments(brand, includeExperimental);
		}
		string[] keywords = (filter ?? "").Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
		if (keywords.Length != 0)
		{
			source = source.Where((ProfileCatalogFitmentV8 profileCatalogFitmentV2) => keywords.All((string word) => profileCatalogFitmentV2.Name.Contains(word, StringComparison.OrdinalIgnoreCase) || (profileCatalogFitmentV2.Description ?? "").Contains(word, StringComparison.OrdinalIgnoreCase))).ToList();
		}
		IOrderedEnumerable<ProfileCatalogFitmentV8> source2 = source.OrderByDescending((ProfileCatalogFitmentV8 profileCatalogFitmentV2) => profileCatalogFitmentV2.Name == "OBD-II / EOBD");
		bool flag;
		switch (brand)
		{
		case "Nissan":
		case "Infiniti":
			return source2.ThenByDescending((ProfileCatalogFitmentV8 profileCatalogFitmentV2) => profileCatalogFitmentV2.Name.Contains("Consult", StringComparison.OrdinalIgnoreCase)).ThenByDescending((ProfileCatalogFitmentV8 profileCatalogFitmentV2) => profileCatalogFitmentV2.Name.StartsWith("OBD-II / EOBD", StringComparison.Ordinal)).ThenByDescending((ProfileCatalogFitmentV8 profileCatalogFitmentV2) => profileCatalogFitmentV2.Name.StartsWith("WWH-OBD", StringComparison.Ordinal))
				.ThenBy((ProfileCatalogFitmentV8 profileCatalogFitmentV2) => profileCatalogFitmentV2.Name)
				.ToList();
		case "Volvo":
			return (from profileCatalogFitmentV2 in source
				orderby profileCatalogFitmentV2.Name == "OBD-II / EOBD", profileCatalogFitmentV2.Name.StartsWith("WWH-OBD", StringComparison.Ordinal) descending, profileCatalogFitmentV2.Name
				select profileCatalogFitmentV2).ToList();
		case "Hyundai":
		case "Kia":
		case "Genesis":
			flag = true;
			break;
		default:
			flag = false;
			break;
		}
		if (flag)
		{
			return source2.ThenByDescending((ProfileCatalogFitmentV8 profileCatalogFitmentV2) => profileCatalogFitmentV2.Name.StartsWith("WWH-OBD", StringComparison.Ordinal)).ThenByDescending((ProfileCatalogFitmentV8 profileCatalogFitmentV2) => profileCatalogFitmentV2.Name.StartsWith("e-GMP:", StringComparison.Ordinal)).ThenBy((ProfileCatalogFitmentV8 profileCatalogFitmentV2) => profileCatalogFitmentV2.Name)
				.ToList();
		}
		return source2.ThenByDescending((ProfileCatalogFitmentV8 profileCatalogFitmentV2) => profileCatalogFitmentV2.Name.StartsWith("OBD-II / EOBD", StringComparison.Ordinal)).ThenByDescending((ProfileCatalogFitmentV8 profileCatalogFitmentV2) => profileCatalogFitmentV2.Name.StartsWith("WWH-OBD", StringComparison.Ordinal)).ThenBy((ProfileCatalogFitmentV8 profileCatalogFitmentV2) => profileCatalogFitmentV2.Name)
			.ToList();
	}

	public OBDReaderProfileV2 LoadTechnicalProfile(ProfileCatalogFitmentV8 selected)
	{
		return _db.LoadProfile(selected);
	}

	public ProfileCatalogFitmentV8? FindCatalogEntry(string? alias, string? brand = null, string? model = null)
	{
		return _db.FindByAlias(alias, brand, model);
	}

	public OBDReaderProfileV2? GetProfileForUpdate(string updateAlias)
	{
		ProfileCatalogFitmentV8 profileCatalogFitmentV = FindCatalogEntry(updateAlias, SharedSettings.Current.SelectedBrand, SharedSettings.Current.SelectedProfileV2Name);
		if (profileCatalogFitmentV != null)
		{
			return LoadTechnicalProfile(profileCatalogFitmentV);
		}
		return null;
	}

	public List<string> GetBrandsWithFilter(string filter)
	{
		string[] words = (filter ?? "").Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
		return Brands.Where((string brand) => words.All((string word) => brand.Contains(word, StringComparison.OrdinalIgnoreCase))).ToList();
	}

	public BrandCollection GetProfilesForBrandWithFilter(string brand, string filter)
	{
		List<ProfileCatalogFitmentV8> catalogProfilesForBrandWithFilter = GetCatalogProfilesForBrandWithFilter(brand, filter);
		return new BrandCollection(brand, catalogProfilesForBrandWithFilter.Select(LoadTechnicalProfile).ToList());
	}

	public void LoadProfiles(bool updateExperimental = false)
	{
		_legacyLoaded.Clear();
		foreach (string brandName in _db.BrandNames)
		{
			foreach (ProfileCatalogFitmentV8 fitment in _db.GetFitments(brandName, updateExperimental))
			{
				_legacyLoaded.Add(LoadTechnicalProfile(fitment));
			}
		}
		ProfilesLoaded = true;
	}

	public async Task LoadProfilesAsync()
	{
		await Task.Run(() =>
		{
			LoadProfiles();
		});
	}

	public static string GetInternalVersion()
	{
		return App.Version;
	}

	public static string GetUpdateVersion()
	{
		return ProfileV8UpdateService.GetUpdateVersion();
	}

	public static string GetCurrentVersion()
	{
		string updateVersion = GetUpdateVersion();
		if (string.IsNullOrWhiteSpace(updateVersion) || !ae.b(updateVersion, App.Version))
		{
			return App.Version;
		}
		return updateVersion;
	}

	private static async Task SelectBestServer()
	{
		if (_serverSelected)
		{
			return;
		}
		string[] source = new string[3] { "https://node5.carscanner.info", "https://node4.carscanner.info", "https://carscanner.am" };
		CancellationTokenSource cts = new CancellationTokenSource(TimeSpan.FromSeconds(10L));
		try
		{
			HttpClient client = new HttpClient
			{
				Timeout = TimeSpan.FromSeconds(8L)
			};
			try
			{
				List<Task<(string url, string result)>> tasks = source.Select(async (string text) =>
				{
					try
					{
						return (url: text, result: await client.GetStringAsync(text + "/profiles/ping.txt", cts.Token));
					}
					catch
					{
						return (url: text, result: "");
					}
				}).ToList();
				while (tasks.Count > 0)
				{
					Task<(string, string)> task = await Task.WhenAny(tasks);
					tasks.Remove(task);
					(string, string) tuple = await task;
					var (baseUrl, _) = tuple;
					if (tuple.Item2.Trim() == "ping-pong")
					{
						_baseUrl = baseUrl;
						_serverSelected = true;
						cts.Cancel();
						break;
					}
				}
			}
			finally
			{
				if (client != null)
				{
					((IDisposable)client).Dispose();
				}
			}
		}
		finally
		{
			if (cts != null)
			{
				((IDisposable)cts).Dispose();
			}
		}
	}

	private static async Task<(string Version, long Size)> ReadOnlineVersion()
	{
		await SelectBestServer();
		using MemoryStream ms = new MemoryStream();
		using CancellationTokenSource cts = new CancellationTokenSource(TimeSpan.FromSeconds(15L));
		await HttpDownloader.DownloadFileAsync(_baseUrl + "/profiles/" + App.Version + "/ver.txt", null, cts.Token, ms);
		ms.Position = 0L;
		using StreamReader reader = new StreamReader(ms);
		string version = (await reader.ReadLineAsync())?.Trim() ?? "";
		long.TryParse((await reader.ReadLineAsync())?.Trim(), out var result);
		return (Version: version, Size: result);
	}

	public static async Task<(bool, string)> CheckForOnlineUpdatesAvailables()
	{
		try
		{
			(string, long) tuple = await ReadOnlineVersion();
			return (ae.b(tuple.Item1, GetCurrentVersion()), tuple.Item1);
		}
		catch
		{
			return (false, "");
		}
	}

	private static async Task<bool> DownloadUpdate(IProgress<string>? progress, CancellationToken token)
	{
		_ = 1;
		try
		{
			(string, long) tuple = await ReadOnlineVersion();
			if (!ae.b(tuple.Item1, GetCurrentVersion()) || tuple.Item2 <= 0)
			{
				return false;
			}
			return await ProfileV8UpdateService.DownloadAsync(_baseUrl, tuple.Item1, tuple.Item2, progress, token);
		}
		catch (OperationCanceledException)
		{
			return false;
		}
		catch (Exception)
		{
			return false;
		}
	}

	public static void DeleteUpdated()
	{
		ProfileV8UpdateService.DeleteUpdated();
	}

	public static bool VerifyUpdated()
	{
		return ProfileV8UpdateService.VerifyUpdated();
	}

	public static async Task DoBackgroundUpdate()
	{
		ProfileV8UpdateService.EnsureStorageReady();
		TimeSpan timeSpan = new TimeSpan(Math.Max(0L, DateTimeNowHelper.NowSafe.Ticks - SharedSettings.Current.LastTimeDBUpdateChecked));
		TimeSpan timeSpan2 = TimeSpan.FromHours(12);
		if (timeSpan <= timeSpan2)
		{
			return;
		}
		if ((await CheckForOnlineUpdatesAvailables()).Item1)
		{
			bool flag = await DownloadUpdate(new Progress<string>(), CancellationToken.None);
			if (flag)
			{
				SharedSettings.Current.ForceProfileUpdateScheduled = true;
			}
			if (!flag)
			{
				return;
			}
		}
		SharedSettings.Current.LastTimeDBUpdateChecked = DateTimeNowHelper.NowSafe.Ticks;
	}
}
