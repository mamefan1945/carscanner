using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using CarScannerMaui.Coding.DB;
using CarScannerMaui.Common;
using CarScannerMaui.OBD2;
using CarScannerMaui.OBD2.PIDS;
using CarScannerMaui.PlatformAdapters;
using CarScannerMaui.Settings;
using Newtonsoft.Json;
using Newtonsoft.Json.Bson;

namespace CarScannerMaui.Coding;

public class CodingLogItem : INotifyPropertyChanged
{
	public enum CodingTypes
	{
		MQB,
		KWP2000,
		TOYOTA,
		UDS,
		HyundaiKiaUDS,
		CustomizableCodingTemplate,
		MQBParametrizeBase,
		MQBCustomizableMode22Coding
	}

	private bool _Selected;

	public static MQBAdaptationOption RestoreBackupOption = new MQBAdaptationOption(Translate.GetString("coding_Restored"), "UNDO");

	private static object lock_object = new object();

	public bool IsVisible { get; set; } = true;

	public CodingTypes Type { get; set; }

	public string VIN { get; set; }

	public string Title { get; set; }

	public long Timestamp { get; set; }

	[JsonIgnore]
	public string Date => new DateTime(Timestamp).ToString();

	public string Address { get; set; }

	public string OldData { get; set; }

	public string NewData { get; set; }

	public string Password { get; set; }

	public string UserFriendlyValue { get; set; }

	public string RequestHeader { get; set; }

	public string ResponseHeader { get; set; }

	public string PreReadCommands { get; set; } = "";

	public string PostWriteCommands { get; set; } = "";

	public string PreWriteCommands { get; set; } = "";

	public string OpenSessionCommand { get; set; } = "";

	public string CloseSessionCommand { get; set; } = "";

	public string ResetECUCommand { get; set; } = "";

	public string ATST { get; set; } = "96";

	[JsonIgnore]
	public bool HasAdditionalGeneratedInfo { get; set; }

	[JsonIgnore]
	public string AdditionalGeneratedInfo { get; set; }

	[JsonIgnore]
	public bool Selected
	{
		get
		{
			return _Selected;
		}
		set
		{
			_Selected = value;
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("Selected"));
		}
	}

	public Dictionary<string, string> Values { get; private set; } = new Dictionary<string, string>();

	public event PropertyChangedEventHandler? PropertyChanged;

	public CodingLogItem()
	{
	}

	public CodingLogItem(CodingTypes Type, long Timestamp, string Title, string UserFriendlyValue, string Address, string OldData, string NewData, string Password, string RequestHeader, string ResponseHeader, string VIN, string openSessionCommand = "", string preWriteCommands = "", string afterWriteCommands = "", string atst = "96", string preReadCommands = "")
	{
		this.Address = Address;
		this.Title = Title;
		this.Type = Type;
		this.OldData = OldData;
		this.NewData = NewData;
		this.Password = Password;
		this.RequestHeader = RequestHeader;
		this.ResponseHeader = ResponseHeader;
		this.Timestamp = Timestamp;
		this.UserFriendlyValue = UserFriendlyValue;
		this.VIN = VIN;
		OpenSessionCommand = openSessionCommand;
		PreWriteCommands = preWriteCommands;
		PostWriteCommands = afterWriteCommands;
		PreReadCommands = preReadCommands;
		ATST = atst;
	}

	private void SetAdditionalInfo()
	{
		if (Type != CodingTypes.MQB)
		{
			return;
		}
		int result = 0;
		if (OldData != null && NewData != null && OldData.Length == 32 && NewData.Length == 32 && int.TryParse(Address, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out result) && result >= 1360 && result <= 1411)
		{
			try
			{
				AdditionalGeneratedInfo = MQB_LightConfiguration.GetTextDifference(Address, OldData, NewData);
				HasAdditionalGeneratedInfo = true;
			}
			catch (Exception)
			{
				HasAdditionalGeneratedInfo = false;
			}
		}
	}

	public ICodingContainer ToMQBAdaptationTemplate()
	{
		if (string.IsNullOrEmpty(ResponseHeader))
		{
			ResponseHeader = CAN11bitHelper.GetPossibleResponseHeader(RequestHeader, "Audi", null);
		}
		return new MQBEasyCodingItem(CodingGroup.Other, Title, "", Address, RequestHeader, ResponseHeader, Password, "", (byte[] data, string value, MQBEasyCodingItem codingItem) => BitHelpers.ConvertHexToBytesX(OldData), (byte[] data, MQBEasyCodingItem codingItem) => (data != null) ? BitHelpers.ByteArrayToHexString(data) : "", RestoreBackupOption);
	}

	public static void SaveLogItems(IEnumerable<CodingLogItem> items)
	{
		lock (lock_object)
		{
			Random rnd = new Random();
			items = (from codingLogItem in items.ToArray()
				orderby rnd.Next()
				select codingLogItem).ToArray();
			try
			{
				using FileStream fileStream = File.Open(FileSystemHelper.GetLocalFilePathXF("coding.bak"), FileMode.Create);
				using Stream stream = PlatformHelper.CommonService.GetShiftStream2(fileStream);
				using BsonWriter bsonWriter = new BsonWriter(stream);
				new JsonSerializer().Serialize(bsonWriter, items);
				bsonWriter.Flush();
				stream.Flush();
				fileStream.Flush();
			}
			catch (Exception)
			{
			}
			if (!OperatingSystem.IsAndroid())
			{
				return;
			}
			try
			{
				string externalStoragePath = FileSystemHelper.ExternalStoragePath;
				if (externalStoragePath == null || !Directory.Exists(externalStoragePath))
				{
					return;
				}
				using FileStream fileStream2 = File.Open(Path.Combine(externalStoragePath, "coding.bak"), FileMode.Create);
				using Stream stream2 = PlatformHelper.CommonService.GetShiftStream2(fileStream2);
				using BsonWriter bsonWriter2 = new BsonWriter(stream2);
				new JsonSerializer().Serialize(bsonWriter2, items);
				bsonWriter2.Flush();
				stream2.Flush();
				fileStream2.Flush();
			}
			catch (Exception)
			{
			}
		}
	}

	internal ICodingContainer ToMQBParametrizeBase()
	{
		MQBParametrizeBase mQBParametrizeBase = new MQBParametrizeBase
		{
			Name = Title,
			Description = "",
			InnerDescription = "",
			Translations = new ObservableCollection<TranslationItem>(),
			ValueType = AdaptationValueTypes.MQBParametrizeDump,
			Address = int.Parse(Address, NumberStyles.HexNumber, CultureInfo.InvariantCulture.NumberFormat),
			ATST = ATST,
			Password = Password,
			RequestHeader = RequestHeader,
			ResponseHeader = ResponseHeader,
			PreReadCommands = OpenSessionCommand,
			PreWriteCommands = PreWriteCommands,
			PostWriteCommands = PostWriteCommands
		};
		if (Values != null)
		{
			mQBParametrizeBase.AddressFormatLength = int.Parse(Values["AddressFormatLength"], NumberStyles.HexNumber, CultureInfo.InvariantCulture.NumberFormat);
			mQBParametrizeBase.DataLengthFormatLength = int.Parse(Values["DataLengthFormatLength"], NumberStyles.HexNumber, CultureInfo.InvariantCulture.NumberFormat);
			mQBParametrizeBase.DataLength = int.Parse(Values["DataLength"], NumberStyles.HexNumber, CultureInfo.InvariantCulture.NumberFormat);
		}
		return mQBParametrizeBase;
	}

	internal ICodingContainer ToMQBCustomizableMode22Coding()
	{
		return new MQBCustomizableMode22Coding
		{
			Name = Title,
			Description = "",
			InnerDescription = "",
			Translations = new ObservableCollection<TranslationItem>(),
			ValueType = AdaptationValueTypes.InputHexDataType,
			Address = Address,
			ATST = ATST,
			Password = Password,
			RequestHeader = RequestHeader,
			ResponseHeader = ResponseHeader,
			PreReadCommands = OpenSessionCommand,
			PreWriteCommands = PreWriteCommands,
			PostWriteCommands = PostWriteCommands
		};
	}

	internal ICodingContainer ToCustomizableCodingTemplate()
	{
		CustomizableCodingTemplate customizableCodingTemplate = new CustomizableCodingTemplate
		{
			UID = new Random().Next(),
			Name = Title,
			Description = "",
			InnerDescription = "",
			Translations = new ObservableCollection<TranslationItem>(),
			ValueType = AdaptationValueTypes.InputHexDataType,
			WriteModeAndAddress = Address,
			RequestHeader = RequestHeader,
			ResponseHeader = ResponseHeader,
			OpenSessionCommand = OpenSessionCommand,
			CloseSessionCommand = CloseSessionCommand,
			ATST = ATST,
			Password = Password,
			MakeChangesToInitialData = false,
			PreWriteCommands = PreWriteCommands,
			PostWriteCommands = PostWriteCommands,
			PreReadCommands = PreReadCommands
		};
		if (Values != null && Values.Count > 0)
		{
			foreach (KeyValuePair<string, string> value2 in Values)
			{
				try
				{
					string key = value2.Key;
					string value = value2.Value;
					PropertyInfo property = customizableCodingTemplate.GetType().GetProperty(key);
					if (property.PropertyType == typeof(string))
					{
						property.SetValue(customizableCodingTemplate, value);
					}
					else if (property.PropertyType == typeof(int))
					{
						int num = int.Parse(value);
						property.SetValue(customizableCodingTemplate, num);
					}
					else if (property.PropertyType == typeof(bool))
					{
						bool flag = bool.Parse(value);
						property.SetValue(customizableCodingTemplate, flag);
					}
				}
				catch (Exception)
				{
				}
			}
		}
		string selectedBrand = SharedSettings.Current.SelectedBrand;
		if (string.IsNullOrEmpty(customizableCodingTemplate.OpenSessionCommand))
		{
			switch (selectedBrand)
			{
			case "Renault":
			case "Dacia":
			case "Lada":
			case "VAZ":
			case "Лада":
			case "ВАЗ":
				if (string.IsNullOrEmpty(customizableCodingTemplate.OpenSessionCommand))
				{
					customizableCodingTemplate.OpenSessionCommand = "10C0";
				}
				break;
			}
		}
		try
		{
			if (CAN11bitHelper.GetPossibleResponseHeader(RequestHeader, "Audi", null) == ResponseHeader && UserFriendlyValue == "BACKUP" && Values.Count == 0 && Address.Length == 4)
			{
				return ToMQBAdaptationTemplate();
			}
		}
		catch (Exception)
		{
		}
		return customizableCodingTemplate;
	}

	internal ICodingContainer ToToyotaCoding()
	{
		return new ToyotaCoding(new Random().Next(), Title, "", "", "", new TranslationItem[0], AdaptationValueTypes.InputHexDataType, Address, RequestHeader, ResponseHeader, 0, 1, 1.0, 0.0, IsSigned: false, ReversedByteSet: false, RequiresPro: false, new MQBAdaptationOption[1] { RestoreBackupOption });
	}

	internal ICodingContainer ToKWP2000Coding()
	{
		return new KWP2000Coding(new Random().Next(), Title, "", "", "", new TranslationItem[0], AdaptationValueTypes.InputHexDataType, Address, RequestHeader, ResponseHeader, 0, 1, 1.0, 0.0, IsSigned: false, ReversedByteSet: false, RequiresPro: false, new MQBAdaptationOption[1] { RestoreBackupOption });
	}

	internal ICodingContainer ToUDSCoding()
	{
		return new UDSCoding(new Random().Next(), Title, "", "", "", new TranslationItem[0], AdaptationValueTypes.InputHexDataType, Address, RequestHeader, ResponseHeader, 0, 1, 1.0, 0.0, IsSigned: false, ReversedByteSet: false, RequiresPro: false, new MQBAdaptationOption[1] { RestoreBackupOption });
	}

	internal ICodingContainer ToHyundaiKiaUDSCoding()
	{
		return new HyundaiKiaUDSCoding(new Random().Next(), Title, "", "", "", new TranslationItem[0], AdaptationValueTypes.InputHexDataType, Address, RequestHeader, ResponseHeader, 0, 1, 1.0, 0.0, IsSigned: false, ReversedByteSet: false, RequiresPro: false, new MQBAdaptationOption[1] { RestoreBackupOption });
	}

	public static void RecordToLog(IEnumerable<CodingLogItem> items)
	{
		List<CodingLogItem> collection = LoadLogItems();
		List<CodingLogItem> list = items.ToList();
		list.AddRange(collection);
		SaveLogItems(list);
	}

	public static void RecordToLog(string Title, string UserFriendlyValue, CodingTypes Type, string Address, string OldData, string NewData, string Password, string RequestHeader, string ResponseHeader, string openSessionCommand = "", string preWriteCommands = "", string afterWriteCommands = "", string atst = "96", Dictionary<string, string>? dict = null, string preReadCommands = "")
	{
		string vIN = "";
		if (App.OBDReader.CarInfoModel != null && App.OBDReader.CarInfoModel.IsVINAvailable && !string.IsNullOrEmpty(App.OBDReader.CarInfoModel.VIN))
		{
			vIN = App.OBDReader.CarInfoModel.VIN;
		}
		CodingLogItem codingLogItem = new CodingLogItem(Type, DateTimeNowHelper.NowSafe.Ticks, Title, UserFriendlyValue, Address, OldData, NewData, Password, RequestHeader, ResponseHeader, vIN, openSessionCommand, preWriteCommands, afterWriteCommands, atst, preReadCommands);
		if (dict != null)
		{
			codingLogItem.Values = dict;
		}
		List<CodingLogItem> list = LoadLogItems();
		list.Insert(0, codingLogItem);
		SaveLogItems(list);
	}

	public static List<CodingLogItem> LoadLogItems()
	{
		HashSet<CodingLogItem> hashSet = new HashSet<CodingLogItem>();
		lock (lock_object)
		{
			string localFilePath = FileSystemHelper.GetLocalFilePath("coding.bak");
			LoadFromFileToHashSet(hashSet, localFilePath);
			if (OperatingSystem.IsIOS())
			{
				string localFilePath2 = FileSystemHelper.GetLocalFilePath("coding.bak");
				localFilePath = FileSystemHelper.GetLocalFilePathXF("coding.bak");
				LoadFromFileToHashSet(hashSet, localFilePath);
				try
				{
					File.Delete(localFilePath2);
				}
				catch
				{
				}
				try
				{
					SaveLogItems(hashSet);
				}
				catch
				{
				}
			}
			if (OperatingSystem.IsAndroid())
			{
				try
				{
					string externalStoragePath = FileSystemHelper.ExternalStoragePath;
					if (externalStoragePath != null && Directory.Exists(externalStoragePath) && PlatformHelper.DroidService.Android_OS_Environment_MediaMounted.Equals(PlatformHelper.DroidService.Android_OS_Environment_ExternalStorageState))
					{
						string local_file_path = Path.Combine(externalStoragePath, "coding.bak");
						LoadFromFileToHashSet(hashSet, local_file_path);
					}
				}
				catch (Exception)
				{
				}
			}
		}
		List<CodingLogItem> list = hashSet.OrderByDescending((CodingLogItem codingLogItem) => codingLogItem.Timestamp).ToList();
		foreach (CodingLogItem item in list)
		{
			if (item.Type != CodingTypes.MQB)
			{
				continue;
			}
			if (item.Title != null && item.Address != null && !item.Title.Contains(item.Address))
			{
				item.Title = item.Title + " [$" + item.Address + "]";
			}
			if (item.Title != null && item.Title.Contains("[$0600]"))
			{
				item.Title = item.Title.Replace("[$0600]", "[$LC]");
			}
			if (item.Title != null && !string.IsNullOrEmpty(item.RequestHeader))
			{
				string unitIdFromRequestHeader = VagUnitHelper.GetUnitIdFromRequestHeader(item.RequestHeader);
				if (!string.IsNullOrEmpty(unitIdFromRequestHeader))
				{
					string text = "[U:" + unitIdFromRequestHeader + "]";
					if (!item.Title.Contains(text))
					{
						int num = item.Title.IndexOf("[$");
						if (num >= 0)
						{
							item.Title = item.Title.Substring(0, num) + text + item.Title.Substring(num);
						}
					}
				}
			}
			if (item.Title.IndexOf("[$LC]") >= 0 && Regex.Matches(item.Title, "[$LC]").Count > 1)
			{
				item.Title = item.Title.Replace("[$LC]", "").Trim() + " [$LC]";
			}
			item.SetAdditionalInfo();
		}
		return list;
	}

	private static void LoadFromFileToHashSet(HashSet<CodingLogItem> result, string local_file_path)
	{
		if (!File.Exists(local_file_path))
		{
			return;
		}
		using Stream stream = File.Open(local_file_path, FileMode.Open);
		using Stream stream2 = PlatformHelper.CommonService.GetShiftStream2(stream);
		using BsonReader bsonReader = new BsonReader(stream2);
		try
		{
			bsonReader.ReadRootValueAsArray = true;
			List<CodingLogItem> list = new JsonSerializer().Deserialize<List<CodingLogItem>>(bsonReader);
			foreach (CodingLogItem item in list)
			{
				if (item.RequestHeader != null && item.RequestHeader.Length == 3 && item.Values != null && item.Values.ContainsKey("Protocol") && item.Values["Protocol"] == "7")
				{
					item.Values["Protocol"] = "6";
				}
			}
			foreach (CodingLogItem item2 in list)
			{
				try
				{
					if (!result.Contains(item2))
					{
						result.Add(item2);
					}
				}
				catch (Exception)
				{
				}
			}
		}
		catch (Exception)
		{
		}
	}

	public static async Task<List<CodingLogItem>> LoadLogItemsAsync()
	{
		return await Task.Run(() => LoadLogItems());
	}

	private static void AddLightConfigurationDescription(List<CodingLogItem> items)
	{
		foreach (CodingLogItem item in items)
		{
			if ((item.Type == CodingTypes.MQB || item.Type == CodingTypes.MQBCustomizableMode22Coding) && item.OldData != null && item.NewData != null)
			{
				_ = item.OldData.Length;
				_ = item.NewData.Length;
			}
		}
	}

	public override bool Equals(object? obj)
	{
		if (obj == null)
		{
			return false;
		}
		if (obj is CodingLogItem codingLogItem && Type == codingLogItem.Type && VIN == codingLogItem.VIN && Title == codingLogItem.Title && Timestamp == codingLogItem.Timestamp && Date == codingLogItem.Date && Address == codingLogItem.Address && OldData == codingLogItem.OldData && NewData == codingLogItem.NewData && Password == codingLogItem.Password && UserFriendlyValue == codingLogItem.UserFriendlyValue && RequestHeader == codingLogItem.RequestHeader && ResponseHeader == codingLogItem.ResponseHeader && _Selected == codingLogItem._Selected)
		{
			return Selected == codingLogItem.Selected;
		}
		return false;
	}

	public override int GetHashCode()
	{
		HashCode hashCode = default;
		hashCode.Add(Type);
		hashCode.Add(VIN);
		hashCode.Add(Title);
		hashCode.Add(Timestamp);
		hashCode.Add(Date);
		hashCode.Add(Address);
		hashCode.Add(OldData);
		hashCode.Add(NewData);
		hashCode.Add(Password);
		hashCode.Add(UserFriendlyValue);
		hashCode.Add(RequestHeader);
		hashCode.Add(ResponseHeader);
		hashCode.Add(_Selected);
		hashCode.Add(Selected);
		return hashCode.ToHashCode();
	}
}
