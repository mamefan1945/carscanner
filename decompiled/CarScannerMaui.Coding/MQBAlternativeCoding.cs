using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using CarScannerMaui.Coding.DB;
using CarScannerMaui.Common;
using CarScannerMaui.OBD2;
using CarScannerMaui.OBD2.PIDS;

namespace CarScannerMaui.Coding;

internal class MQBAlternativeCoding : MQBAdaptationTemplate
{
	private MQBAlternativeContainer _CurrentContainer;

	public string Device { get; set; } = "";

	public string ECU { get; set; } = "";

	public string ASAM { get; set; } = "";

	public CodingRequestResult CodingResultWhenNoSuitableAlternativeFound { get; set; } = CodingRequestResult.NotSupported;

	public List<MQBAlternativeContainer> Alternatives { get; private set; } = new List<MQBAlternativeContainer>();

	public MQBAlternativeContainer CurrentContainer
	{
		get
		{
			return _CurrentContainer;
		}
		set
		{
			_CurrentContainer = value;
			OnPropertyChanged("CurrentContainer");
			if (!string.IsNullOrEmpty(value.Password))
			{
				Password = value.Password;
			}
		}
	}

	public MQBAlternativeCoding(CodingGroup Group, string Name, string Description, string RequestHeader, string ResponseHeader, string Password, params MQBAdaptationOption[] Options)
	{
		base.Group = Group;
		base.Name = Name;
		base.Description = Description;
		this.Password = Password;
		base.Options.Clear();
		if (Options != null && Options.Length != 0)
		{
			foreach (MQBAdaptationOption item in Options)
			{
				base.Options.Add(item);
			}
		}
		else
		{
			base.Options.Add(MQBAdaptationTemplate.EnableOption);
			base.Options.Add(MQBAdaptationTemplate.DisableOption);
		}
		base.ResponseHeader = ResponseHeader;
		base.RequestHeader = RequestHeader;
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
		OBDRequest[] array = new OBDRequest[3] { oBDRequest, oBDRequest2, oBDRequest3 };
		OBDRequest[] array2 = array;
		for (int num = 0; num < array2.Length; num++)
		{
			array2[num].ELMFormat = ELMFormat.CAN11bit;
		}
		App.OBDReader.ReplaceQueue(array);
		await App.OBDReader.WaitForCommandQueue();
	}

	public MQBAlternativeCoding(CodingGroup Group, string Name, string Description, string RequestHeader, string ResponseHeader, string Password, params MQBAlternativeContainer[] Alternatives)
		: this(Group, Name, Description, RequestHeader, ResponseHeader, Password, new MQBAdaptationOption[0])
	{
		this.Alternatives.AddRange(Alternatives);
	}

	public MQBAlternativeCoding(string RequestHeader, string ResponseHeader, string Password, params MQBAlternativeContainer[] Alternatives)
		: this(CodingGroup.Other, "", "", RequestHeader, ResponseHeader, Password, Alternatives)
	{
	}

	public MQBAlternativeCoding(string RequestHeader, string ResponseHeader, params MQBAlternativeContainer[] Alternatives)
		: this(CodingGroup.Other, "", "", RequestHeader, ResponseHeader, "", Alternatives)
	{
	}

	public MQBAlternativeCoding(string Unit, params MQBAlternativeContainer[] Alternatives)
		: this(CodingGroup.Other, "", "", VagUnitHelper.GetRequestHeaderForMQBUnit(Unit), VagUnitHelper.GetResponseHeaderForMQBUnit(Unit), "", Alternatives)
	{
	}

	public static MQBAlternativeCoding BuildAltCodingSwitchForUnit09(CodingGroup Group, string Name, string Description, string NewGenAddress, int NewGenByte, int NewGenBit, string OldGenAddress, int OldGenByte, int OldGenBit, params TranslationItem[] translations)
	{
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit = new MQBAlternativeContainerForUnit09(RequiresNewBCM: true, NewGenAddress, "31347", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, NewGenByte, NewGenBit, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, NewGenByte, NewGenBit, bitValue: false);
			}
			return array;
		}, null);
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit2 = new MQBAlternativeContainerForUnit09(RequiresNewBCM: false, OldGenAddress, "31347", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, OldGenByte, OldGenBit, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, OldGenByte, OldGenBit, bitValue: false);
			}
			return array;
		}, null);
		MQBAlternativeCoding mQBAlternativeCoding = new MQBAlternativeCoding(Group, Name, Description, "70E", "778", "31347", mQBAlternativeContainerForUnit, mQBAlternativeContainerForUnit2);
		if (string.IsNullOrEmpty(NewGenAddress))
		{
			mQBAlternativeCoding.Alternatives.Remove(mQBAlternativeContainerForUnit);
		}
		if (string.IsNullOrEmpty(OldGenAddress))
		{
			mQBAlternativeCoding.Alternatives.Remove(mQBAlternativeContainerForUnit2);
		}
		if (translations != null)
		{
			foreach (TranslationItem item in translations)
			{
				mQBAlternativeCoding.Translations.Add(item);
			}
		}
		return mQBAlternativeCoding;
	}

	public override async Task<CodingRequestResult> UpdateCurrentState(string password, IProgress<string> progress = null)
	{
		if (string.IsNullOrEmpty(ECU) || string.IsNullOrEmpty(Device) || string.IsNullOrEmpty(ASAM))
		{
			await RequestDeviceIdentsAsync();
		}
		foreach (MQBAlternativeContainer alt in Alternatives)
		{
			if (await alt.CheckIsSupported(RequestHeader, ResponseHeader, this))
			{
				CurrentContainer = alt;
				Address = alt.Address;
				break;
			}
		}
		if (CurrentContainer == null)
		{
			if (CodingResultWhenNoSuitableAlternativeFound == CodingRequestResult.NotSupported)
			{
				CurrentState = MQBAdaptationTemplate.UNSUPPORTED_TITLE;
			}
			return CodingResultWhenNoSuitableAlternativeFound;
		}
		Tuple<byte[], CodingRequestResult> tuple = await GetCurrentStateRawData(password);
		CodingRequestResult item = tuple.Item2;
		byte[] item2 = tuple.Item1;
		if (CurrentContainer.GetCurrentStateDelegate == null)
		{
			CurrentState = MQBAdaptationTemplate.UNKNOWN_TITLE;
			return item;
		}
		if (item != CodingRequestResult.Success)
		{
			CurrentState = MQBAdaptationTemplate.CodingRequestResultToString(item);
			return item;
		}
		string currentState;
		try
		{
			currentState = CurrentContainer.GetCurrentStateDelegate(item2, this);
		}
		catch (Exception)
		{
			CurrentState = MQBAdaptationTemplate.CodingRequestResultToString(CodingRequestResult.InitialDataIncorrect);
			return CodingRequestResult.InitialDataIncorrect;
		}
		CurrentState = currentState;
		return CodingRequestResult.Success;
	}

	public bool IsMIB3()
	{
		if (ASAM != null && (ASAM.Contains("EV_MUOIMQB") || ASAM.Contains("EV_MUCNSMQB")))
		{
			return true;
		}
		return false;
	}

	public override async Task<CodingRequestResult> Execute(string password, string value, string UserFriendlyValue, IProgress<string> progress, byte[] originalData = null, bool skipIfTheSameData = false)
	{
		progress?.Report(Translate.GetString("coding_progress_RequestingOriginalData"));
		if (string.IsNullOrEmpty(ECU) || string.IsNullOrEmpty(Device) || string.IsNullOrEmpty(ASAM))
		{
			await RequestDeviceIdentsAsync();
		}
		if (CurrentContainer == null)
		{
			foreach (MQBAlternativeContainer alt in Alternatives)
			{
				if (await alt.CheckIsSupported(RequestHeader, ResponseHeader, this))
				{
					CurrentContainer = alt;
					Address = alt.Address;
					break;
				}
			}
		}
		if (CurrentContainer == null)
		{
			if (CodingResultWhenNoSuitableAlternativeFound == CodingRequestResult.NotSupported)
			{
				CurrentState = MQBAdaptationTemplate.UNSUPPORTED_TITLE;
			}
			return CodingResultWhenNoSuitableAlternativeFound;
		}
		if (string.IsNullOrEmpty(password) && !string.IsNullOrEmpty(Password))
		{
			password = Password;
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
				bytes = CurrentContainer.ChangeDataDelegate(tuple.Item1, value, this);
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
			string checked_value = BitHelpers.ByteArrayToHexString(bytes);
			return await base.WriteDataToECU(password, UserFriendlyValue, progress, tuple.Item1, checked_value);
		}
		return tuple.Item2;
	}
}
