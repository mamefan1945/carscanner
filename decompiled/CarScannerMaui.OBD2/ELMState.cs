using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using CarScannerMaui.Common;

namespace CarScannerMaui.OBD2;

internal class ELMState : INotifyPropertyChanged
{
	public enum FlowControlModes
	{
		Auto_0,
		UserDefinedFull_1,
		UserDefinedData_2
	}

	public enum KWPBaudRates
	{
		BAUD_10400 = 10,
		BAUD_4800 = 48,
		BAUD_9600 = 96
	}

	private string _ATST = "32";

	private string _ATCRA = "";

	private string _ATCM = "";

	private string _ATCF = "";

	private Dictionary<string, string> STFlowControlPairs = new Dictionary<string, string>(1);

	private int _NoFinishCharacterErrors;

	private int _WrongNewLineCharactersCounter;

	private int _LostCANMultiframeCounter;

	private bool _ELMUnexpectedResetDetected;

	public int Protocol { get; set; }

	public string ATST
	{
		get
		{
			return _ATST;
		}
		private set
		{
			_ATST = value;
			if (int.TryParse(value, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var result))
			{
				ATSTms = result * 4;
			}
		}
	}

	public int ATSTms { get; private set; }

	public string Header { get; private set; } = "";

	public bool DisplayHeaders { get; private set; }

	public bool InsertSpaces { get; private set; } = true;

	public bool DisplayEcho { get; private set; } = true;

	public int AdaptiveTimings { get; private set; } = 1;

	public bool ATAL { get; private set; }

	public bool ResponsesOn { get; private set; } = true;

	public string TesterAddress { get; private set; } = "F1";

	public bool LineFeeds { get; private set; } = true;

	public string ATCRA
	{
		get
		{
			return _ATCRA;
		}
		private set
		{
			_ATCRA = value;
			_ATCM = value;
			_ATCF = value;
		}
	}

	public string ATCM
	{
		get
		{
			return _ATCM;
		}
		private set
		{
			_ATCM = value;
			_ATCRA = "";
		}
	}

	public string ATCF
	{
		get
		{
			return _ATCF;
		}
		private set
		{
			_ATCF = value;
			_ATCRA = "";
		}
	}

	public bool DisplayDLC { get; private set; }

	public FlowControlModes FlowControlMode { get; private set; }

	public string FlowControlHeader { get; private set; } = "";

	public string FlowControlData { get; private set; } = "";

	public string ATPB { get; private set; } = "";

	public string ATCEA { get; private set; } = "";

	public bool CANAutoFormat_CAF { get; private set; } = true;

	public bool CANFlowControl_CFC { get; private set; } = true;

	public string CAN29bitPriority { get; private set; } = "18";

	public bool STNTransmitSegmentation { get; private set; }

	public bool STNReceiveSegmentation { get; private set; }

	public bool VariableDLC { get; set; }

	public KWPBaudRates KWPBaudRate { get; private set; } = KWPBaudRates.BAUD_10400;

	public string ATIIA { get; private set; } = "33";

	public bool ELMSupportsATS0 { get; internal set; } = true;

	public string LastSentCommand { get; private set; }

	public int NoFinishCharacterErrors
	{
		get
		{
			return _NoFinishCharacterErrors;
		}
		set
		{
			if (_NoFinishCharacterErrors != value)
			{
				_NoFinishCharacterErrors = value;
				OnPropertyChanged("NoFinishCharacterErrors");
			}
		}
	}

	public int WrongNewLineCharactersCounter
	{
		get
		{
			return _WrongNewLineCharactersCounter;
		}
		set
		{
			if (value != _WrongNewLineCharactersCounter)
			{
				_WrongNewLineCharactersCounter = value;
				OnPropertyChanged("WrongNewLineCharactersCounter");
			}
		}
	}

	public int LostCANMultiframeCounter
	{
		get
		{
			return _LostCANMultiframeCounter;
		}
		set
		{
			if (value != _LostCANMultiframeCounter)
			{
				_LostCANMultiframeCounter = value;
				OnPropertyChanged("LostCANMultiframeCounter");
			}
		}
	}

	public bool ELMUnexpectedResetDetected
	{
		get
		{
			return _ELMUnexpectedResetDetected;
		}
		set
		{
			if (value != _ELMUnexpectedResetDetected)
			{
				_ELMUnexpectedResetDetected = value;
				OnPropertyChanged("ELMUnexpectedResetDetected");
			}
		}
	}

	public HashSet<string> ATCommandsNotSupported { get; private set; } = new HashSet<string>();

	public event PropertyChangedEventHandler PropertyChanged;

	public void SetSTNTransmitSegmentation(bool value)
	{
		STNTransmitSegmentation = value;
	}

	public void SetSTNReceiveSegmentation(bool value)
	{
		STNReceiveSegmentation = value;
	}

	public bool HasSTFlowControlPair(string header1, string header2)
	{
		if (header1 == null || header2 == null)
		{
			return false;
		}
		if (STFlowControlPairs.TryGetValue(header1, out string value) && value == header2)
		{
			return true;
		}
		return false;
	}

	public void UpdateStatusFromCommand(string cmd)
	{
		if (cmd != null)
		{
			LastSentCommand = cmd;
		}
		try
		{
			if (cmd == null || cmd.Length < 2 || (cmd[1] != 't' && cmd[1] != 'T'))
			{
				return;
			}
			if (cmd.IndexOf(' ') >= 0)
			{
				cmd = cmd.Replace(" ", "");
			}
			cmd = cmd.ToUpperInvariant();
			if (cmd.StartsWith("ATSPA"))
			{
				Protocol = 0;
				return;
			}
			if (cmd.StartsWith("ATSP") && cmd.Length == 5)
			{
				int num = int.Parse(cmd[4].ToString(), NumberStyles.HexNumber);
				if (num > 0 && num <= 12)
				{
					Protocol = num;
				}
				else
				{
					Protocol = 0;
				}
				if (App.OBDReader.STCommandsStupported)
				{
					STFlowControlPairs.Clear();
					FlowControlHeader = "";
					ATCRA = "";
					ATCM = "";
					FlowControlMode = FlowControlModes.Auto_0;
				}
				return;
			}
			if (cmd.StartsWith("ATST") && cmd.Length == 6)
			{
				ATST = cmd.Substring(4, 2);
				return;
			}
			if (cmd.StartsWith("ATTA") && cmd.Length == 6)
			{
				TesterAddress = cmd.Substring(4, 2);
				return;
			}
			if (cmd.StartsWith("ATCER") && cmd.Length == 7)
			{
				TesterAddress = cmd.Substring(5, 2);
				return;
			}
			if (cmd.StartsWith("ATCRA"))
			{
				if (cmd.Length == 8)
				{
					ATCRA = cmd.Substring(5, 3);
				}
				else if (cmd.Length == 13)
				{
					ATCRA = cmd.Substring(5, 8);
				}
				return;
			}
			if (cmd.StartsWith("ATCM"))
			{
				ATCM = cmd.Substring(4);
				return;
			}
			if (cmd.StartsWith("ATCF"))
			{
				ATCF = cmd.Substring(4);
				return;
			}
			if (cmd.StartsWith("ATSH"))
			{
				Header = cmd.Substring(4);
				return;
			}
			if (cmd.StartsWith("ATFCSH"))
			{
				FlowControlHeader = cmd.Substring(6);
				return;
			}
			if (cmd.StartsWith("ATFCSD"))
			{
				FlowControlData = cmd.Substring(6);
				return;
			}
			if (cmd.StartsWith("ATPB"))
			{
				ATPB = cmd.Substring(4, 4);
				return;
			}
			if (cmd.Length == 7 && cmd.StartsWith("ATCEA"))
			{
				ATCEA = cmd.Substring(5);
				return;
			}
			if (cmd.StartsWith("ATCP"))
			{
				CAN29bitPriority = cmd.Substring(4, 2);
				return;
			}
			if (cmd.StartsWith("STCFCPA"))
			{
				string[] array = cmd.Substring(7).Split(new char[1] { ',' });
				if (array.Length == 2)
				{
					STFlowControlPairs[array[0]] = array[1];
				}
				return;
			}
			if (cmd.StartsWith("VTFCTRA"))
			{
				string[] array2 = cmd.Substring(7).Split(new char[1] { ',' });
				if (array2.Length == 2)
				{
					STFlowControlPairs[array2[0]] = array2[1];
				}
				return;
			}
			if (cmd.StartsWith("STCAF1,"))
			{
				string aTCEA = cmd.Substring(7);
				ATCEA = aTCEA;
				return;
			}
			if (cmd.StartsWith("STP") && cmd.Length == 5)
			{
				if (int.TryParse(cmd.Substring(3, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var result))
				{
					Protocol = result;
				}
				return;
			}
			switch (cmd)
			{
			case "ATH0":
				DisplayHeaders = false;
				break;
			case "ATH1":
				DisplayHeaders = true;
				break;
			case "ATS0":
				InsertSpaces = false;
				break;
			case "ATS1":
				InsertSpaces = true;
				break;
			case "ATE0":
				DisplayEcho = false;
				break;
			case "ATE1":
				DisplayEcho = true;
				break;
			case "ATAT0":
				AdaptiveTimings = 0;
				break;
			case "ATAT1":
				AdaptiveTimings = 1;
				break;
			case "ATAT2":
				AdaptiveTimings = 2;
				break;
			case "ATAL":
				ATAL = true;
				break;
			case "ATNL":
				ATAL = false;
				break;
			case "ATR0":
				ResponsesOn = false;
				break;
			case "ATR1":
				ResponsesOn = true;
				break;
			case "ATD0":
				DisplayDLC = false;
				break;
			case "ATD1":
				DisplayDLC = true;
				break;
			case "ATFCSM0":
				FlowControlMode = FlowControlModes.Auto_0;
				break;
			case "ATFCSM1":
				FlowControlMode = FlowControlModes.UserDefinedFull_1;
				break;
			case "ATFCSM2":
				FlowControlMode = FlowControlModes.UserDefinedData_2;
				break;
			case "ATCAF0":
				CANAutoFormat_CAF = false;
				break;
			case "ATCAF1":
				CANAutoFormat_CAF = true;
				break;
			case "ATCFC0":
				CANFlowControl_CFC = false;
				break;
			case "ATCFC1":
				CANFlowControl_CFC = true;
				break;
			case "ATIB10":
				KWPBaudRate = KWPBaudRates.BAUD_10400;
				break;
			case "ATIB96":
				KWPBaudRate = KWPBaudRates.BAUD_9600;
				break;
			case "ATIB48":
				KWPBaudRate = KWPBaudRates.BAUD_4800;
				break;
			case "ATWS":
			case "ATZ":
			case "ATD":
				Reset();
				break;
			case "ATL0":
				LineFeeds = false;
				break;
			case "ATL1":
				LineFeeds = true;
				break;
			case "STCAF0":
				ATCEA = "";
				break;
			case "ATAR":
				ATCRA = "";
				ATCM = "";
				ATCF = "";
				break;
			case "ATCEA":
				ATCEA = "";
				break;
			case "ATV1":
				VariableDLC = true;
				break;
			case "ATV0":
				VariableDLC = false;
				break;
			}
		}
		catch (Exception)
		{
		}
	}

	public void Reset()
	{
		App.OBDReader.DebugWrite("\n[ELM RESET]\n");
		ATAL = false;
		ATCEA = "";
		ATCRA = "";
		ATIIA = "";
		ATPB = "";
		ATST = "32";
		CAN29bitPriority = "18";
		CANAutoFormat_CAF = true;
		CANFlowControl_CFC = true;
		DisplayDLC = false;
		DisplayEcho = true;
		DisplayHeaders = false;
		FlowControlData = "";
		FlowControlHeader = "";
		FlowControlMode = FlowControlModes.Auto_0;
		Header = "";
		InsertSpaces = true;
		KWPBaudRate = KWPBaudRates.BAUD_10400;
		LineFeeds = true;
		Protocol = 0;
		ResponsesOn = true;
		TesterAddress = "";
		ELMSupportsATS0 = true;
		STNReceiveSegmentation = false;
		STNTransmitSegmentation = false;
		VariableDLC = false;
		ATCRA = "";
		ATCM = "";
		ATCF = "";
		STFlowControlPairs.Clear();
	}

	protected void OnPropertyChanged(string propertyName)
	{
		MainThreadHelper.InvokeOnMainThread(() =>
		{
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
		});
	}

	public void CheckForErrors(string response)
	{
		if (response != null)
		{
			if (!response.EndsWith("\r\r>", StringComparison.Ordinal) || response.Contains("\r\r\r", StringComparison.Ordinal))
			{
				WrongNewLineCharactersCounter++;
			}
			if (LastSentCommand.StartsWith("AT", StringComparison.OrdinalIgnoreCase) && response.Contains('?', StringComparison.Ordinal))
			{
				ReportATCommandNotSupported(LastSentCommand);
			}
			if (!response.EndsWith('>'))
			{
				NoFinishCharacterErrors++;
			}
		}
	}

	public void ReportATCommandNotSupported(string cmd)
	{
		if (!ATCommandsNotSupported.Contains(cmd))
		{
			ATCommandsNotSupported.Add(cmd);
		}
	}

	public void ResetErrorsState()
	{
		NoFinishCharacterErrors = 0;
		WrongNewLineCharactersCounter = 0;
		ATCommandsNotSupported.Clear();
		LostCANMultiframeCounter = 0;
		ELMUnexpectedResetDetected = false;
	}
}
