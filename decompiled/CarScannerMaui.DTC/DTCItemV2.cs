using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using CarScannerMaui.Common;
using CarScannerMaui.OBD2;
using CarScannerMaui.Settings;
using Newtonsoft.Json;

namespace CarScannerMaui.DTC;

public class DTCItemV2 : INotifyPropertyChanged
{
	public enum DTCItemType
	{
		OBDII,
		KWP2000,
		UDS,
		Unknown,
		GMA9,
		GM1201
	}

	private string _Payload = "";

	private static DTCStatusHelper.DTCStatus[] TestNotComplitedStatuses = new DTCStatusHelper.DTCStatus[6]
	{
		DTCStatusHelper.DTCStatus.uds_bit4_testNotCompletedSinceLastClear,
		DTCStatusHelper.DTCStatus.uds_bit6_testNotCompletedThisOperationCycle,
		DTCStatusHelper.DTCStatus.kwp2000_bit2_testRunning,
		DTCStatusHelper.DTCStatus.kwp2000_bit4_testReadiness,
		DTCStatusHelper.DTCStatus.GM_bit2_testNotPassedSinceDTCCleared,
		DTCStatusHelper.DTCStatus.GM_bit5_testNotPassedSinceCurrentPowerUp
	};

	public string Code { get; set; } = "";

	public string RawCode { get; private set; } = "";

	public DTCItemType ItemType { get; private set; }

	public string RequestHeader { get; set; } = "";

	public string ResponseHeader { get; set; } = "";

	public string RequestCommand { get; set; } = "";

	public string Payload
	{
		get
		{
			return _Payload;
		}
		set
		{
			_Payload = value;
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("Payload"));
		}
	}

	[JsonIgnore]
	public bool IsVAG
	{
		get
		{
			switch ((!string.IsNullOrEmpty(SelectedBrand)) ? SelectedBrand : SharedSettings.Current.SelectedBrand)
			{
			case "Audi":
			case "Volkswagen":
			case "Seat":
			case "Skoda":
			case "Porsche":
			case "Cupra":
			case "Bentley":
			case "Bugatti":
				return true;
			default:
				return false;
			}
		}
	}

	[JsonIgnore]
	public bool IsBMW
	{
		get
		{
			string text = ((!string.IsNullOrEmpty(SelectedBrand)) ? SelectedBrand : SharedSettings.Current.SelectedBrand);
			if (text == "BMW" || text == "Mini")
			{
				return true;
			}
			return false;
		}
	}

	public string SelectedBrand { get; set; } = "";

	public ObservableCollection<BrandAndDescription> Descriptions { get; private set; } = new ObservableCollection<BrandAndDescription>();

	public List<DTCStatusHelper.DTCStatus> Statuses { get; private set; } = new List<DTCStatusHelper.DTCStatus>(8);

	public List<byte> PayloadData { get; set; } = new List<byte>(0);

	public bool OnlyTestNotComplitedDTC { get; set; }

	public bool IsArchive { get; set; }

	[JsonIgnore]
	public bool StatusVisible
	{
		get
		{
			if (App.OBDReader.IsNissanConsult2Protocol && App.OBDReader.CurrentELMFormat == ELMFormat.KWP)
			{
				return false;
			}
			return true;
		}
	}

	[JsonIgnore]
	public bool DescriptionsVisible
	{
		get
		{
			if (Descriptions.Count > 0)
			{
				return true;
			}
			return false;
		}
	}

	public string ECU { get; set; } = "";

	public string ExtendedAddress { get; set; } = "";

	[JsonIgnore]
	public OBDRequest Request { get; set; }

	public event PropertyChangedEventHandler? PropertyChanged;

	public static string GetVAGCode(string code)
	{
		try
		{
			byte[] array = BitHelpers.HexStringToByteArray(OBDDataReader.FilterHexAndNewLineOnly(code));
			int num = 0;
			Array.Reverse(array);
			for (int num2 = 0; num2 < array.Length; num2++)
			{
				num += array[num2] * (int)Math.Pow(256.0, num2);
			}
			return num.ToString("00000");
		}
		catch (Exception)
		{
			return "";
		}
	}

	public DTCItemV2(byte[] rawCode, string requestHeader, string responseHeader, string requestCommand, DTCStatusHelper.DTCStatus status, string extendedAddress)
		: this(rawCode, requestHeader, responseHeader, requestCommand, new List<DTCStatusHelper.DTCStatus> { status }, extendedAddress)
	{
	}

	public DTCItemV2(byte[] rawCode, string requestHeader, string responseHeader, string requestCommand, byte statusByte, string extendedAddress)
		: this(rawCode, requestHeader, responseHeader, requestCommand, DTCStatusHelper.GetStatuses(statusByte, requestCommand), extendedAddress)
	{
	}

	private DTCItemV2(byte[] rawCode, string requestHeader, string responseHeader, string requestCommand, List<DTCStatusHelper.DTCStatus> statuses, string extendedAddress)
	{
		RawCode = "";
		foreach (byte b2 in rawCode)
		{
			RawCode += b2.ToString("X2");
		}
		Code = DecodeRawCode(rawCode);
		RequestHeader = requestHeader;
		ResponseHeader = responseHeader;
		RequestCommand = requestCommand;
		Statuses = statuses;
		ExtendedAddress = extendedAddress;
		if (RawCode.Length == 6)
		{
			ItemType = DTCItemType.UDS;
		}
		else if (requestCommand.StartsWith("18") || requestCommand.StartsWith("17"))
		{
			ItemType = DTCItemType.KWP2000;
		}
		else if (requestCommand.StartsWith("19"))
		{
			ItemType = DTCItemType.UDS;
		}
		else
		{
			switch (requestCommand)
			{
			case "03":
			case "07":
			case "0A":
				ItemType = DTCItemType.OBDII;
				break;
			default:
				ItemType = DTCItemType.Unknown;
				break;
			}
		}
		if (requestCommand == "03A98102" || requestCommand == "03A98102")
		{
			ItemType = DTCItemType.GMA9;
		}
		if (requestCommand == "1201")
		{
			ItemType = DTCItemType.GM1201;
		}
		if (requestCommand.StartsWith("190F"))
		{
			IsArchive = true;
		}
		if (requestCommand.StartsWith("1902") && ItemType == DTCItemType.UDS && (Statuses.Contains(DTCStatusHelper.DTCStatus.uds_bit3_confirmedDTC) || Statuses.Contains(DTCStatusHelper.DTCStatus.uds_bit5_testFailedSinceLastClear)) && !Statuses.Contains(DTCStatusHelper.DTCStatus.uds_bit0_testFailed) && !Statuses.Contains(DTCStatusHelper.DTCStatus.uds_bit1_testFailedThisOperationCycle) && !Statuses.Contains(DTCStatusHelper.DTCStatus.uds_bit7_warningIndicatorRequested) && !Statuses.Contains(DTCStatusHelper.DTCStatus.uds_bit2_pendingDTC))
		{
			IsArchive = true;
		}
		if (ItemType == DTCItemType.KWP2000 && Statuses.Count == 1 && Statuses[0] == DTCStatusHelper.DTCStatus.kwp2000_bit5_DTCStorageState)
		{
			IsArchive = true;
		}
		if (ItemType == DTCItemType.OBDII && requestCommand == "0A" && Statuses.All((DTCStatusHelper.DTCStatus dTCStatus) => dTCStatus == DTCStatusHelper.DTCStatus.obd_0A_permanent))
		{
			IsArchive = true;
		}
		if (statuses.Count > 0 && statuses.ToList().Except(TestNotComplitedStatuses).ToList()
			.Count == 0)
		{
			OnlyTestNotComplitedDTC = true;
		}
		SelectedBrand = SharedSettings.Current.SelectedBrand;
		if (ItemType == DTCItemType.UDS && IsVAG)
		{
			string vAGCode = GetVAGCode(RawCode);
			if (!string.IsNullOrEmpty(vAGCode))
			{
				Code = vAGCode;
			}
		}
		if ((ItemType == DTCItemType.UDS || ItemType == DTCItemType.KWP2000) && IsBMW)
		{
			Code = RawCode;
		}
		if (responseHeader.Length == 3)
		{
			ECU = CAN11bitHelper.GetECUName(responseHeader, SharedSettings.Current.SelectedBrand, extendedAddress);
		}
		else
		{
			ECU = responseHeader;
		}
	}

	[JsonConstructor]
	public DTCItemV2(string Code, string RawCode, DTCItemType ItemType, string RequestHeader, string ResponseHeader, string RequestCommand, string ECU, string SelectedBrand, string ExtendedAddress = "")
	{
		this.Code = Code;
		this.RawCode = RawCode;
		this.ItemType = ItemType;
		this.RequestHeader = RequestHeader;
		this.ResponseHeader = ResponseHeader;
		this.RequestCommand = RequestCommand;
		this.SelectedBrand = SelectedBrand;
		this.ExtendedAddress = ExtendedAddress;
		if (ECU == null)
		{
			ECU = "";
		}
		if (SelectedBrand == null)
		{
			SelectedBrand = "";
		}
		this.SelectedBrand = SelectedBrand;
		if (IsVAG && char.IsLetter(Code[0]) && Code.Length == 7)
		{
			this.Code = GetVAGCode(RawCode);
		}
		if (IsBMW && (ItemType == DTCItemType.KWP2000 || ItemType == DTCItemType.UDS))
		{
			this.Code = RawCode;
		}
		this.ECU = ECU;
		if (string.IsNullOrEmpty(ECU))
		{
			if (ResponseHeader != null && ResponseHeader.Length == 3)
			{
				this.ECU = CAN11bitHelper.GetECUName(ResponseHeader, (!string.IsNullOrEmpty(this.SelectedBrand)) ? this.SelectedBrand : SharedSettings.Current.SelectedBrand, ExtendedAddress);
			}
			else
			{
				this.ECU = ResponseHeader;
			}
		}
	}

	public void LoadDescription()
	{
		string text = Code;
		if (IsVAG)
		{
			while (text.Length < 5)
			{
				text = "0" + text;
			}
		}
		List<BrandAndDescription> descriptionsForCode = DescriptionLoader.GetDescriptionsForCode(text, SelectedBrand);
		Descriptions.Clear();
		foreach (BrandAndDescription item in descriptionsForCode)
		{
			item.Description = item.Description.Replace("\\n", "\n").Replace("\\r", "\r");
			Descriptions.Add(item);
		}
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("Descriptions"));
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("DescriptionsVisible"));
	}

	public static string DecodeRawCode(byte[] data)
	{
		if (data.Length < 2)
		{
			return "";
		}
		string text = string.Empty;
		bool bit_1_ = BitHelpers.GetBit_1_8(data[0], 8);
		bool bit_1_2 = BitHelpers.GetBit_1_8(data[0], 7);
		if (!bit_1_ && !bit_1_2)
		{
			text = "P";
		}
		if (!bit_1_ & bit_1_2)
		{
			text = "C";
		}
		if (bit_1_ && !bit_1_2)
		{
			text = "B";
		}
		if (bit_1_ & bit_1_2)
		{
			text = "U";
		}
		bool bit_1_3 = BitHelpers.GetBit_1_8(data[0], 6);
		bool bit_1_4 = BitHelpers.GetBit_1_8(data[0], 5);
		if (!bit_1_3 && !bit_1_4)
		{
			text += "0";
		}
		if (!bit_1_3 & bit_1_4)
		{
			text += "1";
		}
		if (bit_1_3 && !bit_1_4)
		{
			text += "2";
		}
		if (bit_1_3 & bit_1_4)
		{
			text += "3";
		}
		int num = data[0] & 0xF;
		int num2 = (data[1] & 0xF0) >> 4;
		int num3 = data[1] & 0xF;
		if (data.Length == 2)
		{
			return text + num.ToString("X1", CultureInfo.InvariantCulture) + num2.ToString("X1", CultureInfo.InvariantCulture) + num3.ToString("X1", CultureInfo.InvariantCulture);
		}
		int num4 = (data[2] & 0xF0) >> 4;
		int num5 = data[2] & 0xF;
		return text + num.ToString("X1", CultureInfo.InvariantCulture) + num2.ToString("X1", CultureInfo.InvariantCulture) + num3.ToString("X1", CultureInfo.InvariantCulture) + num4.ToString("X1", CultureInfo.InvariantCulture) + num5.ToString("X1", CultureInfo.InvariantCulture);
	}

	public override string ToString()
	{
		return Code;
	}

	public override bool Equals(object? obj)
	{
		if (obj is DTCItemV2 dTCItemV && Code == dTCItemV.Code && RawCode == dTCItemV.RawCode && ItemType == dTCItemV.ItemType && ResponseHeader == dTCItemV.ResponseHeader)
		{
			return Statuses.SequenceEqual(dTCItemV.Statuses);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return (((((((((unchecked(-875794960 * -1521134295) + EqualityComparer<string>.Default.GetHashCode(Code)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(RawCode)) * -1521134295 + ItemType.GetHashCode()) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(RequestHeader)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(ResponseHeader)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(RequestCommand)) * -1521134295 + EqualityComparer<List<DTCStatusHelper.DTCStatus>>.Default.GetHashCode(Statuses)) * -1521134295 + EqualityComparer<List<byte>>.Default.GetHashCode(PayloadData)) * -1521134295 + OnlyTestNotComplitedDTC.GetHashCode()) * -1521134295 + IsArchive.GetHashCode();
	}

	public OBDRequest[] GetRequestForClear()
	{
		if (App.OBDSimulator.IsActive)
		{
			return new OBDRequest[0];
		}
		if (App.OBDReader.IsNissanConsult2Protocol && App.OBDReader.CurrentELMFormat == ELMFormat.KWP)
		{
			return new OBDRequest[6]
			{
				new OBDRequest("14", Repeat: false),
				new OBDRequest("14FF00", Repeat: false),
				new OBDRequest("14FFFF", Repeat: false),
				new OBDRequest("14FFFFFF", Repeat: false),
				new OBDRequest("140000", Repeat: false),
				new OBDRequest("1400FF00", Repeat: false)
			};
		}
		if (IsBMW && App.OBDReader.CurrentELMFormat == ELMFormat.CAN11bit && !string.IsNullOrEmpty(RequestHeader) && (ItemType == DTCItemType.UDS || ItemType == DTCItemType.KWP2000))
		{
			string[] source = new string[1] { "14FFFFFF" };
			if (ItemType == DTCItemType.UDS)
			{
				source = new string[1] { "14FFFFFF" };
			}
			else if (ItemType == DTCItemType.KWP2000)
			{
				source = new string[4] { "14", "14FF00", "14FFFF", "140000" };
			}
			string ecu = ResponseHeader.Substring(1);
			return source.Select((string cmd) => new OBDRequest(cmd, "6F1", $"ATPBC101;ATSPB;ATCEA{ecu};ATFCSD{ecu}300010;ATSH6F1;ATFCSH6F1;ATFCSM1;ATCRA6{ecu}", "ATD;ATSP6;ATD0;ATE0;ATH1;ATS0;ATSTDEF", Repeat: false)
			{
				DoNotDecode = true
			}).ToArray();
		}
		if (ItemType != DTCItemType.OBDII)
		{
			if (ItemType != DTCItemType.UDS)
			{
				if (ItemType != DTCItemType.KWP2000)
				{
					return new OBDRequest[7]
					{
						new OBDRequest("04", RequestHeader, Request.BeforeCommands, Request.AfterCommands, Repeat: false),
						new OBDRequest("14FFFFFF", RequestHeader, Request.BeforeCommands, Request.AfterCommands, Repeat: false),
						new OBDRequest("14", RequestHeader, Request.BeforeCommands, Request.AfterCommands, Repeat: false),
						new OBDRequest("14FFFF", RequestHeader, Request.BeforeCommands, Request.AfterCommands, Repeat: false),
						new OBDRequest("14FF00", RequestHeader, Request.BeforeCommands, Request.AfterCommands, Repeat: false),
						new OBDRequest("140000", RequestHeader, Request.BeforeCommands, Request.AfterCommands, Repeat: false),
						new OBDRequest("04", RequestHeader, Request.BeforeCommands, Request.AfterCommands, Repeat: false)
					};
				}
				return new OBDRequest[5]
				{
					new OBDRequest("14", RequestHeader, "", "", Repeat: false),
					new OBDRequest("14FFFF", RequestHeader, Request.BeforeCommands, Request.AfterCommands, Repeat: false),
					new OBDRequest("14FF00", RequestHeader, Request.BeforeCommands, Request.AfterCommands, Repeat: false),
					new OBDRequest("140000", RequestHeader, Request.BeforeCommands, Request.AfterCommands, Repeat: false),
					new OBDRequest("04", RequestHeader, "", "", Repeat: false)
				};
			}
			return new OBDRequest[2]
			{
				new OBDRequest("14FFFFFF", RequestHeader, Request.BeforeCommands, Request.AfterCommands, Repeat: false),
				new OBDRequest("04", RequestHeader, Request.BeforeCommands, Request.AfterCommands, Repeat: false)
			};
		}
		return new OBDRequest[4]
		{
			new OBDRequest("04", Repeat: false),
			new OBDRequest("04", Repeat: false),
			new OBDRequest("04", Repeat: false),
			new OBDRequest("04", Repeat: false)
		};
	}
}
