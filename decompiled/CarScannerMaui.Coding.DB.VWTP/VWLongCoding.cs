using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CarScannerMaui.Common;
using CarScannerMaui.ECUModels;

namespace CarScannerMaui.Coding.DB.VWTP;

internal class VWLongCoding : CustomizableCodingTemplate
{
	private enum ProtocolTypes
	{
		Unknown,
		CAN11bit,
		CAN29bit,
		VWTP20_UDS,
		VWTP20_KWP
	}

	private string UnitId = "";

	private string CAN11bitRequestHeader;

	private string CAN11bitResponseHeader;

	private string VWTPHeader;

	private string CAN29bitRequestHeader;

	private string CAN29bitResponseHeader;

	private byte[] VWTP_KWP_OriginalData;

	private ProtocolTypes ProtocolType;

	private bool protocolConfirmed;

	private bool HasVWTPAddress => !string.IsNullOrEmpty(VWTPHeader);

	private bool HasCAN11bitAddress => !string.IsNullOrEmpty(CAN11bitRequestHeader);

	private bool HasCAN29bitAddress => !string.IsNullOrEmpty(CAN29bitRequestHeader);

	public VWLongCoding(string unit, string name)
	{
		ValueType = AdaptationValueTypes.InputHexDataType;
		UnitId = unit;
		Name = "NEW LC_" + name;
		Group = CodingGroup.LongCoding;
	}

	public override Task<CodingRequestResult> UpdateCurrentState(string password, IProgress<string> progress = null)
	{
		return base.UpdateCurrentState(password, progress);
	}

	private void SetCAN11BitSettings()
	{
		RequestHeader = CAN11bitRequestHeader;
		ResponseHeader = CAN11bitResponseHeader;
		DataLength = 0;
		Protocol = "6";
		ReadModeAndAddress = "220600";
		WriteModeAndAddress = "2E0600";
		OpenSessionCommand = "1003";
		MakeChangesToInitialData = true;
		if (UnitId == "5F")
		{
			PreWriteCommands = "22F199;22F198;22F1A5;22F1A0;2EF199;2EF198;2EF1A5;2EF1A0;2703;2704;";
		}
		else
		{
			PreWriteCommands = "22F199;22F198;2EF199;2EF198;2703;2704;";
		}
		BuildDefaultBeforeAndAfterCommands();
	}

	private void SetCAN29BitSettings()
	{
		RequestHeader = CAN29bitRequestHeader;
		ResponseHeader = CAN29bitResponseHeader;
		DataLength = 0;
		Protocol = "7";
		OpenSessionCommand = "1003";
		ReadModeAndAddress = "220600";
		WriteModeAndAddress = "2E0600";
		if (UnitId == "5F")
		{
			PreWriteCommands = "22F199;22F198;22F1A5;22F1A0;2EF199;2EF198;2EF1A5;2EF1A0;2703;2704;";
		}
		else
		{
			PreWriteCommands = "22F199;22F198;2EF199;2EF198;2703;2704;";
		}
		MakeChangesToInitialData = true;
		BuildDefaultBeforeAndAfterCommands();
	}

	private void SetVWTP_UDSSettings()
	{
		OpenSessionCommand = "VWTP:" + VWTPHeader + ":1089";
		RequestHeader = "000";
		ResponseHeader = "";
		ReadModeAndAddress = "VWTP:" + VWTPHeader + ":220600";
		WriteModeAndAddress = "VWTP:" + VWTPHeader + ":2E0600";
		PreWriteCommands = "";
		DataLength = 0;
		MakeChangesToInitialData = true;
		BuildDefaultBeforeAndAfterCommands();
	}

	private void SetVWTP_KWPSettings()
	{
		OpenSessionCommand = "VWTP:" + VWTPHeader + ":1089";
		RequestHeader = "000";
		ResponseHeader = "";
		ReadModeAndAddress = "VWTP:" + VWTPHeader + ":1A9A";
		WriteModeAndAddress = "VWTP:" + VWTPHeader + ":3B9A";
		PreWriteCommands = "";
		StartByteId = 12;
		DataLength = 0;
		MakeChangesToInitialData = true;
		BuildDefaultBeforeAndAfterCommands();
	}

	public override async Task<Tuple<byte[], CodingRequestResult>> GetCurrentStateRawData(string password)
	{
		_ = 3;
		try
		{
			if (ProtocolType == ProtocolTypes.Unknown)
			{
				if (HasCAN11bitAddress)
				{
					ProtocolType = ProtocolTypes.CAN11bit;
				}
				else if (HasCAN29bitAddress)
				{
					ProtocolType = ProtocolTypes.CAN29bit;
				}
				else
				{
					ProtocolType = ProtocolTypes.VWTP20_UDS;
				}
			}
			if (ProtocolType == ProtocolTypes.CAN11bit)
			{
				SetCAN11BitSettings();
				Tuple<byte[], CodingRequestResult> tuple = await base.GetCurrentStateRawData(password);
				if (tuple.Item2 == CodingRequestResult.Success)
				{
					protocolConfirmed = true;
					ProtocolType = ProtocolTypes.CAN11bit;
					return tuple;
				}
				if (!protocolConfirmed)
				{
					if (HasCAN29bitAddress)
					{
						ProtocolType = ProtocolTypes.CAN29bit;
					}
					else
					{
						ProtocolType = ProtocolTypes.VWTP20_UDS;
					}
				}
			}
			if (ProtocolType == ProtocolTypes.CAN29bit)
			{
				SetCAN29BitSettings();
				Tuple<byte[], CodingRequestResult> tuple2 = await base.GetCurrentStateRawData(password);
				if (tuple2.Item2 == CodingRequestResult.Success)
				{
					protocolConfirmed = true;
					ProtocolType = ProtocolTypes.CAN29bit;
					return tuple2;
				}
				if (!protocolConfirmed && HasVWTPAddress)
				{
					ProtocolType = ProtocolTypes.VWTP20_UDS;
				}
			}
			if (ProtocolType == ProtocolTypes.VWTP20_UDS)
			{
				SetVWTP_UDSSettings();
				Tuple<byte[], CodingRequestResult> tuple3 = await base.GetCurrentStateRawData(password);
				if (tuple3.Item2 == CodingRequestResult.Success)
				{
					protocolConfirmed = true;
					ProtocolType = ProtocolTypes.VWTP20_UDS;
					return tuple3;
				}
				if (!protocolConfirmed && HasVWTPAddress)
				{
					ProtocolType = ProtocolTypes.VWTP20_KWP;
				}
			}
			if (ProtocolType == ProtocolTypes.VWTP20_KWP)
			{
				SetVWTP_KWPSettings();
				Tuple<byte[], CodingRequestResult> tuple4 = await base.GetCurrentStateRawData(password);
				if (tuple4.Item2 == CodingRequestResult.Success)
				{
					int num = (DataLength = tuple4.Item1[11] - 1);
					VWTP_KWP_OriginalData = tuple4.Item1;
					byte[] array = new byte[num];
					Array.Copy(tuple4.Item1, 12, array, 0, array.Length);
					protocolConfirmed = true;
					ProtocolType = ProtocolTypes.VWTP20_KWP;
					return new Tuple<byte[], CodingRequestResult>(array, tuple4.Item2);
				}
			}
			ProtocolType = ProtocolTypes.Unknown;
			return new Tuple<byte[], CodingRequestResult>(new byte[0], CodingRequestResult.NotSupported);
		}
		catch (Exception)
		{
			return new Tuple<byte[], CodingRequestResult>(new byte[0], CodingRequestResult.UnknownError);
		}
	}

	protected override async Task<CodingRequestResult> WriteDataToECU(string password, string UserFriendlyValue, IProgress<string> progress, byte[] originalData, string checked_value)
	{
		switch (ProtocolType)
		{
		case ProtocolTypes.Unknown:
			return CodingRequestResult.NotSupported;
		case ProtocolTypes.CAN11bit:
		case ProtocolTypes.CAN29bit:
		case ProtocolTypes.VWTP20_UDS:
			return await base.WriteDataToECU(password, UserFriendlyValue, progress, originalData, checked_value);
		case ProtocolTypes.VWTP20_KWP:
		{
			byte[] array = new byte[VWTP_KWP_OriginalData.Length];
			Array.Copy(VWTP_KWP_OriginalData, array, array.Length);
			byte[] array2 = BitHelpers.ConvertHexToBytesX(checked_value);
			Array.Copy(array2, 0, array, 12, array2.Length);
			string checked_value2 = BitHelpers.ByteArrayToHexString(array);
			return await base.WriteDataToECU(password, UserFriendlyValue, progress, originalData, checked_value2);
		}
		default:
			return CodingRequestResult.NotSupported;
		}
	}

	public static List<VWLongCoding> BuildLongCodingList()
	{
		IReadOnlyList<IECU> eCUs = VAGECU.ECUs;
		IReadOnlyList<IECU> eCUs2 = VAG29bitECU.ECUs;
		List<IECU> list = (from iECU in eCUs.Concat(eCUs2)
			where iECU is VAGECU || iECU is VAG29bitECU
			select iECU).ToList();
		List<VWLongCoding> list2 = new List<VWLongCoding>();
		foreach (IECU item in list)
		{
			string id = GetUnitIdFromName(item.Name);
			if (string.IsNullOrEmpty(id))
			{
				continue;
			}
			VWLongCoding vWLongCoding = list2.FirstOrDefault((VWLongCoding vWLongCoding4) => vWLongCoding4.UnitId == id);
			if (vWLongCoding == null)
			{
				VWLongCoding vWLongCoding2 = new VWLongCoding(id, item.Name);
				if (!string.IsNullOrEmpty(item.RequestHeader))
				{
					if (item.RequestHeader.Length == 3)
					{
						vWLongCoding2.CAN11bitRequestHeader = item.RequestHeader;
						vWLongCoding2.CAN11bitResponseHeader = item.ResponseHeader;
					}
					if (item.RequestHeader.Length == 6 && item is VAG29bitECU vAG29bitECU)
					{
						vWLongCoding2.CAN29bitRequestHeader = vAG29bitECU.CANPriority + vAG29bitECU.RequestHeader;
						vWLongCoding2.CAN29bitResponseHeader = vAG29bitECU.ResponseHeader;
					}
				}
				if (!string.IsNullOrEmpty(item.ExtendedAddress))
				{
					vWLongCoding2.VWTPHeader = item.ExtendedAddress;
				}
				list2.Add(vWLongCoding2);
				continue;
			}
			VWLongCoding vWLongCoding3 = vWLongCoding;
			if (!string.IsNullOrEmpty(item.RequestHeader))
			{
				if (item.RequestHeader.Length == 3)
				{
					vWLongCoding3.CAN11bitRequestHeader = item.RequestHeader;
					vWLongCoding3.CAN11bitResponseHeader = item.ResponseHeader;
				}
				if (item.RequestHeader.Length == 6 && item is VAG29bitECU vAG29bitECU2)
				{
					vWLongCoding3.CAN29bitRequestHeader = vAG29bitECU2.CANPriority + item.RequestHeader;
					vWLongCoding3.CAN29bitResponseHeader = item.ResponseHeader;
				}
			}
			if (!string.IsNullOrEmpty(item.ExtendedAddress))
			{
				vWLongCoding3.VWTPHeader = item.ExtendedAddress;
			}
		}
		return list2;
	}

	private static string GetUnitIdFromName(string name)
	{
		if (name == null)
		{
			return "";
		}
		int num = name.IndexOf('.');
		if (num < 0)
		{
			return "";
		}
		return name.Substring(0, num);
	}
}
