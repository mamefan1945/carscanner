using System;
using System.Collections.Generic;
using CarScannerMaui.OBD2;
using CarScannerMaui.OBD2.PIDS;
using CarScannerMaui.Settings;

namespace CarScannerMaui.Coding;

internal class HyundaiKiaUDSCoding : UDSCoding
{
	protected override CodingLogItem.CodingTypes CodingType => CodingLogItem.CodingTypes.HyundaiKiaUDS;

	protected override string OpenSessionCommand => "20;1003";

	public HyundaiKiaUDSCoding(int UID, string Name, string Description, string Password, string PasswordHint, IEnumerable<TranslationItem> Translations, AdaptationValueTypes ValueType, string Address, string RequestHeader, string ResponseHeader, int StartByteId, int DataLength, double Multiplier, double Offset, bool IsSigned, bool ReversedByteSet, bool RequiresPro, IEnumerable<MQBAdaptationOption> Options)
		: base(UID, Name, Description, Password, PasswordHint, Translations, ValueType, Address, RequestHeader, ResponseHeader, StartByteId, DataLength, Multiplier, Offset, IsSigned, ReversedByteSet, RequiresPro, Options)
	{
	}

	protected override OBDRequest[] GetAccessKeysRequests(string password, IProgress<string> progress, Action wrongPasswordCallback)
	{
		bool zero_seed = false;
		OBDRequest req_sendKey = new OBDRequest("2702", RequestHeader, BeforeCommands, AfterCommands, Repeat: false);
		OBDRequest oBDRequest = new OBDRequest("2701", RequestHeader, BeforeCommands, AfterCommands, Repeat: false);
		oBDRequest.ResponseDecoded += (OBDRequest req_getSeed2, byte[] getSeedData, bool getSeedDataResults, string responseHeader) =>
		{
			try
			{
				if (BitConverter.IsLittleEndian)
				{
					Array.Reverse(getSeedData);
				}
				int num = BitConverter.ToInt32(getSeedData, 0);
				if (num == 0)
				{
					zero_seed = true;
				}
				if (!zero_seed)
				{
					string text = (12 - num).ToString("X8");
					req_sendKey.Command = "2702" + text;
					progress?.Report(Translate.GetString("coding_progress_SendingPassword"));
				}
				else
				{
					req_sendKey.Command = "3E";
				}
			}
			catch (Exception)
			{
				App.OBDReader.DebugWrite("\nerror_wrong_seed\n");
				req_sendKey.Command = "3E";
			}
		};
		req_sendKey.ResponseReceived += (OBDRequest request, string data) =>
		{
			if (request.Command != "3E")
			{
				if (data != null)
				{
					data = OBDDataReader.FilterHexAndNewLineOnly(data);
				}
				if ((data != null && data.Contains("6702")) || SharedSettings.Current.IgnoreCodingErrors)
				{
					progress?.Report(Translate.GetString("coding_progress_SuccessPassword"));
				}
				else
				{
					wrongPasswordCallback?.Invoke();
				}
			}
		};
		return new OBDRequest[2] { oBDRequest, req_sendKey };
	}
}
