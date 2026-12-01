using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using CarScannerMaui.OBD2.PIDS;
using CarScannerMaui.Settings;
using CarScannerMaui.ViewModels;
using Newtonsoft.Json;

namespace CarScannerMaui.OBD2;

public class OBDMultiRequest : OBDRequest
{
	public Dictionary<string, short> Commands { get; protected set; }

	[JsonIgnore]
	public string[] CanFrames { get; private set; }

	public new Dictionary<string, List<PID>> PIDs { get; private set; }

	public int ExpectedDataLength { get; protected set; }

	public static IEnumerable<OBDRequest> Disassemble(OBDMultiRequest mreq)
	{
		List<OBDRequest> list = new List<OBDRequest>(mreq.Command.Length);
		foreach (string key in mreq.Commands.Keys)
		{
			OBDRequest oBDRequest = new OBDRequest(key, mreq.Header, mreq.BeforeCommands, mreq.AfterCommands, mreq.Repeat);
			oBDRequest.SkipCyclesTarget = mreq.SkipCyclesTarget;
			if (mreq.Keys != null && mreq.Keys.Count > 0)
			{
				foreach (KeyValuePair<string, string> key2 in mreq.Keys)
				{
					oBDRequest.Keys[key2.Key] = key2.Value;
				}
			}
			list.Add(oBDRequest);
		}
		return list;
	}

	public OBDMultiRequest(List<OBDRequest> requests, bool repeat, int expectedLength)
	{
		BeforeCommands = new string[0];
		AfterCommands = new string[0];
		Repeat = repeat;
		Header = requests[0].Header;
		Commands = new Dictionary<string, short>(requests.Count);
		PIDs = new Dictionary<string, List<PID>>(requests.Count);
		ExpectedDataLength = expectedLength;
		StringBuilder stringBuilder = new StringBuilder(requests.Count);
		stringBuilder.Append(requests[0].Command);
		if (requests.Count > 1)
		{
			for (int num = 1; num < requests.Count; num++)
			{
				stringBuilder.Append(requests[num].Command.Substring(2));
			}
		}
		foreach (OBDRequest request in requests)
		{
			Commands.TryAdd(request.Command, OBDRequestQueueOptimizer.GetDataLength(request.Command, request.Header));
			if (request.BeforeCommands.Length > BeforeCommands.Length)
			{
				BeforeCommands = request.BeforeCommands;
			}
			if (request.AfterCommands.Length > AfterCommands.Length)
			{
				AfterCommands = request.AfterCommands;
			}
			PIDs.TryAdd(request.Command, request.PIDs.ToList());
			if (request.Keys == null || request.Keys.Count <= 0)
			{
				continue;
			}
			foreach (KeyValuePair<string, string> key in request.Keys)
			{
				Keys[key.Key] = key.Value;
			}
		}
		Command = stringBuilder.ToString();
		Repeat = repeat;
		if (Command.StartsWith("01"))
		{
			ResponseMarker = OBDRequest.GetResponseMarkerFromCommand(Command.Substring(0, 4));
		}
		else if (Command.StartsWith("22"))
		{
			ResponseMarker = OBDRequest.GetResponseMarkerFromCommand(Command.Substring(0, 6));
		}
		else
		{
			int length = Commands.First().Key.Length;
			ResponseMarker = OBDRequest.GetResponseMarkerFromCommand(Command.Substring(0, length));
		}
		bool flag = BeforeCommands.Any((string text5) => text5.Contains("ATCEA") && text5 != "ATCEA");
		if (Command.Length > 14)
		{
			string text = Header;
			if (string.IsNullOrEmpty(text))
			{
				text = App.OBDReader.GetDefaultHeader();
			}
			if (!BeforeCommands.Contains("ATCAF0"))
			{
				BeforeCommands = BeforeCommands.Concat(new string[2] { "ATAL", "ATCAF0" }).ToArray();
			}
			if (!BeforeCommands.Contains("ATFCSM1"))
			{
				ELMFormat eLMFormat = ELMFormat;
				if (eLMFormat == ELMFormat.Unknown)
				{
					if (text.Length == 3)
					{
						eLMFormat = ELMFormat.CAN11bit;
					}
					else if (text.Length >= 6)
					{
						eLMFormat = ELMFormat.CAN29bit;
					}
				}
				if (eLMFormat == ELMFormat.CAN29bit || (eLMFormat == ELMFormat.Unknown && text != null && text.Length == 6))
				{
					string text2 = BeforeCommands.LastOrDefault((string text5) => text5?.StartsWith("ATCP", StringComparison.OrdinalIgnoreCase) ?? false);
					if (string.IsNullOrEmpty(text2))
					{
						text = "18" + text;
					}
					else
					{
						text2 = text2.Replace(" ", "");
						text = text2.Substring(4) + text;
					}
				}
				BeforeCommands = BeforeCommands.Concat(new string[3]
				{
					"ATFCSH" + text,
					"ATFCSD300000",
					"ATFCSM1"
				}).ToArray();
			}
			if (!AfterCommands.Contains("ATCAF1"))
			{
				AfterCommands = AfterCommands.Concat(new string[2] { "ATCAF1", "ATCFC1" }).ToArray();
			}
			if (!AfterCommands.Contains("ATFCSM0"))
			{
				AfterCommands = AfterCommands.Concat(new string[1] { "ATFCSM0" }).ToArray();
			}
			if (!flag && App.OBDReader.STCommandsStupported && SharedSettings.Current.CANRequestSegmentationSTNLevel)
			{
				List<string> list = new List<string>(BeforeCommands);
				List<string> list2 = new List<string>(AfterCommands);
				list.RemoveAll((string text5) => text5 == "ATCAF0" || text5 == "ATAL");
				list2.RemoveAll((string text5) => text5 == "ATCAF1");
				if (string.IsNullOrEmpty(Header))
				{
					list.RemoveAll((string text5) => text5.StartsWith("ATFC"));
					list2.RemoveAll((string text5) => text5 == "ATFCSM0");
					list2.RemoveAll((string text5) => text5 == "ATCFC1");
					list2.RemoveAll((string text5) => text5 == "ATCAF1");
				}
				BeforeCommands = list.ToArray();
				AfterCommands = list2.ToArray();
			}
		}
		else if (Command.StartsWith("22") && !string.IsNullOrEmpty(Header))
		{
			if (!BeforeCommands.Contains("ATFCSM1"))
			{
				string text3 = Header;
				if (string.IsNullOrEmpty(text3))
				{
					text3 = App.OBDReader.GetDefaultHeader();
				}
				ELMFormat eLMFormat2 = ELMFormat;
				if (eLMFormat2 == ELMFormat.Unknown)
				{
					if (text3.Length == 3)
					{
						eLMFormat2 = ELMFormat.CAN11bit;
					}
					else if (text3.Length >= 6)
					{
						eLMFormat2 = ELMFormat.CAN29bit;
					}
				}
				if (eLMFormat2 == ELMFormat.CAN29bit || (eLMFormat2 == ELMFormat.Unknown && text3 != null && text3.Length == 6))
				{
					string text4 = BeforeCommands.LastOrDefault((string text5) => text5?.StartsWith("ATCP", StringComparison.OrdinalIgnoreCase) ?? false);
					if (string.IsNullOrEmpty(text4))
					{
						text3 = "18" + text3;
					}
					else
					{
						text4 = text4.Replace(" ", "");
						text3 = text4.Substring(4) + text3;
					}
				}
				BeforeCommands = BeforeCommands.Concat(new string[3]
				{
					"ATFCSH" + text3,
					"ATFCSD300000",
					"ATFCSM1"
				}).ToArray();
			}
			if (!AfterCommands.Contains("ATFCSM0"))
			{
				AfterCommands = AfterCommands.Concat(new string[1] { "ATFCSM0" }).ToArray();
			}
		}
		CanFrames = PrepareCanFrames(Command, flag);
	}

	public static string[] PrepareCanFrames(string Command, bool hasExtendedAddress)
	{
		int num = 14;
		int num2 = 12;
		int num3 = 14;
		if (hasExtendedAddress)
		{
			num = 12;
			num2 = 10;
			num3 = 12;
		}
		try
		{
			if (Command.Length <= num)
			{
				return new string[1] { Command };
			}
			string text = "1" + (Command.Length / 2).ToString("X3");
			List<string> list = new List<string>();
			list.Add(text + Command.Substring(0, num2));
			int num4 = 1;
			for (int num5 = num2; num5 < Command.Length; num5 += num3)
			{
				int num6 = num5;
				int num7 = num3;
				if (Command.Length < num6 + num7)
				{
					num7 = Command.Length - num6;
				}
				string text2 = Command.Substring(num6, num7);
				text2 = "2" + num4.ToString("X1") + text2;
				list.Add(text2);
				num4++;
				if (num4 > 15)
				{
					num4 = 0;
				}
			}
			return list.ToArray();
		}
		catch (Exception)
		{
			return new string[1] { Command };
		}
	}

	public override bool Equals(object obj)
	{
		OBDMultiRequest oBDMultiRequest = obj as OBDMultiRequest;
		if (obj == null)
		{
			return false;
		}
		if (GetType() != obj.GetType())
		{
			return false;
		}
		if (AfterCommands != null && oBDMultiRequest.AfterCommands != null && !AfterCommands.SequenceEqual(oBDMultiRequest.AfterCommands))
		{
			return false;
		}
		if (BeforeCommands != null && oBDMultiRequest.BeforeCommands != null && !BeforeCommands.SequenceEqual(oBDMultiRequest.BeforeCommands))
		{
			return false;
		}
		if (Command != null && oBDMultiRequest.Command != null && !Command.Equals(oBDMultiRequest.Command))
		{
			return false;
		}
		if (Header != null && oBDMultiRequest.Header != null && !Header.Equals(oBDMultiRequest.Header))
		{
			return false;
		}
		if (Repeat != oBDMultiRequest.Repeat)
		{
			return false;
		}
		if (!Commands.SequenceEqual(oBDMultiRequest.Commands))
		{
			return false;
		}
		return true;
	}

	protected new void FillPIDs()
	{
		_PIDs = new List<PID>();
		PIDs = new Dictionary<string, List<PID>>();
		foreach (KeyValuePair<string, short> cmd in Commands)
		{
			IEnumerable<PID> source = LiveDataPIDModel.PIDCollection.Where((PID pID) => pID != null && pID.Command == cmd.Key);
			if (source.Count() == 0)
			{
				source = App.OBDReader.CurrentCarData.LiveDataPIDs.Where((PID pID) => pID != null && pID.Command == cmd.Key);
			}
			if (!string.IsNullOrEmpty(Header))
			{
				source = source.Where((PID pID) => pID != null && ((pID is CustomPID && (pID as CustomPID).Header == Header) || !(pID is CustomPID)));
			}
			PIDs.TryAdd(cmd.Key, source.ToList());
		}
	}
}
