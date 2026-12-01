using System;
using System.Text;
using System.Threading.Tasks;
using CarScannerMaui.Common;
using CarScannerMaui.OBD2;

namespace CarScannerMaui.Coding.DB.MQB;

internal class FPAUserFriendlyCoding : FPACoding
{
	public FPAUserFriendlyCoding()
	{
		ValueType = AdaptationValueTypes.OptionType;
		Options.Clear();
		Name = Translate.GetString("codingDB_FPAEasyCoding_Name");
		Description = Translate.GetString("codingDB_FPAEasyCoding_Description");
		InnerDescription = Translate.GetString("codingDB_FPAEasyCoding_InnerDescription");
	}

	public override async Task<CodingRequestResult> UpdateCurrentState(string password, IProgress<string> progress = null)
	{
		Options.Clear();
		CurrentState = MQBAdaptationTemplate.UNKNOWN_TITLE;
		HasCurrentState = true;
		DatasetVersion = "";
		EcuPartAndSW = "";
		CodingRequestResult codingRequestResult = await new MQBEasyCodingItem("F182", "19", "", "", (byte[] data, string value, MQBEasyCodingItem coding) => data, (byte[] data, MQBEasyCodingItem coding) =>
		{
			EcuPartAndSW = coding.Device;
			string text3 = Encoding.ASCII.GetString(data);
			DatasetVersion = text3.Substring(3, 2);
			return DatasetVersion;
		}).UpdateCurrentState("", progress);
		if (codingRequestResult != CodingRequestResult.Success)
		{
			CurrentState = MQBAdaptationTemplate.UNSUPPORTED_TITLE;
			return codingRequestResult;
		}
		if (!EcuPartAndSW.Contains("3Q0907530"))
		{
			CurrentState = MQBAdaptationTemplate.UNSUPPORTED_TITLE;
			return codingRequestResult;
		}
		string text = EcuPartAndSW.Trim().Replace("3Q0907530", "");
		if (text.Length >= 2)
		{
			Address = 2944;
		}
		else
		{
			Address = 9096;
		}
		DataLengthFormatLength = 4;
		DataLength = 4352;
		try
		{
			string text2 = PackageFileReader.ReadFileToString("vag.fpa3Q0907530." + DatasetVersion);
			originalBytes = BitHelpers.ConvertHexToBytesX(text2);
			Model = new FPAModel(originalBytes, DatasetVersion);
			HasCurrentState = false;
			CurrentState = "Ver.: " + DatasetVersion;
			MQBAdaptationOption item = new MQBAdaptationOption(MQBAdaptationTemplate.DisableOption.Title + " (" + DatasetVersion + ")", text2);
			MQBAdaptationOption item2 = new MQBAdaptationOption(MQBAdaptationTemplate.EnableOption.Title + " (" + DatasetVersion + ")", MakeEnableOptionValue());
			MQBAdaptationOption item3 = new MQBAdaptationOption(Translate.GetString("coding_KeyOnOffReset"), "1102");
			Options.Clear();
			Options.Add(item2);
			Options.Add(item);
			Options.Add(item3);
		}
		catch (Exception)
		{
			HasCurrentState = true;
			CurrentState = MQBAdaptationTemplate.UNSUPPORTED_TITLE + $" (Ver.: {DatasetVersion} / {text})";
		}
		return CodingRequestResult.Success;
	}

	private string MakeEnableOptionValue()
	{
		foreach (FPAProfile profile in Model.Profiles)
		{
			switch (profile.Value)
			{
			case 1:
			case 3:
			case 4:
			case 5:
			case 6:
			case 7:
			case 10:
			case 11:
				profile.ReturnAfterRestart = profile.Value;
				break;
			}
		}
		foreach (FPAControl control in Model.Controls)
		{
			if (control.ControlType > 0 && control.ControlType <= 55)
			{
				control.SaveOnRestart = true;
			}
		}
		return BitHelpers.ByteArrayToHexString(Model.GetBytes());
	}

	public override async Task<CodingRequestResult> Execute(string password, string value, string UserFriendlyValue, IProgress<string> progress, byte[] originalData = null, bool skipIfTheSameData = false)
	{
		if (value == "1102")
		{
			BuildDefaultBeforeAndAfterCommands();
			OBDRequest pid = new OBDRequest("1102", "710", BeforeCommands, AfterCommands, Repeat: false);
			App.OBDReader.ReplaceQueue(pid);
			await App.OBDReader.WaitForCommandQueue();
			return CodingRequestResult.Success;
		}
		originalData = originalBytes;
		return await WriteDataToECU(password, UserFriendlyValue, progress, originalData, value);
	}
}
