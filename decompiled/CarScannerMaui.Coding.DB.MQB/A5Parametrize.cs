using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CarScannerMaui.Common;
using CarScannerMaui.OBD2;
using CarScannerMaui.OBD2.PIDS;
using CarScannerMaui.Settings;

namespace CarScannerMaui.Coding.DB.MQB;

internal class A5Parametrize : MQBParametrizeBase
{
	private string path = "vag.a5tja";

	protected string PartNumber = "";

	protected string FirmwareVersion = "";

	protected string VIN = "";

	protected bool allowWhileEngineRunning = true;

	public A5Parametrize()
	{
		Group = CodingGroup.Assistance;
		ValueType = AdaptationValueTypes.OptionType;
		Password = "20103";
		PreReadCommands = "1003;1040;2704;";
		PreWriteCommands = "700:1083;1003;1040;22F1A0;700:3E80;22F1A1;700:3E80;22F1A4;700:3E80;2704;2EF198;700:3E80;2EF199;700:3E80;31010300030100;700:3E80;31030300;700:3E80;";
		PostWriteCommands = "700:3E80;37;700:3E80;310102EF030100;700:3E80;310302EF;700:3E80;2EF1A0;700:3E80;2EF1A1;700:3E80;2EF1A4;700:3E80;1102;1003;14FFFFFF;1902AF;757:1003;757:14FFFFFF;757:1102;757:14FFFFFF;757:1102;";
		RequestHeader = VagUnitHelper.GetRequestHeaderForMQBUnit("A5");
		ResponseHeader = VagUnitHelper.GetResponseHeaderForMQBUnit("A5");
		RequiresPro = true;
		Address = 1;
		DataLengthFormatLength = 4;
		AddressFormatLength = 4;
		Name = Translate.GetString("codingDB_A5TJA_Name");
		Description = Translate.GetString("codingDB_A5TJA_Description");
		InnerDescription = Translate.GetString("codingDB_A5TJA_InnerDescription");
		DefaultMaxBlockSize = 258u;
	}

	protected async Task GetIdents()
	{
		List<OBDRequest> list = new List<OBDRequest>(4);
		BuildDefaultBeforeAndAfterCommands();
		if (!string.IsNullOrEmpty(App.OBDReader.CarInfoModel.VIN))
		{
			VIN = App.OBDReader.CarInfoModel.VIN;
		}
		else
		{
			OBDRequest oBDRequest = new OBDRequest("22F190", "7E0", "ATFCSH7E0;ATFCSD300000;ATFCSM1;ATAL;ATCRA7E8;ATST64", "ATFCSM0;ATD;ATSP6;ATE0;ATH1;ATS0;ATSTDEF", Repeat: false);
			oBDRequest.ResponseDecoded += VinNumber_ResponseDecoded;
			list.Add(oBDRequest);
		}
		OBDRequest oBDRequest2 = new OBDRequest("22F187", RequestHeader, BeforeCommands, AfterCommands, Repeat: false);
		oBDRequest2.ResponseDecoded += PartNumReq_ResponseDecoded;
		OBDRequest oBDRequest3 = new OBDRequest("22F189", RequestHeader, BeforeCommands, AfterCommands, Repeat: false);
		oBDRequest3.ResponseDecoded += FirmwareReq_ResponseDecoded;
		OBDRequest item = new OBDRequest("1003", RequestHeader, BeforeCommands, AfterCommands, Repeat: false);
		PartNumber = "";
		FirmwareVersion = "";
		list.Add(item);
		list.Add(oBDRequest2);
		list.Add(oBDRequest3);
		App.OBDReader.ReplaceQueue(list);
		await App.OBDReader.WaitForCommandQueue();
	}

	private void VinNumber_ResponseDecoded(OBDRequest request, byte[] data, bool decodeResult, string responseHeader)
	{
		if (data != null && data.Length != 0)
		{
			VIN = Encoding.ASCII.GetString(data);
		}
	}

	private void FirmwareReq_ResponseDecoded(OBDRequest request, byte[] data, bool decodeResult, string responseHeader)
	{
		if (data != null && data.Length != 0)
		{
			string text = Encoding.ASCII.GetString(data);
			text = text.Trim().Replace(" ", "");
			FirmwareVersion = text;
		}
	}

	private void PartNumReq_ResponseDecoded(OBDRequest request, byte[] data, bool decodeResult, string responseHeader)
	{
		if (data != null && data.Length != 0)
		{
			string text = Encoding.ASCII.GetString(data);
			text = text.Trim().Replace(" ", "");
			PartNumber = text;
		}
	}

	protected void LoadOptionValue(MQBAdaptationOption opt)
	{
		if (opt.Value.Contains('.'))
		{
			string value = PackageFileReader.ReadFileToString(opt.Value);
			opt.Value = value;
		}
	}

	public override async Task<CodingRequestResult> UpdateCurrentState(string password, IProgress<string> progress = null)
	{
		Options.Clear();
		await GetIdents();
		if (PartNumber == "3Q0980654L")
		{
			if (FirmwareVersion == "0610")
			{
				MQBAdaptationOption item = new MQBAdaptationOption(string.Format(Translate.GetString("coding_Variant"), 1) + " (TJA+EA+VZA)", path + ".3Q0980654L_0610_1.dat");
				Options.Add(item);
				item = new MQBAdaptationOption(string.Format(Translate.GetString("coding_Variant"), 2) + " (VZA)", path + ".3Q0980654L_0610_2.dat");
				Options.Add(item);
				item = new MQBAdaptationOption(string.Format(Translate.GetString("coding_Variant"), 3) + " (Kodiaq TJA+EA+VZA)", path + ".l_koidaq_stock_3QD980654A_Unknown.dat");
				Options.Add(item);
				string part_fn = "3Q0980654L";
				LoadBinaryFromFolderByFilenamePart(part_fn);
			}
		}
		else if (PartNumber == "3Q0980654H")
		{
			if (FirmwareVersion == "0271" || FirmwareVersion == "0272")
			{
				MQBAdaptationOption item2 = new MQBAdaptationOption(string.Format(Translate.GetString("coding_Variant"), 1) + " (TJA)", path + ".3Q0980654H_0271_0272.dat");
				Options.Add(item2);
				string part_fn2 = "3Q0980654H";
				LoadBinaryFromFolderByFilenamePart(part_fn2);
			}
			else
			{
				MQBAdaptationOption item3 = new MQBAdaptationOption("TJA" + string.Format(Translate.GetString("coding_Variant"), 1), path + ".3Q0980654H_tiguan_tja.dat");
				Options.Add(item3);
				item3 = new MQBAdaptationOption("TJA" + string.Format(Translate.GetString("coding_Variant"), 2), path + ".3Q0980654H_tiguan_xl_tja.dat");
				Options.Add(item3);
				string part_fn3 = "3Q0980654H";
				LoadBinaryFromFolderByFilenamePart(part_fn3);
			}
		}
		else if (PartNumber == "3Q0980654G")
		{
			MQBAdaptationOption item4 = new MQBAdaptationOption(Translate.GetString("coding_Apply"), path + ".3Q0980654G_tiguan_tja.dat");
			Options.Add(item4);
		}
		else if (PartNumber == "3Q0980654S")
		{
			if (FirmwareVersion == "0920")
			{
				MQBAdaptationOption item5 = new MQBAdaptationOption(Translate.GetString("coding_Apply"), path + ".3Q0980654S.dat");
				Options.Add(item5);
			}
		}
		else if (PartNumber == "3QD980654")
		{
			string firmwareVersion = FirmwareVersion;
			if (!(firmwareVersion == "1272"))
			{
				if (firmwareVersion == "1611")
				{
					MQBAdaptationOption item6 = new MQBAdaptationOption(string.Format(Translate.GetString("coding_Variant"), 1) + " (TJA)", path + ".l_koidaq_stock_3QD980654A_Unknown.dat");
					Options.Add(item6);
					string part_fn4 = "3Q0980654L";
					LoadBinaryFromFolderByFilenamePart(part_fn4);
				}
			}
			else
			{
				MQBAdaptationOption item7 = new MQBAdaptationOption(string.Format(Translate.GetString("coding_Variant"), 1) + " (TJA)", path + ".3QD980654_1272_Kodiaq.dat");
				Options.Add(item7);
				string part_fn5 = "3Q0980654H";
				LoadBinaryFromFolderByFilenamePart(part_fn5);
			}
		}
		else if (PartNumber == "3QD980654A")
		{
			if (FirmwareVersion == "1611")
			{
				MQBAdaptationOption item8 = new MQBAdaptationOption("TJA " + string.Format(Translate.GetString("coding_Variant"), 1), path + ".l_koidaq_stock_3QD980654A_Unknown.dat");
				Options.Add(item8);
				string part_fn6 = "3Q0980654L";
				LoadBinaryFromFolderByFilenamePart(part_fn6);
			}
		}
		else if (PartNumber == "3Q0980653F")
		{
			MQBAdaptationOption item9 = new MQBAdaptationOption(string.Format(Translate.GetString("coding_Variant"), 1) + " (TJA)", path + ".3Q0980653F_from_Passat_for_all_cars.dat");
			Options.Add(item9);
		}
		foreach (MQBAdaptationOption option in Options)
		{
			LoadOptionValue(option);
		}
		if (Options.Count == 0)
		{
			HasCurrentState = true;
			CurrentState = MQBAdaptationTemplate.UNSUPPORTED_TITLE;
			return CodingRequestResult.NotSupported;
		}
		CurrentState = "Detected HW: " + PartNumber + " SW: " + FirmwareVersion;
		return CodingRequestResult.Success;
	}

	private void LoadBinaryFromFolderByFilenamePart(string part_fn)
	{
		string text = "vag.a5_60sec.";
		string[] array = (from text3 in PackageFileReader.GetFilesInDirectory(text)
			where text3.Contains(part_fn)
			select text3).ToArray();
		foreach (string text2 in array)
		{
			using Stream stream = PackageFileReader.OpenFileStream(text + text2);
			byte[] array2 = new byte[stream.Length];
			stream.Read(array2, 0, array2.Length);
			string value = BitHelpers.ByteArrayToHexString(array2);
			string? fileNameWithoutExtension = Path.GetFileNameWithoutExtension(text2);
			MQBAdaptationOption item = new MQBAdaptationOption(fileNameWithoutExtension.Substring(fileNameWithoutExtension.IndexOf("_wTJ_") + 5).Replace('_', ' '), value);
			Options.Add(item);
		}
	}

	public override async Task<CodingRequestResult> Execute(string password, string value, string UserFriendlyValue, IProgress<string> progress, byte[] originalData = null, bool skipIfTheSameData = false)
	{
		if (!SharedSettings.Current.DatasetAllowed)
		{
			CurrentState = MQBAdaptationTemplate.UNSUPPORTED_TITLE;
			return CodingRequestResult.NotSupported;
		}
		if (!allowWhileEngineRunning)
		{
			OBDRequest oBDRequest = new OBDRequest("010C", Repeat: false);
			bool engineIsRunning = false;
			oBDRequest.ResponseDecoded += (OBDRequest rpm_req2, byte[] data, bool decodeResult, string responseHeader) =>
			{
				if (data != null && data.Length >= 2 && (data[0] * 256 + data[1]) / 4 > 0)
				{
					engineIsRunning = true;
				}
			};
			App.OBDReader.ReplaceQueue(new OBDRequest[1] { oBDRequest });
			await App.OBDReader.WaitForCommandQueue();
			if (engineIsRunning)
			{
				return CodingRequestResult.WrongConditions;
			}
		}
		DataLength = value.Length / 2;
		MQBAdaptationTemplate lcA5 = new MQBAdaptationTemplate(0, "", "", "", "", new TranslationItem[0], AdaptationValueTypes.InputHexDataType, "0600", RequestHeader, ResponseHeader, 0, 1, 1.0, 0.0, IsSigned: false, ReversedByteSet: false, RequiresPro: false, new MQBAdaptationOption[0]);
		CodingRequestResult codingRequestResult = await lcA5.UpdateCurrentState("");
		if (codingRequestResult != CodingRequestResult.Success)
		{
			return codingRequestResult;
		}
		string lcBefore = lcA5.CurrentState;
		CodingRequestResult result = await WriteDataToECU(password, UserFriendlyValue, progress, null, value);
		if (await lcA5.UpdateCurrentState("") != CodingRequestResult.Success)
		{
			CodingLogItem.RecordToLog("A5 Long coding backup", "", CodingLogItem.CodingTypes.MQB, "0600", lcBefore, lcBefore, "", RequestHeader, ResponseHeader, "1003");
		}
		else
		{
			string currentState = lcA5.CurrentState;
			if (lcBefore != currentState && await lcA5.Execute("", lcBefore, "A5 Long coding restore", progress, BitHelpers.ConvertHexToBytesX(currentState), skipIfTheSameData: true) != CodingRequestResult.Success)
			{
				CodingLogItem.RecordToLog("A5 Long coding backup", "", CodingLogItem.CodingTypes.MQB, "0600", lcBefore, lcBefore, "", RequestHeader, ResponseHeader, "1003");
			}
		}
		return result;
	}
}
