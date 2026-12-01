using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CarScannerMaui.OBD2;
using CarScannerMaui.OBD2.PIDS;
using CarScannerMaui.Settings;

namespace CarScannerMaui.ViewModels;

internal class OBD2InfoModelReportGenerator
{
	private async Task<Dictionary<string, List<string>>> GetSupported()
	{
		string[] pids = new string[5] { "0900", "0920", "0940", "0960", "0980" };
		if (App.OBDReader.CurrentELMFormat == ELMFormat.KWP)
		{
			(new string[1])[0] = "0900";
			List<string> value = new List<string> { "0902", "0904", "0906", "090A" };
			Dictionary<string, List<string>> dictionary = new Dictionary<string, List<string>>();
			foreach (ECUHeader eCUHeader in App.OBDReader.ECUHeaders)
			{
				dictionary.Add(eCUHeader.Id, value);
			}
			return dictionary;
		}
		if (SharedSettings.Current.Mode01Prefix == "22F4")
		{
			for (int num = 0; num < pids.Length; num++)
			{
				pids[num] = "22F8" + pids[num].Substring(2, 2);
			}
		}
		Dictionary<string, string> responseData = new Dictionary<string, string>();
		List<OBDRequest> list = new List<OBDRequest>();
		for (int num2 = 0; num2 < pids.Length; num2++)
		{
			OBDRequest oBDRequest = new OBDRequest(pids[num2], Repeat: false);
			oBDRequest.ResponseReceived += (OBDRequest sender, string text2) =>
			{
				if (text2 != null && !text2.Contains("NO DATA") && text2.Contains(sender.ResponseMarker))
				{
					responseData.Add(sender.Command, text2);
				}
			};
			list.Add(oBDRequest);
		}
		App.OBDReader.ReplaceQueue(list);
		await App.OBDReader.WaitForCommandQueue();
		Dictionary<string, List<string>> dictHeadersSupportedPids = new Dictionary<string, List<string>>();
		foreach (ECUHeader header in App.OBDReader.ECUHeaders)
		{
			dictHeadersSupportedPids.Add(header.Id, new List<string>());
			string[] array = pids;
			foreach (string text in array)
			{
				PID pid = new PID(text, text);
				OBDRequest oBDRequest2 = new OBDRequest(text, Repeat: false, pid);
				oBDRequest2.Payload = header.Id;
				oBDRequest2.ResponseDecoded += (OBDRequest dummyReq2, byte[] data, bool decodeResult, string responseHeader) =>
				{
					if (data != null && data.Length != 0)
					{
						try
						{
							List<string> supported = new SupportedPID(dummyReq2.Command).GetSupported(data);
							dictHeadersSupportedPids[dummyReq2.Payload].AddRange(supported);
						}
						catch (Exception)
						{
						}
					}
				};
				await App.OBDReader.DecodeData(responseData[text], oBDRequest2, header.Id);
			}
		}
		foreach (KeyValuePair<string, List<string>> item in dictHeadersSupportedPids)
		{
			if (item.Value.Count == 0 && App.OBDReader.CurrentProtocolNumber > 2)
			{
				item.Value.AddRange(new string[4] { "0902", "0904", "0906", "090A" });
			}
		}
		return dictHeadersSupportedPids;
	}

	private async Task<List<string>> GetSupportedV2()
	{
		if (App.OBDReader.CurrentELMFormat == ELMFormat.KWP)
		{
			return new List<string> { "0902", "0904", "0906", "090A" };
		}
		string pid_template = "09{0}";
		if (SharedSettings.Current.Mode01Prefix == "22F4")
		{
			pid_template = "22F8{0}";
		}
		int idx = 0;
		List<string> resultPids = new List<string>();
		List<PID> emptyList = new List<PID>(0);
		bool finished;
		do
		{
			string command = string.Format(pid_template, idx.ToString("X2"));
			PID_SupportedPids pid = new PID_SupportedPids(command, emptyList);
			OBDRequest req = new OBDRequest(command, Repeat: false, pid);
			string data = "";
			req.ResponseReceived += (OBDRequest sender, string response) =>
			{
				data = response;
			};
			App.OBDReader.ReplaceQueue(req);
			await App.OBDReader.WaitForCommandQueue();
			string[] reply_lines = OBDDataReader.FilterHexAndNewLineOnly(data).Split(OBDDataReader.line_splitter, StringSplitOptions.RemoveEmptyEntries);
			List<string> headers = App.OBDReader.GetHeaders(req.ResponseMarker, reply_lines, ELMFormat.Unknown);
			finished = true;
			foreach (string item2 in headers)
			{
				await App.OBDReader.DecodeData(data, req, item2);
				if (pid.Value[pid.Value.Length - 1])
				{
					finished = false;
				}
				for (int num = 1; num < pid.Value.Length; num++)
				{
					if (pid.Value[num])
					{
						string item = string.Format(pid_template, (idx + num + 1).ToString("X2"));
						if (!resultPids.Contains(item))
						{
							resultPids.Add(item);
						}
					}
				}
			}
			idx += 32;
		}
		while (!finished);
		return resultPids;
	}

	public async Task<Dictionary<string, List<InformationItem>>> GetInformationItems()
	{
		List<string> supportedPids = await GetSupportedV2();
		supportedPids.AddRange(new string[2] { "1A90", "22F190" });
		List<OBDRequest> list = new List<OBDRequest>();
		Dictionary<string, string> responseData = new Dictionary<string, string>();
		foreach (string item in supportedPids)
		{
			OBDRequest oBDRequest = new OBDRequest(item, Repeat: false);
			oBDRequest.ResponseReceived += (OBDRequest sender, string text) =>
			{
				if (text != null && !text.Contains("NO DATA"))
				{
					responseData.Add(sender.Command, text);
				}
			};
			list.Add(oBDRequest);
		}
		App.OBDReader.ReplaceQueue(list);
		await App.OBDReader.WaitForCommandQueue();
		new Dictionary<string, Dictionary<string, byte[]>>();
		Dictionary<string, List<InformationItem>> result = new Dictionary<string, List<InformationItem>>();
		foreach (ECUHeader header in App.OBDReader.ECUHeaders)
		{
			result.Add(header.Id, new List<InformationItem>());
			foreach (string pid in supportedPids)
			{
				if (!responseData.ContainsKey(pid))
				{
					continue;
				}
				PID pid2 = new PID(pid, pid);
				OBDRequest oBDRequest2 = new OBDRequest(pid, Repeat: false, pid2);
				oBDRequest2.Payload = header.Id;
				oBDRequest2.ResponseDecoded += (OBDRequest dummyRequest2, byte[] data, bool decodeResult, string responseHeader) =>
				{
					try
					{
						if (data != null && data.Length != 0)
						{
							InformationItem informationItem = new InformationItem
							{
								PID = pid,
								RawData = data,
								Header = dummyRequest2.Payload
							};
							informationItem.Decode();
							if (!string.IsNullOrEmpty(informationItem.Title) && !string.IsNullOrEmpty(informationItem.Value))
							{
								informationItem.Title = "== " + informationItem.Title + " == ";
								result[header.Id].Add(informationItem);
							}
						}
					}
					catch (Exception)
					{
					}
				};
				await App.OBDReader.DecodeData(responseData[pid], oBDRequest2, header.Id);
			}
		}
		return result;
	}

	public async Task<string> GetReport()
	{
		Dictionary<string, List<InformationItem>> dictionary = await GetInformationItems();
		StringBuilder stringBuilder = new StringBuilder(32);
		stringBuilder.Append(Translate.GetString("settingsEcuInit_ECUProtocol"));
		stringBuilder.Append(' ');
		string value = StaticLists.Protocols[App.OBDReader.CurrentProtocolNumber];
		stringBuilder.Append(value);
		stringBuilder.Append('\n');
		foreach (string key in dictionary.Keys)
		{
			if (dictionary[key].Count != 0)
			{
				stringBuilder.Append("ECU address/CAN Id: ");
				stringBuilder.Append(key);
				stringBuilder.Append("\n");
				InformationItem[] array = (from informationItem2 in dictionary[key]
					orderby informationItem2.PID == "0908" || informationItem2.PID == "090B", informationItem2.PID == "22F808" || informationItem2.PID == "22F80B", informationItem2.PID descending
					select informationItem2).ToArray();
				foreach (InformationItem informationItem in array)
				{
					stringBuilder.Append(informationItem.Title);
					stringBuilder.Append(": ");
					stringBuilder.Append("\n");
					stringBuilder.Append(informationItem.Value);
					stringBuilder.Append("\n");
				}
				stringBuilder.Append("\n");
			}
		}
		return stringBuilder.ToString().Trim();
	}
}
