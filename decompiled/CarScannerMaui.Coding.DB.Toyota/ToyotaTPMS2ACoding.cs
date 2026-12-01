using System;
using System.Linq;
using System.Threading.Tasks;
using CarScannerMaui.Common;
using CarScannerMaui.OBD2;

namespace CarScannerMaui.Coding.DB.Toyota;

internal class ToyotaTPMS2ACoding : CustomizableCodingTemplate
{
	private string _ID1 = "";

	private string _ID2 = "";

	private string _ID3 = "";

	private string _ID4 = "";

	public string ID1
	{
		get
		{
			return _ID1;
		}
		set
		{
			_ID1 = value;
			OnPropertyChanged("ID1");
		}
	}

	public string ID2
	{
		get
		{
			return _ID2;
		}
		set
		{
			_ID2 = value;
			OnPropertyChanged("ID2");
		}
	}

	public string ID3
	{
		get
		{
			return _ID3;
		}
		set
		{
			_ID3 = value;
			OnPropertyChanged("ID3");
		}
	}

	public string ID4
	{
		get
		{
			return _ID4;
		}
		set
		{
			_ID4 = value;
			OnPropertyChanged("ID4");
		}
	}

	public ToyotaTPMS2ACoding()
	{
		Name = "TPMS sensors registration";
		Description = "Experimental feature!";
		InnerDescription = "";
		RequiresPro = false;
		RequestHeader = "750";
		ResponseHeader = "758";
		ExtendedAddress = "2A";
		TesterAddress = "2A";
		ReadModeAndAddress = "";
		WriteModeAndAddress = "3B0E";
		Protocol = "6";
		ATST = "96";
		PreReadCommands = "";
		PreWriteCommands = "105F;211B;2109;2106";
		MakeChangesToInitialData = false;
		ValueType = AdaptationValueTypes.ToyotaTPMSSensor;
		Group = CodingGroup.TPMS;
	}

	public override async Task<CodingRequestResult> UpdateCurrentState(string password, IProgress<string> progress = null)
	{
		ID1 = "";
		ID2 = "";
		ID3 = "";
		ID4 = "";
		BuildDefaultBeforeAndAfterCommands();
		OBDRequest oBDRequest = new OBDRequest("210F", GetRequestHeaderForELM327(), BeforeCommands, AfterCommands, Repeat: false);
		OBDRequest oBDRequest2 = new OBDRequest("2110", GetRequestHeaderForELM327(), BeforeCommands, AfterCommands, Repeat: false);
		OBDRequest oBDRequest3 = new OBDRequest("2111", GetRequestHeaderForELM327(), BeforeCommands, AfterCommands, Repeat: false);
		OBDRequest oBDRequest4 = new OBDRequest("2112", GetRequestHeaderForELM327(), BeforeCommands, AfterCommands, Repeat: false);
		oBDRequest.ResponseDecoded += Get_ResponseDecoded;
		oBDRequest2.ResponseDecoded += Get_ResponseDecoded;
		oBDRequest3.ResponseDecoded += Get_ResponseDecoded;
		oBDRequest4.ResponseDecoded += Get_ResponseDecoded;
		App.OBDReader.ReplaceQueue(new OBDRequest[4] { oBDRequest, oBDRequest2, oBDRequest3, oBDRequest4 });
		await App.OBDReader.WaitForCommandQueue();
		return CodingRequestResult.Success;
	}

	private void Get_ResponseDecoded(OBDRequest request, byte[] data, bool decodeResult, string responseHeader)
	{
		if (data == null || data.Length < 4)
		{
			return;
		}
		string ascii = BitHelpers.ByteArrayToHexString(data);
		while (ascii.Length > 7)
		{
			ascii = ascii.Substring(1);
		}
		MainThreadHelper.InvokeOnMainThread(() =>
		{
			switch (request.Command)
			{
			case "210F":
				ID1 = ascii;
				break;
			case "2110":
				ID2 = ascii;
				break;
			case "2111":
				ID3 = ascii;
				break;
			case "2112":
				ID4 = ascii;
				break;
			}
		});
	}

	private string BuildExecuteCommand()
	{
		byte[] first = new byte[2] { 0, 4 };
		byte[] second = BitHelpers.ConvertHexToBytesX(ID1);
		byte[] second2 = BitHelpers.ConvertHexToBytesX(ID2);
		byte[] second3 = BitHelpers.ConvertHexToBytesX(ID3);
		string text = BitHelpers.ByteArrayToHexString(Enumerable.Concat(second: BitHelpers.ConvertHexToBytesX(ID4), first: first.Concat(second).Concat(second2).Concat(second3)).ToArray());
		if (PreWriteDataProcessor != null)
		{
			try
			{
				byte[] input = BitHelpers.ConvertHexToBytesX(text);
				text = BitHelpers.ByteArrayToHexString(PreWriteDataProcessor.ProcessData(input));
			}
			catch (Exception)
			{
			}
		}
		return text;
	}

	public override Task<CodingRequestResult> Execute(string password, string value, string UserFriendlyValue, IProgress<string> progress, byte[] originalData = null, bool skipIfTheSameData = false)
	{
		string value2 = BuildExecuteCommand();
		return base.Execute(password, value2, UserFriendlyValue, progress, originalData, skipIfTheSameData);
	}
}
