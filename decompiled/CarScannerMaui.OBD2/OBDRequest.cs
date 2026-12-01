using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using CarScannerMaui.Common;
using CarScannerMaui.OBD2.PIDS;
using CarScannerMaui.OBD2.VWTP20;
using CarScannerMaui.Settings;
using CarScannerMaui.ViewModels;

namespace CarScannerMaui.OBD2;

[DebuggerDisplay("{Header ?? \"\"}:{Command}")]
public class OBDRequest
{
	public const string KEY_TESTER_PRESENT = "TesterPresent";

	public const string KEY_FC_HEADER = "FC_HEADER";

	public const string KEY_RECEIVE_HEADER = "RCV_HEADER";

	public const string KEY_EXT_ADDR = "EXT_ADDR";

	public const string KEY_EXT_TA = "EXT_TA";

	public const string KEY_ST_FC_REQHEADER = "ST_FC_REQ";

	public const string KEY_ST_FC_RESHEADER = "ST_FC_RES";

	private string _Header = "";

	protected List<PID> _PIDs;

	public string Command { get; set; }

	public string ResponseMarker { get; set; }

	public bool Repeat { get; set; }

	public string Header
	{
		get
		{
			return _Header;
		}
		set
		{
			if (value == null)
			{
				_Header = "";
			}
			else
			{
				_Header = value;
			}
		}
	}

	public string[] BeforeCommands { get; set; }

	public string[] AfterCommands { get; set; }

	public IReadOnlyList<PID> PIDs => _PIDs;

	public bool DoNotDecode { get; set; }

	public int NR78RepeatCounter { get; set; }

	public bool CheckLength { get; set; }

	public string Payload { get; set; } = "";

	public virtual ELMFormat ELMFormat { get; set; }

	public OBDDataReader.OBDModes OBDMode { get; set; }

	public Dictionary<string, string> Keys { get; set; } = new Dictionary<string, string>(1);

	public int SkipCyclesTarget { get; set; }

	public int SkippedCycles { get; set; }

	public IProgress<string> Progress { get; set; }

	public int FailCounter { get; set; }

	public bool UseCustomDecodeDelegate { get; set; }

	public bool ForceManualFlowControl { get; internal set; }

	public int MaxLines { get; set; } = -1;

	public event ResponseReceivedDelegate ResponseReceived;

	public event ResponseDecodedDelegate ResponseDecoded;

	public override string ToString()
	{
		return Header + ":" + Command;
	}

	protected OBDRequest()
		: this("", Repeat: false)
	{
	}

	public OBDRequest(string Command, bool Repeat)
		: this(Command, "", new string[0], new string[0], Repeat, new List<PID>(0))
	{
		FillPIDs();
	}

	public OBDRequest(string Command, string Header, bool Repeat)
		: this(Command, Header, new string[0], new string[0], Repeat, new List<PID>(0))
	{
		FillPIDs();
	}

	public OBDRequest(string Command, bool Repeat, List<PID> pids)
		: this(Command, "", new string[0], new string[0], Repeat, pids)
	{
	}

	public OBDRequest(string Command, bool Repeat, PID pid)
		: this(Command, "", new string[0], new string[0], Repeat, (pid == null) ? new List<PID>(0) : new List<PID>(1) { pid })
	{
	}

	public OBDRequest(string Command, string Header, string BeforeCommand, string AfterCommand, bool Repeat)
		: this(Command, Header, CustomPID.StringToCommands(BeforeCommand), CustomPID.StringToCommands(AfterCommand), Repeat, new List<PID>(0))
	{
		FillPIDs();
	}

	public OBDRequest(string Command, string Header, string[] BeforeCommands, string[] AfterCommands, bool Repeat)
		: this(Command, Header, BeforeCommands, AfterCommands, Repeat, new List<PID>(0))
	{
		FillPIDs();
	}

	public OBDRequest(string Command, string Header, string BeforeCommand, string AfterCommand, bool Repeat, List<PID> pids)
		: this(Command, Header, CustomPID.StringToCommands(BeforeCommand), CustomPID.StringToCommands(AfterCommand), Repeat, pids)
	{
	}

	public OBDRequest(string Command, string Header, string BeforeCommand, string AfterCommand, bool Repeat, List<IPID> pids)
		: this(Command, Header, CustomPID.StringToCommands(BeforeCommand), CustomPID.StringToCommands(AfterCommand), Repeat, pids.Select((IPID iPID) => (PID)iPID).ToList())
	{
	}

	public OBDRequest(string Command, string Header, string BeforeCommand, string AfterCommand, bool Repeat, IPID pid)
		: this(Command, Header, CustomPID.StringToCommands(BeforeCommand), CustomPID.StringToCommands(AfterCommand), Repeat, (pid == null) ? new List<PID>(0) : new List<PID>(1) { (PID)pid })
	{
	}

	public OBDRequest(string Command, string Header, string[] BeforeCommands, string[] AfterCommands, bool Repeat, List<PID> pids)
	{
		if (Command == null)
		{
			Command = "";
		}
		this.Command = Command.Trim();
		this.Repeat = Repeat;
		this.Header = Header.Replace(" ", "");
		this.BeforeCommands = BeforeCommands;
		this.AfterCommands = AfterCommands;
		if (BeforeCommands == null)
		{
			BeforeCommands = new string[0];
		}
		else
		{
			for (int num = 0; num < BeforeCommands.Length; num++)
			{
				if (BeforeCommands[num] == "ATSTDEF")
				{
					BeforeCommands[num] = "ATST" + SharedSettings.Current.GetATST();
				}
				else if (BeforeCommands[num] == "ATSPDEF")
				{
					BeforeCommands[num] = "ATSP" + App.OBDReader.CurrentProtocolNumber.ToString("X");
				}
			}
		}
		if (AfterCommands == null)
		{
			AfterCommands = new string[0];
		}
		else
		{
			for (int num2 = 0; num2 < AfterCommands.Length; num2++)
			{
				if (AfterCommands[num2] == "ATSTDEF")
				{
					AfterCommands[num2] = "ATST" + SharedSettings.Current.GetATST();
				}
				else if (AfterCommands[num2] == "ATSPDEF")
				{
					AfterCommands[num2] = "ATSP" + App.OBDReader.CurrentProtocolNumber.ToString("X");
				}
			}
		}
		ResponseMarker = GetResponseMarkerFromCommand(Command);
		if (pids == null)
		{
			FillPIDs();
		}
		else
		{
			_PIDs = pids;
		}
		if (Header == "000" && Command.StartsWith("VWTP"))
		{
			ELMFormat = ELMFormat.VwTp20;
			string[] array = Command.Split(VWTPManager.CmdSplitter, StringSplitOptions.RemoveEmptyEntries);
			if (array.Length == 3)
			{
				string cmd = array[2];
				ResponseMarker = GetResponseMarkerFromCommand(cmd);
			}
		}
		try
		{
			OverrideFlowControl();
		}
		catch (Exception)
		{
		}
	}

	private void OverrideFlowControl()
	{
		if (Header == "000")
		{
			return;
		}
		switch (SharedSettings.Current.FlowControlOverrideMode)
		{
		case FlowControlOverrides.Off:
			break;
		case FlowControlOverrides.ForceOnForAll:
			if (string.IsNullOrEmpty(Header))
			{
				break;
			}
			if (Header.Length == 3)
			{
				bool flag = BeforeCommands.Any((string text6) => text6.StartsWith("ATFCSH"));
				bool flag2 = BeforeCommands.Any((string text6) => text6.StartsWith("ATFCSD"));
				bool flag3 = BeforeCommands.Any((string text6) => text6 == "ATFCSM1");
				if (flag2 | flag | flag3)
				{
					List<string> list3 = new List<string>(BeforeCommands);
					if (flag)
					{
						list3.Add("ATFCSH" + Header);
					}
					if (flag2)
					{
						list3.Add("ATFCSD300000");
					}
					if (flag3)
					{
						list3.Add("ATFCSM1");
					}
					BeforeCommands = list3.ToArray();
				}
				if (!AfterCommands.Contains("ATFCSM0"))
				{
					AfterCommands = AfterCommands.Concat(new string[1] { "ATFCSM0" }).ToArray();
				}
			}
			else if (Header.Length == 6 && BeforeCommands.Any((string text6) => text6.StartsWith("ATCP")))
			{
				bool flag4 = BeforeCommands.Any((string text6) => text6.StartsWith("ATFCSH"));
				bool flag5 = BeforeCommands.Any((string text6) => text6.StartsWith("ATFCSD"));
				bool flag6 = BeforeCommands.Any((string text6) => text6 == "ATFCSM1");
				if (flag5 | flag4 | flag6)
				{
					List<string> list4 = new List<string>(BeforeCommands);
					if (flag4)
					{
						string text = BeforeCommands.FirstOrDefault((string text6) => text6.StartsWith("ATCP")).Substring(4);
						list4.Add("ATFCSH" + text + Header);
					}
					if (flag5)
					{
						list4.Add("ATFCSD300000");
					}
					if (flag6)
					{
						list4.Add("ATFCSM1");
					}
					BeforeCommands = list4.ToArray();
				}
				if (!AfterCommands.Contains("ATFCSM0"))
				{
					AfterCommands = AfterCommands.Concat(new string[1] { "ATFCSM0" }).ToArray();
				}
			}
			else
			{
				if (Header.Length != 6 || !Header.StartsWith("DA"))
				{
					break;
				}
				bool flag7 = BeforeCommands.Any((string text6) => text6.StartsWith("ATFCSH"));
				bool flag8 = BeforeCommands.Any((string text6) => text6.StartsWith("ATFCSD"));
				bool flag9 = BeforeCommands.Any((string text6) => text6 == "ATFCSM1");
				string text2 = BeforeCommands.FirstOrDefault((string text6) => text6.StartsWith("ATCP"));
				string text3 = App.OBDReader.ELMStatus.CAN29bitPriority;
				if (text2 != null && text2.Length >= 4)
				{
					text3 = text2.Substring(2).Trim();
				}
				if (flag8 | flag7 | flag9)
				{
					List<string> list5 = new List<string>(BeforeCommands);
					if (flag7)
					{
						list5.Add("ATFCSH" + text3 + Header);
					}
					if (flag8)
					{
						list5.Add("ATFCSD300000");
					}
					if (flag9)
					{
						list5.Add("ATFCSM1");
					}
					BeforeCommands = list5.ToArray();
				}
				if (!AfterCommands.Contains("ATFCSM0"))
				{
					AfterCommands = AfterCommands.Concat(new string[1] { "ATFCSM0" }).ToArray();
				}
			}
			break;
		case FlowControlOverrides.ForceOnFor7Ex:
			if (string.IsNullOrEmpty(Header))
			{
				break;
			}
			if (Header.Length == 3 && Header.StartsWith("7E"))
			{
				bool flag10 = BeforeCommands.Any((string text6) => text6.StartsWith("ATFCSH"));
				bool flag11 = BeforeCommands.Any((string text6) => text6.StartsWith("ATFCSD"));
				bool flag12 = BeforeCommands.Any((string text6) => text6 == "ATFCSM1");
				if (flag11 | flag10 | flag12)
				{
					List<string> list8 = new List<string>(BeforeCommands);
					if (flag10)
					{
						list8.Add("ATFCSH" + Header);
					}
					if (flag11)
					{
						list8.Add("ATFCSD300000");
					}
					if (flag12)
					{
						list8.Add("ATFCSM1");
					}
					BeforeCommands = list8.ToArray();
				}
				if (!AfterCommands.Contains("ATFCSM0"))
				{
					AfterCommands = AfterCommands.Concat(new string[1] { "ATFCSM0" }).ToArray();
				}
			}
			else
			{
				if (Header.Length != 6 || !Header.StartsWith("DA"))
				{
					break;
				}
				bool flag13 = BeforeCommands.Any((string text6) => text6.StartsWith("ATFCSH"));
				bool flag14 = BeforeCommands.Any((string text6) => text6.StartsWith("ATFCSD"));
				bool flag15 = BeforeCommands.Any((string text6) => text6 == "ATFCSM1");
				string text4 = BeforeCommands.FirstOrDefault((string text6) => text6.StartsWith("ATCP"));
				string text5 = App.OBDReader.ELMStatus.CAN29bitPriority;
				if (text4 != null && text4.Length >= 4)
				{
					text5 = text4.Substring(2).Trim();
				}
				if (flag14 | flag13 | flag15)
				{
					List<string> list9 = new List<string>(BeforeCommands);
					if (flag13)
					{
						list9.Add("ATFCSH" + text5 + Header);
					}
					if (flag14)
					{
						list9.Add("ATFCSD300000");
					}
					if (flag15)
					{
						list9.Add("ATFCSM1");
					}
					BeforeCommands = list9.ToArray();
				}
				if (!AfterCommands.Contains("ATFCSM0"))
				{
					AfterCommands = AfterCommands.Concat(new string[1] { "ATFCSM0" }).ToArray();
				}
			}
			break;
		case FlowControlOverrides.ForceOffForAll:
			if (string.IsNullOrEmpty(Header))
			{
				break;
			}
			if (BeforeCommands.Length != 0 && BeforeCommands.Any((string text6) => text6.StartsWith("ATFC")))
			{
				List<string> list6 = new List<string>(BeforeCommands);
				list6.RemoveAll((string text6) => text6.StartsWith("ATFC"));
				BeforeCommands = list6.ToArray();
			}
			if (AfterCommands.Length != 0 && Array.IndexOf(AfterCommands, "ATFCSM0") >= 0)
			{
				List<string> list7 = new List<string>(AfterCommands);
				list7.RemoveAll((string text6) => text6 == "ATFCSM0");
				AfterCommands = list7.ToArray();
			}
			break;
		case FlowControlOverrides.ForceOffFor7Ex:
			if (string.IsNullOrEmpty(Header) || !Header.StartsWith("7E"))
			{
				break;
			}
			if (BeforeCommands.Length != 0 && BeforeCommands.Any((string text6) => text6.StartsWith("ATFC")))
			{
				List<string> list = new List<string>(BeforeCommands);
				list.RemoveAll((string text6) => text6.StartsWith("ATFC"));
				BeforeCommands = list.ToArray();
			}
			if (AfterCommands.Length != 0 && Array.IndexOf(AfterCommands, "ATFCSM0") >= 0)
			{
				List<string> list2 = new List<string>(AfterCommands);
				list2.RemoveAll((string text6) => text6 == "ATFCSM0");
				AfterCommands = list2.ToArray();
			}
			break;
		}
	}

	protected void FillPIDs()
	{
		List<PID> list = new List<PID>(LiveDataPIDModel.PIDCollection).Where((PID pID) => pID != null && pID.Command == Command).ToList();
		if (list.Count == 0)
		{
			list = App.OBDReader.CurrentCarData.LiveDataPIDs.Where((PID pID) => pID != null && pID.Command == Command).ToList();
		}
		if (!string.IsNullOrEmpty(Header))
		{
			list = list.Where((PID pID) => pID != null && ((pID is CustomPID && (pID as CustomPID).Header == Header) || !(pID is CustomPID))).ToList();
		}
		_PIDs = list;
	}

	public override bool Equals(object obj)
	{
		OBDRequest oBDRequest = obj as OBDRequest;
		if (obj == null)
		{
			return false;
		}
		if (GetType() != obj.GetType())
		{
			return false;
		}
		if (AfterCommands != null && oBDRequest.AfterCommands != null && !ArrayHelpers.ArrayEquals(AfterCommands, oBDRequest.AfterCommands))
		{
			return false;
		}
		if (BeforeCommands != null && oBDRequest.BeforeCommands != null && !ArrayHelpers.ArrayEquals(BeforeCommands, oBDRequest.BeforeCommands))
		{
			return false;
		}
		if (Command != null && oBDRequest.Command != null && !Command.Equals(oBDRequest.Command))
		{
			return false;
		}
		if (Header != null && oBDRequest.Header != null && !Header.Equals(oBDRequest.Header))
		{
			return false;
		}
		if (Repeat != oBDRequest.Repeat)
		{
			return false;
		}
		return true;
	}

	public static string GetResponseMarkerFromCommand(string cmd)
	{
		if (string.IsNullOrEmpty(cmd))
		{
			return "";
		}
		if (cmd == "ATRV")
		{
			return "";
		}
		if (cmd.StartsWith("AT", StringComparison.OrdinalIgnoreCase))
		{
			return "";
		}
		if (cmd.Length == 8)
		{
			if (cmd.StartsWith("18") || cmd.StartsWith("13") || cmd.StartsWith("19"))
			{
				cmd = cmd.Substring(0, 2);
			}
		}
		else if (cmd.Length == 4 && cmd.StartsWith("19"))
		{
			cmd = cmd.Substring(0, 2);
		}
		else if (cmd.Length == 6)
		{
			if (cmd.StartsWith("13") || cmd.StartsWith("17") || cmd == "13FFFF")
			{
				cmd = cmd.Substring(0, 2);
			}
			else if (cmd.StartsWith("19"))
			{
				cmd = cmd.Substring(0, 4);
			}
		}
		else if (cmd.Length == 12 && cmd.StartsWith("1906"))
		{
			cmd = cmd.Substring(0, 10);
		}
		else if (cmd.Length == 4 && cmd.StartsWith("13"))
		{
			cmd = "13";
		}
		else if (cmd.Length > 6 && cmd.StartsWith("2F"))
		{
			cmd = cmd.Substring(0, 6);
		}
		else if (cmd.StartsWith("23"))
		{
			cmd = "23";
		}
		else if (cmd.StartsWith("3D"))
		{
			cmd = cmd.Substring(0, 2);
		}
		else if (cmd.Length >= 6 && cmd.StartsWith("2E"))
		{
			cmd = cmd.Substring(0, 6);
		}
		if (cmd.Length > 6 && cmd.StartsWith("A8"))
		{
			cmd = cmd.Substring(0, 2);
		}
		if (cmd.Length == 8 && cmd.StartsWith("21") && cmd.EndsWith("8001"))
		{
			return "61FF";
		}
		if (cmd.Length == 6 && cmd.StartsWith("AA"))
		{
			return cmd.Substring(4, 2);
		}
		if (cmd.StartsWith("23"))
		{
			return "63";
		}
		try
		{
			string input = cmd.Substring(0, 2);
			int num = 0;
			num = BitHelpers.ConvertHexToInt(input);
			num += 64;
			if (cmd.Length == 2)
			{
				return num.ToString("X2", CultureInfo.InvariantCulture);
			}
			if (cmd.Length >= 6 && num == 65 && App.OBDReader.CurrentELMFormat == ELMFormat.CAN11bit)
			{
				return num.ToString("X2", CultureInfo.InvariantCulture) + cmd.Substring(2, 2);
			}
			if (cmd.Length == 6)
			{
				if (App.OBDReader != null && SharedSettings.Current.DaihatsuKLine && (App.OBDReader.CurrentELMFormat == ELMFormat.KWP || App.OBDReader.CurrentELMFormat == ELMFormat.Unknown))
				{
					return num.ToString("X2", CultureInfo.InvariantCulture) + cmd.Substring(2, 2);
				}
				_ = cmd[0];
				_ = 48;
				return num.ToString("X2", CultureInfo.InvariantCulture) + cmd.Substring(2);
			}
			if (cmd.Length == 8 && cmd.StartsWith("2C"))
			{
				return num.ToString("X2", CultureInfo.InvariantCulture) + cmd.Substring(2, 2);
			}
			if (cmd.StartsWith("2C"))
			{
				return num.ToString("X2", CultureInfo.InvariantCulture) + cmd.Substring(2, 2);
			}
			if (cmd.Length == 8)
			{
				return num.ToString("X2", CultureInfo.InvariantCulture) + cmd.Substring(2, 4);
			}
			if (num == 98 && cmd.Length >= 10)
			{
				return num.ToString("X2", CultureInfo.InvariantCulture) + cmd.Substring(2, 4);
			}
			if ((cmd.Length == 12 || cmd.Length == 16) && App.OBDReader.CurrentELMFormat == ELMFormat.CAN29bit && SharedSettings.Current.SelectedBrand == "Volvo")
			{
				string text = cmd.Substring(4, 4);
				byte b2 = byte.Parse(text.Substring(0, 2), NumberStyles.HexNumber);
				return ((byte)(b2 + 64)).ToString("X2") + text.Substring(2);
			}
			if (SharedSettings.Current.DecodeMUT2Compatible && App.OBDReader != null && (App.OBDReader.CurrentELMFormat == ELMFormat.KWP || App.OBDReader.CurrentELMFormat == ELMFormat.Unknown) && cmd.Length == 4 && cmd.StartsWith("A", StringComparison.Ordinal))
			{
				return num.ToString("X2", CultureInfo.InvariantCulture);
			}
			return num.ToString("X2", CultureInfo.InvariantCulture) + cmd.Substring(2);
		}
		catch
		{
			return "";
		}
	}

	public void OnResponseReceived(string data)
	{
		ResponseReceived?.Invoke(this, data);
	}

	public void OnResponseDecoded(byte[] data, bool decodeResult, string responseHeader)
	{
		ResponseDecoded?.Invoke(this, data, decodeResult, responseHeader);
	}
}
