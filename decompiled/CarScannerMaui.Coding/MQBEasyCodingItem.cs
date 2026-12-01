using System;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using CarScannerMaui.Coding.DB;
using CarScannerMaui.Common;
using CarScannerMaui.OBD2;

namespace CarScannerMaui.Coding;

public class MQBEasyCodingItem : MQBAdaptationTemplate
{
	public Func<byte[], string, MQBEasyCodingItem, byte[]> ChangeDataDelegate { get; set; }

	public Func<byte[], MQBEasyCodingItem, string> GetCurrentStateDelegate { get; set; }

	public bool SkipOnWrongDevice { get; set; }

	public string RequiredDeviceOrECUItemCode { get; set; } = "";

	public string ComponentSystem { get; set; } = "";

	public string Device { get; set; } = "";

	public string ECU { get; set; } = "";

	public string ASAM { get; set; } = "";

	public MQBEasyCodingItem(CodingGroup Group, string Name, string Description, string Address, string RequestHeader, string ResponseHeader, string Password, string DeviceOrECUItemCode, Func<byte[], string, MQBEasyCodingItem, byte[]> ChangeDataDelegate, Func<byte[], MQBEasyCodingItem, string> GetCurrentStateDelegate, params MQBAdaptationOption[] Options)
	{
		base.Group = Group;
		base.Name = Name;
		base.Description = Description;
		this.Password = Password;
		RequiredDeviceOrECUItemCode = DeviceOrECUItemCode;
		this.ChangeDataDelegate = ChangeDataDelegate;
		this.GetCurrentStateDelegate = GetCurrentStateDelegate;
		if (this.GetCurrentStateDelegate == null)
		{
			this.GetCurrentStateDelegate = DefaultGetStateDelegate;
		}
		base.Options.Clear();
		foreach (MQBAdaptationOption item in Options)
		{
			base.Options.Add(item);
		}
		base.Address = Address;
		base.ResponseHeader = ResponseHeader;
		base.RequestHeader = RequestHeader;
	}

	public string DefaultGetStateDelegate(byte[] data, MQBEasyCodingItem coding)
	{
		if (ArrayHelpers.ArrayEquals(ChangeDataDelegate(data, MQBAdaptationTemplate.EnableOption.Value, this), data))
		{
			return MQBAdaptationTemplate.EnableOption.Title;
		}
		return MQBAdaptationTemplate.DisableOption.Title;
	}

	public MQBEasyCodingItem(string Address, string RequestHeader, string ResponseHeader, string Password, string DeviceOrECUItemCode, Func<byte[], string, MQBEasyCodingItem, byte[]> ChangeDataDelegate, Func<byte[], MQBEasyCodingItem, string> GetCurrentStateDelegate)
		: this(CodingGroup.Other, "", "", Address, RequestHeader, ResponseHeader, Password, DeviceOrECUItemCode, ChangeDataDelegate, GetCurrentStateDelegate)
	{
	}

	public MQBEasyCodingItem(string Address, string Unit, string Password, string DeviceOrECUItemCode, Func<byte[], string, MQBEasyCodingItem, byte[]> ChangeDataDelegate, Func<byte[], MQBEasyCodingItem, string> GetCurrentStateDelegate = null)
		: this(CodingGroup.Other, "", "", Address, VagUnitHelper.GetRequestHeaderForMQBUnit(Unit), VagUnitHelper.GetResponseHeaderForMQBUnit(Unit), Password, DeviceOrECUItemCode, ChangeDataDelegate, GetCurrentStateDelegate)
	{
	}

	public async Task RequestDeviceIdentsAsync()
	{
		BuildDefaultBeforeAndAfterCommands();
		OBDRequest oBDRequest = new OBDRequest("22F187", RequestHeader, BeforeCommands, AfterCommands, Repeat: false);
		oBDRequest.ResponseDecoded += (OBDRequest device_request2, byte[] data, bool result, string responseHeader) =>
		{
			if (data != null && data.Length != 0)
			{
				string text = Encoding.ASCII.GetString(data);
				StringBuilder stringBuilder = new StringBuilder(text.Length);
				string text2 = text;
				foreach (char value in text2)
				{
					if (char.IsLetterOrDigit(value))
					{
						stringBuilder.Append(value);
					}
				}
				Device = stringBuilder.ToString().ToUpperInvariant();
			}
		};
		OBDRequest oBDRequest2 = new OBDRequest("22F191", RequestHeader, BeforeCommands, AfterCommands, Repeat: false);
		oBDRequest2.ResponseDecoded += (OBDRequest ecu_request2, byte[] data, bool result, string responseHeader) =>
		{
			if (data != null && data.Length != 0)
			{
				string text = Encoding.ASCII.GetString(data);
				StringBuilder stringBuilder = new StringBuilder(text.Length);
				string text2 = text;
				foreach (char value in text2)
				{
					if (char.IsLetterOrDigit(value))
					{
						stringBuilder.Append(value);
					}
				}
				ECU = stringBuilder.ToString().ToUpperInvariant();
			}
		};
		OBDRequest oBDRequest3 = new OBDRequest("22F19E", RequestHeader, BeforeCommands, AfterCommands, Repeat: false);
		oBDRequest3.ResponseDecoded += (OBDRequest ecu_request2, byte[] data, bool result, string responseHeader) =>
		{
			if (data != null && data.Length != 0)
			{
				string text = Encoding.ASCII.GetString(data);
				StringBuilder stringBuilder = new StringBuilder(text.Length);
				string text2 = text;
				foreach (char value in text2)
				{
					if (char.IsLetterOrDigit(value) || char.IsPunctuation(value) || char.IsSymbol(value))
					{
						stringBuilder.Append(value);
					}
				}
				ASAM = stringBuilder.ToString().ToUpperInvariant();
			}
		};
		new OBDRequest("22F197", RequestHeader, BeforeCommands, AfterCommands, Repeat: false);
		oBDRequest3.ResponseDecoded += (OBDRequest ecu_request2, byte[] data, bool result, string responseHeader) =>
		{
			if (data != null && data.Length != 0)
			{
				string text = Encoding.ASCII.GetString(data);
				StringBuilder stringBuilder = new StringBuilder(text.Length);
				string text2 = text;
				foreach (char value in text2)
				{
					if (char.IsLetterOrDigit(value) || char.IsPunctuation(value) || char.IsSymbol(value))
					{
						stringBuilder.Append(value);
					}
				}
				ASAM = stringBuilder.ToString().ToUpperInvariant();
			}
		};
		OBDRequest[] array = new OBDRequest[3] { oBDRequest, oBDRequest2, oBDRequest3 };
		OBDRequest[] array2 = array;
		for (int num = 0; num < array2.Length; num++)
		{
			array2[num].ELMFormat = ELMFormat.CAN11bit;
		}
		App.OBDReader.ReplaceQueue(array);
		await App.OBDReader.WaitForCommandQueue();
	}

	public override async Task<CodingRequestResult> UpdateCurrentState(string password, IProgress<string> progress = null)
	{
		if (string.IsNullOrEmpty(ECU) || string.IsNullOrEmpty(Device) || string.IsNullOrEmpty(ASAM) || string.IsNullOrEmpty(ComponentSystem))
		{
			await RequestDeviceIdentsAsync();
		}
		Tuple<byte[], CodingRequestResult> tuple = await GetCurrentStateRawData(password);
		if (tuple.Item2 != CodingRequestResult.Success && string.IsNullOrEmpty(password) && !string.IsNullOrEmpty(Password) && tuple.Item2 == CodingRequestResult.WrongAccessKey)
		{
			tuple = await GetCurrentStateRawData(Password);
		}
		CodingRequestResult item = tuple.Item2;
		byte[] item2 = tuple.Item1;
		if (item != CodingRequestResult.Success || GetCurrentStateDelegate == null)
		{
			CurrentState = MQBAdaptationTemplate.UNKNOWN_TITLE;
			return item;
		}
		try
		{
			string currentState = GetCurrentStateDelegate(item2, this);
			CurrentState = currentState;
			return CodingRequestResult.Success;
		}
		catch (Exception)
		{
			string currentState = MQBAdaptationTemplate.UNSUPPORTED_TITLE;
			CurrentState = currentState;
			return CodingRequestResult.NotSupported;
		}
	}

	public override async Task<CodingRequestResult> Execute(string password, string value, string UserFriendlyValue, IProgress<string> progress, byte[] originalData = null, bool skipIfTheSameData = false)
	{
		progress?.Report(Translate.GetString("coding_progress_RequestingOriginalData"));
		await RequestDeviceIdentsAsync();
		if (!string.IsNullOrEmpty(RequiredDeviceOrECUItemCode) && !CheckDevice(RequiredDeviceOrECUItemCode))
		{
			return CodingRequestResult.WrongDevice;
		}
		Tuple<byte[], CodingRequestResult> tuple = await GetCurrentStateRawData("");
		if (tuple.Item2 == CodingRequestResult.WrongAccessKey && !string.IsNullOrEmpty(password))
		{
			tuple = await GetCurrentStateRawData(password);
		}
		if (tuple.Item1 != null && tuple.Item2 == CodingRequestResult.Success)
		{
			byte[] bytes;
			try
			{
				bytes = ChangeDataDelegate(tuple.Item1, value, this);
			}
			catch (CodingException ex)
			{
				if (ex.ExceptionConsequence == ExceptionConsequences.SkipIgnore)
				{
					return CodingRequestResult.Success;
				}
				return CodingRequestResult.InitialDataIncorrect;
			}
			catch (Exception)
			{
				return CodingRequestResult.UnknownError;
			}
			string value2 = BitHelpers.ByteArrayToHexString(bytes);
			return await base.Execute(password, value2, UserFriendlyValue, progress, tuple.Item1, skipIfTheSameData);
		}
		return tuple.Item2;
	}

	public bool CheckDevice(string device)
	{
		if (string.IsNullOrEmpty(device))
		{
			return true;
		}
		device = "*" + device.ToUpperInvariant() + "*";
		if (MatchPattern(ECU.ToUpperInvariant(), device))
		{
			return true;
		}
		if (MatchPattern(Device.ToUpperInvariant(), device))
		{
			return true;
		}
		return false;
	}

	internal static bool MatchPattern(string str, string pattern)
	{
		return new Regex("^" + Regex.Escape(pattern).Replace("\\*", ".*").Replace("\\?", ".") + "$", RegexOptions.IgnoreCase | RegexOptions.Singleline).IsMatch(str);
	}
}
