using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using CarScannerMaui.Common;
using CarScannerMaui.Dashboard.ProxySettings;
using CarScannerMaui.OBD2;
using CarScannerMaui.OBD2.PIDS;
using CarScannerMaui.Settings;
using Newtonsoft.Json;

namespace CarScannerMaui.ViewModels;

public class CustomPIDViewModel
{
	public enum CustomModelType
	{
		Custom,
		Profile,
		DisabledProfile
	}

	private CustomModelType CurrentModelType;

	private const int PROFILE_IDS = 10000000;

	private static CustomPIDViewModel _DisabledProfile;

	private static CustomPIDViewModel _CurrentCustom;

	private static CustomPIDViewModel _CurrentProfile;

	private ObservableCollection<CustomPID> _PidCollection;

	private object load_lock = new object();

	private LongOperationManager loadManager = new LongOperationManager();

	public bool Loaded { get; private set; }

	public static CustomPIDViewModel DisabledProfile
	{
		get
		{
			if (_DisabledProfile == null)
			{
				_DisabledProfile = new CustomPIDViewModel(CustomModelType.DisabledProfile);
			}
			return _DisabledProfile;
		}
	}

	public static CustomPIDViewModel CurrentCustom
	{
		get
		{
			if (_CurrentCustom == null)
			{
				_CurrentCustom = new CustomPIDViewModel(CustomModelType.Custom);
			}
			return _CurrentCustom;
		}
	}

	public static CustomPIDViewModel CurrentProfile
	{
		get
		{
			if (_CurrentProfile == null)
			{
				_CurrentProfile = new CustomPIDViewModel(CustomModelType.Profile);
			}
			return _CurrentProfile;
		}
	}

	public ObservableCollection<CustomPID> PidCollection => _PidCollection;

	public static void CheckIdIntegrity()
	{
		List<CustomPID> list = CurrentProfile.PidCollection.Where((CustomPID customPID) => customPID.Id < 10000000).ToList();
		int num = ((list.Count > 0) ? list.Max((CustomPID customPID) => customPID.Id) : 0);
		int num2 = ((CurrentCustom.PidCollection.Count > 0) ? CurrentCustom.PidCollection.Max((CustomPID customPID) => customPID.Id) : 0);
		if (SharedSettings.Current.CustomPidLastId >= 10000000)
		{
			SharedSettings.Current.CustomPidLastId = 100000;
		}
		bool flag = false;
		CustomPID[] array = CurrentCustom.PidCollection.Where((CustomPID customPID) => customPID.Id >= 10000000).ToArray();
		if (array.Length != 0)
		{
			FixCustomPidTooHighIds(array);
			flag = true;
		}
		List<CustomPID> list2 = list.Concat(CurrentCustom.PidCollection).ToList();
		for (int num3 = 0; num3 < list2.Count; num3++)
		{
			int id = list2[num3].Id;
			for (int num4 = 0; num4 < list2.Count; num4++)
			{
				if (num3 != num4)
				{
					int id2 = list2[num4].Id;
					if (id == id2 || id2 < 1001)
					{
						SharedSettings.Current.CustomPidLastId++;
						list2[num4].Id = SharedSettings.Current.CustomPidLastId;
						flag = true;
					}
				}
			}
		}
		if (flag)
		{
			CurrentProfile.Save();
			CurrentCustom.Save();
		}
	}

	public static bool RemoveNulls<T>(ObservableCollection<T> collection) where T : class
	{
		if (collection == null)
		{
			return false;
		}
		bool result = false;
		try
		{
			for (int num = collection.Count - 1; num >= 0; num--)
			{
				if (collection[num] == null)
				{
					collection.RemoveAt(num);
					result = true;
				}
			}
		}
		catch (Exception)
		{
		}
		return result;
	}

	public static void EnsureUniqueIds()
	{
		ObservableCollection<CustomPID> observableCollection = CurrentCustom?.PidCollection;
		ObservableCollection<CustomPID> observableCollection2 = CurrentProfile?.PidCollection;
		if (observableCollection == null || observableCollection2 == null)
		{
			return;
		}
		bool flag = false;
		bool flag2 = false;
		flag = RemoveNulls(observableCollection);
		flag2 = RemoveNulls(observableCollection2);
		int num = (from customPID3 in observableCollection
			where customPID3 != null
			select customPID3.Id).DefaultIfEmpty(0).Max();
		int num2 = (from customPID3 in observableCollection2
			where customPID3 != null
			select customPID3.Id).DefaultIfEmpty(0).Max();
		HashSet<int> hashSet = new HashSet<int>((observableCollection.Count + observableCollection2.Count) * 2);
		foreach (CustomPID item in observableCollection2)
		{
			if (item != null)
			{
				hashSet.Add(item.Id);
			}
		}
		HashSet<int> hashSet2 = new HashSet<int>(observableCollection2.Count * 2);
		for (int num3 = 0; num3 < observableCollection2.Count; num3++)
		{
			CustomPID customPID = observableCollection2[num3];
			if (customPID != null && !hashSet2.Add(customPID.Id))
			{
				int num4 = SafeNextFreeId(++num2, hashSet);
				if (customPID.Id != num4)
				{
					customPID.Id = num4;
					flag2 = true;
				}
				hashSet.Add(num4);
				hashSet2.Add(num4);
			}
		}
		foreach (CustomPID item2 in observableCollection2)
		{
			if (item2 != null)
			{
				hashSet.Add(item2.Id);
			}
		}
		HashSet<int> hashSet3 = new HashSet<int>(observableCollection.Count * 2);
		for (int num5 = 0; num5 < observableCollection.Count; num5++)
		{
			CustomPID customPID2 = observableCollection[num5];
			bool flag3 = !hashSet3.Add(customPID2.Id);
			bool flag4 = hashSet.Contains(customPID2.Id);
			if (!flag3 && !flag4)
			{
				hashSet.Add(customPID2.Id);
				continue;
			}
			int num6 = SafeNextFreeId(num + 1, hashSet);
			if (customPID2.Id != num6)
			{
				customPID2.Id = num6;
				flag = true;
			}
			num = ((num6 > num) ? num6 : num);
			hashSet.Add(num6);
			hashSet3.Add(num6);
		}
		if (flag)
		{
			SharedSettings.Current.CustomPidLastId = num;
			CurrentCustom.Save();
		}
		if (flag2)
		{
			CurrentProfile.Save();
		}
	}

	private static int SafeNextFreeId(int start, HashSet<int> used)
	{
		if (start < 0)
		{
			start = 0;
		}
		int num;
		for (num = start; used.Contains(num); num++)
		{
			if (num != int.MaxValue)
			{
				continue;
			}
			num = 0;
			while (used.Contains(num))
			{
				num++;
				if (num == start)
				{
					throw new InvalidOperationException("Не найден свободный ID.");
				}
			}
			break;
		}
		return num;
	}

	private static void FixCustomPidTooHighIds(CustomPID[] user_pids_with_high_id)
	{
		if (user_pids_with_high_id == null || user_pids_with_high_id.Length == 0)
		{
			return;
		}
		string dashboard = SharedSettings.Current.Dashboard;
		List<ProxyPage> list = null;
		try
		{
			list = Json.DeserializeObject<List<ProxyPage>>(dashboard);
		}
		catch (Exception)
		{
		}
		string[] array = SharedSettings.Current.LastCarAvailableSensors.Split(new char[1] { ';' }, StringSplitOptions.RemoveEmptyEntries);
		LiveDataPageSettings liveDataPageSettings = LiveDataPageSettings.Load();
		string[] array2 = SharedSettings.Current.MultiPidsSelected.Split(new char[1] { ';' }, StringSplitOptions.RemoveEmptyEntries);
		foreach (CustomPID obj in user_pids_with_high_id)
		{
			int id = obj.Id;
			int num2 = ++SharedSettings.Current.CustomPidLastId;
			string text = id.ToString();
			string text2 = num2.ToString();
			obj.Id = num2;
			if (list != null)
			{
				foreach (ProxyPage item in list)
				{
					foreach (ProxyItem item2 in item.Items)
					{
						if (item2.PID_Id == id)
						{
							item2.PID_Id = num2;
						}
					}
				}
			}
			if (liveDataPageSettings.PIDId0 == id)
			{
				liveDataPageSettings.PIDId0 = num2;
			}
			if (liveDataPageSettings.PIDId1 == id)
			{
				liveDataPageSettings.PIDId1 = num2;
			}
			if (liveDataPageSettings.PIDId2 == id)
			{
				liveDataPageSettings.PIDId2 = num2;
			}
			if (liveDataPageSettings.PIDId3 == id)
			{
				liveDataPageSettings.PIDId3 = num2;
			}
			for (int num3 = 0; num3 < array.Length; num3++)
			{
				if (array[num3] == text)
				{
					array[num3] = text2;
				}
			}
			for (int num4 = 0; num4 < array2.Length; num4++)
			{
				if (array2[num4] == text)
				{
					array2[num4] = text2;
				}
			}
		}
		if (list != null)
		{
			SharedSettings.Current.Dashboard = JsonConvert.SerializeObject(list);
		}
		StringBuilder stringBuilder = new StringBuilder(array.Length * 2);
		string[] array3 = array;
		foreach (string value in array3)
		{
			stringBuilder.Append(value);
			stringBuilder.Append(';');
		}
		SharedSettings.Current.LastCarAvailableSensors = stringBuilder.ToString();
		new StringBuilder(array2.Length * 2);
		array3 = array2;
		foreach (string value2 in array3)
		{
			stringBuilder.Append(value2);
			stringBuilder.Append(';');
		}
		SharedSettings.Current.MultiPidsSelected = stringBuilder.ToString();
		liveDataPageSettings.Save();
	}

	public CustomPIDViewModel(CustomModelType modelType)
	{
		_PidCollection = new ObservableCollection<CustomPID>();
		if (modelType == CustomModelType.Custom)
		{
			PidCollection.CollectionChanged += CustomPidCollection_CollectionChanged;
		}
		CurrentModelType = modelType;
	}

	private void CustomPidCollection_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		if ((e.Action != NotifyCollectionChangedAction.Add && e.Action != NotifyCollectionChangedAction.Replace) || e.NewItems == null)
		{
			return;
		}
		foreach (object newItem in e.NewItems)
		{
			CustomPID customPID = newItem as CustomPID;
			if (customPID.Id < 1001)
			{
				SharedSettings.Current.CustomPidLastId++;
				customPID.Id = SharedSettings.Current.CustomPidLastId;
			}
		}
	}

	public void Save()
	{
		string text = Json.SerializeObject(PidCollection);
		if (CurrentModelType == CustomModelType.Custom)
		{
			SharedSettings.Current.CustomPIDsCollection = text;
		}
		else if (CurrentModelType == CustomModelType.Profile)
		{
			SharedSettings.Current.ProfilePIDsCollection = text;
		}
		else if (CurrentModelType == CustomModelType.DisabledProfile)
		{
			SharedSettings.Current.DisabledProfilePIDsCollection = text;
		}
		App.OBDReader?.CurrentCarData?.ClearFindCache();
	}

	private Task LoadSafeAsync()
	{
		return loadManager.StartOrJoinAsync((CancellationToken ct) => Task.Run(() =>
		{
			a();
		}));
	}

	private void LoadSafe()
	{
		LoadSafeAsync().GetAwaiter().GetResult();
	}

	[BabelProtect]
	private void a()
	{
		object obj = load_lock;
		bool lockTaken = false;
		try
		{
			Monitor.Enter(obj, ref lockTaken);
			try
			{
				PidCollection.Clear();
				string empty = string.Empty;
				if (CurrentModelType == CustomModelType.Custom || 1 == 0)
				{
					empty = SharedSettings.Current.CustomPIDsCollection;
				}
				else
				{
					empty = ((CurrentModelType != CustomModelType.Profile) ? SharedSettings.Current.DisabledProfilePIDsCollection : SharedSettings.Current.ProfilePIDsCollection);
				}
				if (!string.IsNullOrEmpty(empty) || 1 == 0)
				{
					IEnumerator<CustomPID> enumerator = Json.DeserializeObject<ObservableCollection<CustomPID>>(empty).GetEnumerator();
					try
					{
						while (enumerator.MoveNext() ? true : false)
						{
							CustomPID current = enumerator.Current;
							try
							{
								if (current != null)
								{
									if (CurrentModelType == CustomModelType.Profile)
									{
										current.IsFormulaHidden = true;
									}
									PidCollection.Add(current);
									current.IsAvailable = true;
								}
							}
							catch (Exception)
							{
							}
						}
					}
					finally
					{
						if (enumerator != null && 0 == 0)
						{
							enumerator.Dispose();
						}
					}
				}
			}
			catch (Exception ex2)
			{
				PCLDebugStream.CurrentInstance?.WriteLineAsync(af.a(22542) + ex2.ToString());
			}
			Loaded = true;
		}
		finally
		{
			if (lockTaken && 0 == 0)
			{
				Monitor.Exit(obj);
			}
		}
	}

	public void AddFromString(string jsondata)
	{
		if (string.IsNullOrEmpty(jsondata))
		{
			return;
		}
		try
		{
			foreach (CustomPID item in Json.DeserializeObject<ObservableCollection<CustomPID>>(jsondata))
			{
				PidCollection.Add(item);
			}
		}
		catch (Exception ex)
		{
			throw ex;
		}
	}

	private string FormulaFix_ReplaceTorqueGetBit(string s)
	{
		try
		{
			int num = s.IndexOf('{');
			if (num < 0)
			{
				return s;
			}
			int num2 = s.IndexOf(':', num);
			if (num2 < 0)
			{
				return s;
			}
			int num3 = s.IndexOf('}', num2);
			if (num3 < 0)
			{
				return s;
			}
			if (num >= 0 && num2 >= 0 && num3 >= 0)
			{
				string text = s.Substring(num + 1, num2 - (num + 1));
				string text2 = s.Substring(num2 + 1, num3 - 1 - num2);
				string text3 = "GetBit(" + text + "," + text2 + ")";
				if (num > 0)
				{
					text3 = s.Substring(0, num) + text3;
				}
				if (num3 < s.Length - 1)
				{
					text3 += s.Substring(num3 + 1);
				}
				s = FormulaFix_ReplaceTorqueGetBit(text3);
				return s;
			}
			return s;
		}
		catch
		{
			return s;
		}
	}

	internal void Unload()
	{
		Loaded = false;
	}

	internal static void ReloadAll()
	{
		CurrentProfile.Loaded = false;
		CurrentProfile.a();
		DisabledProfile.Loaded = false;
		DisabledProfile.a();
		CurrentCustom.Loaded = false;
		CurrentCustom.a();
		foreach (CustomPID item in CurrentProfile.PidCollection)
		{
			try
			{
				item.ReloadFormula();
			}
			catch (Exception)
			{
			}
		}
		foreach (CustomPID item2 in CurrentCustom.PidCollection)
		{
			try
			{
				item2.ReloadFormula();
			}
			catch (Exception)
			{
			}
		}
	}

	internal static void LoadAllSafe()
	{
		bool flag = false;
		if (!CurrentProfile.Loaded)
		{
			flag = true;
			CurrentProfile.LoadSafe();
		}
		if (!DisabledProfile.Loaded)
		{
			DisabledProfile.LoadSafe();
		}
		if (!CurrentCustom.Loaded)
		{
			flag = true;
			CurrentCustom.LoadSafe();
		}
		if (!flag)
		{
			return;
		}
		EnsureUniqueIds();
		foreach (CustomPID item in CurrentProfile.PidCollection)
		{
			try
			{
				item.ReloadFormula();
			}
			catch (Exception)
			{
			}
		}
		foreach (CustomPID item2 in CurrentCustom.PidCollection)
		{
			try
			{
				item2.ReloadFormula();
			}
			catch (Exception)
			{
			}
		}
	}

	internal static async Task LoadAllSafeAsync()
	{
		bool shouldReloadPids = false;
		if (!CurrentProfile.Loaded)
		{
			shouldReloadPids = true;
			await CurrentProfile.LoadSafeAsync();
		}
		if (!DisabledProfile.Loaded)
		{
			await DisabledProfile.LoadSafeAsync();
		}
		if (!CurrentCustom.Loaded)
		{
			shouldReloadPids = true;
			await CurrentCustom.LoadSafeAsync();
		}
		if (!shouldReloadPids)
		{
			return;
		}
		EnsureUniqueIds();
		foreach (CustomPID item in CurrentProfile.PidCollection)
		{
			try
			{
				item.ReloadFormula();
			}
			catch (Exception)
			{
			}
		}
		foreach (CustomPID item2 in CurrentCustom.PidCollection)
		{
			try
			{
				item2.ReloadFormula();
			}
			catch (Exception)
			{
			}
		}
	}
}
