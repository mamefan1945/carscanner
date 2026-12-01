using System;
using System.Linq;
using System.Threading.Tasks;
using CarScannerMaui.Common;

namespace CarScannerMaui.Coding.DB.HyundaiKia;

internal class CretaTPMSCoding : TPMSCodingBase
{
	public CretaTPMSCoding()
	{
		Name = "TPMS variant 2: Sensor IDs";
		Description = "Compatibility: Hyundai Creta, but not tested";
		MakeChangesToInitialData = false;
		ReadModeAndAddress = "22C002";
		RequestHeader = "7A0";
		ResponseHeader = "7A8";
		WriteModeAndAddress = "2E0403";
		PasswordVisible = false;
		HasCurrentState = true;
		ID1Title = "Front left wheel";
		ID2Title = "Front right wheel";
		ID3Title = "Rear left wheel";
		ID4Title = "Rear right wheel";
		ID5Visible = false;
		OpenSessionCommand = "1003";
		PreWriteCommands = "2711;2712";
		InnerDescription = "This item is compatible only with units, that doesn't request security access code!";
	}

	public override async Task<CodingRequestResult> UpdateCurrentState(string password, IProgress<string> progress = null)
	{
		ID1 = "";
		ID2 = "";
		ID3 = "";
		ID4 = "";
		ID5 = "";
		var (array2, codingRequestResult2) = await GetCurrentStateRawData("");
		if (codingRequestResult2 == CodingRequestResult.Success && array2 != null && array2.Length >= 20)
		{
			ID1 = BitHelpers.ByteArrayToHexString(array2.Skip(4).Take(4).ToArray());
			ID2 = BitHelpers.ByteArrayToHexString(array2.Skip(8).Take(4).ToArray());
			ID4 = BitHelpers.ByteArrayToHexString(array2.Skip(12).Take(4).ToArray());
			ID3 = BitHelpers.ByteArrayToHexString(array2.Skip(16).Take(4).ToArray());
			return CodingRequestResult.Success;
		}
		return CodingRequestResult.InitialDataIncorrect;
	}

	public override async Task<CodingRequestResult> Execute(string password, string value, string UserFriendlyValue, IProgress<string> progress, byte[] originalData = null, bool skipIfTheSameData = false)
	{
		if (ID1.Length != 8 || ID2.Length != 8 || ID3.Length != 8 || ID4.Length != 8)
		{
			return CodingRequestResult.WrongInputValue;
		}
		string checked_value = ID1 + ID2 + ID4 + ID3;
		return await WriteDataToECU(password, $"FL:{ID1}; FR:{ID2}; RL: {ID3}; RR: {ID4}", progress, null, checked_value);
	}
}
