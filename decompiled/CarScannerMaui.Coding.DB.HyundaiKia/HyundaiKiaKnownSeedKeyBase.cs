using System;
using System.Collections.Generic;
using CarScannerMaui.Common;
using CarScannerMaui.OBD2;

namespace CarScannerMaui.Coding.DB.HyundaiKia;

internal class HyundaiKiaKnownSeedKeyBase
{
	private Dictionary<string, string> seedKeyDB = new Dictionary<string, string>();

	private string requestHeader;

	private string responseHeader;

	private int attemptsMax;

	private int getSeedfunctionId = 1;

	private int attemptsCurrent;

	private const string MAX_ATTEMPTS = "MAX_ATTEMPTS";

	public bool KeySuccess { get; protected set; }

	public HyundaiKiaKnownSeedKeyBase(string requestHeader, string responseHeader, int attemptsMax = 10, int getSeedfunctionId = 1)
	{
		this.requestHeader = requestHeader;
		this.responseHeader = responseHeader;
		this.getSeedfunctionId = getSeedfunctionId;
		this.attemptsMax = attemptsMax;
	}

	public OBDRequest GetRequest(string beforeCommands, string afterCommands)
	{
		OBDRequest oBDRequest = new OBDRequest("27" + getSeedfunctionId.ToString("X2"), requestHeader, beforeCommands, afterCommands, Repeat: false)
		{
			DoNotDecode = false
		};
		attemptsCurrent = 0;
		oBDRequest.Keys["MAX_ATTEMPTS"] = attemptsMax.ToString();
		oBDRequest.ResponseReceived += Req_GetSeedResponseReceived;
		KeySuccess = false;
		oBDRequest.ResponseDecoded += Req_ResponseDecoded;
		return oBDRequest;
	}

	private void Req_ResponseDecoded(OBDRequest request, byte[] data, bool decodeResult, string responseHeader)
	{
		if (data == null && data.Length == 0)
		{
			if (attemptsCurrent < attemptsMax)
			{
				App.OBDReader.InsertRequestInQueue(request);
			}
			return;
		}
		string key = BitHelpers.ByteArrayToHexString(data);
		if (seedKeyDB.TryGetValue(key, out string value))
		{
			int funcSendKey = getSeedfunctionId + 1;
			OBDRequest oBDRequest = new OBDRequest("27" + funcSendKey.ToString("X2") + value, request.Header, request.BeforeCommands, request.AfterCommands, Repeat: false);
			oBDRequest.ResponseReceived += (OBDRequest sendKeyReq2, string text) =>
			{
				if (text != null && OBDDataReader.FilterHexAndNewLineOnly(text).Contains("67" + funcSendKey.ToString("X2")))
				{
					KeySuccess = true;
				}
				if (!KeySuccess && attemptsCurrent < attemptsMax)
				{
					App.OBDReader.InsertRequestInQueue(request);
				}
			};
			App.OBDReader.InsertRequestInQueue(oBDRequest);
		}
		else if (attemptsCurrent < attemptsMax)
		{
			App.OBDReader.InsertRequestInQueue(request);
		}
	}

	private void Req_GetSeedResponseReceived(OBDRequest request, string data)
	{
		attemptsCurrent++;
		if (attemptsCurrent > attemptsMax)
		{
			request.DoNotDecode = true;
		}
	}

	public void FillDictionaryFromString(string input)
	{
		string[] array = input.Split(new char[3] { '\n', '\r', ';' }, StringSplitOptions.RemoveEmptyEntries);
		foreach (string text in array)
		{
			if (text.Contains('='))
			{
				string[] array2 = text.Split(new char[1] { '=' }, StringSplitOptions.RemoveEmptyEntries);
				if (array2.Length == 2)
				{
					seedKeyDB[array2[0]] = array2[1];
				}
			}
		}
	}
}
