using System;
using System.Collections.Generic;
using CarScannerMaui.Common;
using CarScannerMaui.OBD2;
using CarScannerMaui.Settings;

namespace CarScannerMaui.ECUModels;

internal class BaseCAN29bitECU : BaseCAN11bitECU
{
	public override ELMFormat ELMFormat => ELMFormat.CAN29bit;

	public override int Protocol { get; set; } = 7;

	public virtual string CANPriority { get; set; } = "18";

	public BaseCAN29bitECU(string name, string requestHeader, string responseHeader)
	{
		Name = name;
		Protocol = 7;
		if (requestHeader.Length == 8)
		{
			CANPriority = requestHeader.Substring(0, 2);
			RequestHeader = requestHeader.Substring(2);
		}
		else if (requestHeader.Length == 6)
		{
			RequestHeader = requestHeader;
		}
		ResponseHeader = responseHeader;
	}

	public BaseCAN29bitECU(string name, string canPriority, string requestHeader, string responseHeader)
		: this(name, canPriority + requestHeader, responseHeader)
	{
	}

	protected override OBDRequest GetATFCTestRequest(IEnumerable<IECU> otherECUs, Action badELMDetectedCallback)
	{
		OBDRequest oBDRequest = new OBDRequest("ATFCSH" + CANPriority + RequestHeader, "", new string[1] { "ATSP" + Protocol.ToString("X1") }, new string[0], Repeat: false);
		oBDRequest.DoNotDecode = true;
		oBDRequest.ResponseReceived += (OBDRequest request, string data) =>
		{
			if (data.Contains("?"))
			{
				App.OBDReader.RemoveFromQueue((OBDRequest oBDRequest2) => oBDRequest2.Header == RequestHeader);
				foreach (IECU otherECU in otherECUs)
				{
					if (((!string.IsNullOrEmpty(otherECU.RequestHeader) && otherECU.GetRequestForCommand("03").BeforeCommands.Contains("ATFCSH" + otherECU.RequestHeader)) || !string.IsNullOrEmpty(otherECU.ExtendedAddress)) && !(otherECU is OBD2Can11bitECU))
					{
						otherECU.IsSelected = false;
						otherECU.Reset();
						BadELMDetected = true;
					}
				}
				MainThreadHelper.InvokeOnMainThread(() =>
				{
					badELMDetectedCallback?.Invoke();
				});
			}
		};
		return oBDRequest;
	}

	public override OBDRequest GetRequestForCommand(string cmd)
	{
		string text = "";
		if (string.IsNullOrEmpty(ResponseHeader) || RequestHeader == "DB33F1")
		{
			if (SharedSettings.Current.UseDefaultInit || !SharedSettings.Current.CustomInitString.Contains("ATCRA"))
			{
				text = "ATAR;";
			}
		}
		else
		{
			text = "ATCRA" + ResponseHeader + ";";
		}
		string text2 = "";
		if (string.IsNullOrEmpty(RequestHeader) || RequestHeader == "7DF")
		{
			text2 = "ATFCSM0;";
		}
		else
		{
			text2 = ((!string.IsNullOrEmpty(ExtendedAddress)) ? $"ATFCSH{CANPriority}{RequestHeader};ATFCSD{ExtendedAddress}300005;ATFCSM1;" : ("ATFCSH" + CANPriority + RequestHeader + ";ATFCSD300005;ATFCSM1;"));
		}
		string text3 = "";
		if (!string.IsNullOrEmpty(ExtendedAddress))
		{
			text3 = "ATCEA" + ExtendedAddress + ";";
		}
		string text4 = "";
		if (!string.IsNullOrEmpty(TesterAddress))
		{
			text4 = "ATTA" + TesterAddress + ";";
		}
		string text5 = "";
		if (!string.IsNullOrEmpty(RequestHeader))
		{
			text5 = "ATSP" + Protocol.ToString("X1") + ";";
		}
		string text6 = "";
		if (!string.IsNullOrEmpty(CANPriority))
		{
			text6 = "ATCP" + CANPriority + ";";
		}
		string text7 = text6 + text5 + AdditionalPreInit + ";" + text2 + text + text3 + text4 + ";";
		foreach (string openSessionCommand in OpenSessionCommands)
		{
			text7 = text7 + openSessionCommand + ";";
		}
		string text8 = AdditionalPostInit + ";";
		foreach (string closeSessionCommand in CloseSessionCommands)
		{
			text8 = text8 + closeSessionCommand + ";";
		}
		text8 += "ATAR;ATFCSM0;ATCEA;ATSTDEF;ATSP0";
		return new OBDRequest(cmd, RequestHeader, text7, text8, Repeat: false)
		{
			ELMFormat = ELMFormat.CAN29bit
		};
	}
}
