using System.Collections.Generic;
using System.Globalization;
using CarScannerMaui.OBD2;
using CarScannerMaui.OBD2.PIDS;

namespace CarScannerMaui.ViewModels;

public class OBDScanTask
{
	public string HeadersStart { get; private set; }

	public string HeadersEnd { get; private set; }

	public string PIDTemplate { get; private set; }

	public string PIDStart { get; private set; }

	public string PIDEnd { get; private set; }

	public string StartDiagnosticsCommands { get; private set; }

	public string StopDiagnosticsCommands { get; private set; }

	public bool SendStartCommandsOnEachPID { get; private set; }

	public OBDScanTask(string pidTemplate, string pidStart, string pidEnd, string headersStart, string headersEnd, string startDiagnosticsCommands, string stopDiagnosticsCommands, bool sendStartCommandsOnEachPID)
	{
		PIDTemplate = pidTemplate;
		PIDStart = pidStart;
		PIDEnd = pidEnd;
		HeadersStart = headersStart;
		HeadersEnd = headersEnd;
		StartDiagnosticsCommands = startDiagnosticsCommands;
		StopDiagnosticsCommands = stopDiagnosticsCommands;
		SendStartCommandsOnEachPID = sendStartCommandsOnEachPID;
	}

	public List<OBDRequest> GetRequests()
	{
		try
		{
			List<OBDRequest> result = new List<OBDRequest>();
			int length = HeadersStart.Length;
			int length2 = PIDStart.Length;
			int num = int.Parse(PIDStart, NumberStyles.HexNumber);
			int num2 = int.Parse(PIDEnd, NumberStyles.HexNumber);
			if (num > num2)
			{
				int num3 = num;
				num = num2;
				num2 = num3;
			}
			if (HeadersStart == "" && HeadersEnd == "")
			{
				GetRequestsForHeader(length2, num, num2, result, "");
			}
			else
			{
				int num4 = int.Parse(HeadersStart, NumberStyles.HexNumber);
				int num5 = int.Parse(HeadersEnd, NumberStyles.HexNumber);
				if (num4 > num5)
				{
					int num6 = num4;
					num4 = num5;
					num5 = num6;
				}
				for (int i = num4; i <= num5; i++)
				{
					string header = i.ToString("X" + length);
					GetRequestsForHeader(length2, num, num2, result, header);
				}
			}
			return result;
		}
		catch
		{
			return new List<OBDRequest>();
		}
	}

	private void GetRequestsForHeader(int pid_length, int i_pidStart, int i_pidEnd, List<OBDRequest> result, string header)
	{
		for (int i = i_pidStart; i <= i_pidEnd; i++)
		{
			string arg = i.ToString("X" + pid_length);
			string command = string.Format(PIDTemplate, arg);
			if (SendStartCommandsOnEachPID)
			{
				OBDRequest item = new OBDRequest(command, header, StartDiagnosticsCommands, StopDiagnosticsCommands, Repeat: false, new List<PID>(0));
				result.Add(item);
			}
			else if (i == i_pidStart)
			{
				OBDRequest item2 = new OBDRequest(command, header, StartDiagnosticsCommands, "", Repeat: false, new List<PID>(0));
				result.Add(item2);
			}
			else if (i == i_pidEnd)
			{
				OBDRequest item3 = new OBDRequest(command, header, "", StopDiagnosticsCommands, Repeat: false, new List<PID>(0));
				result.Add(item3);
			}
			else
			{
				OBDRequest item4 = new OBDRequest(command, header, "", "", Repeat: false, new List<PID>(0));
				result.Add(item4);
			}
		}
	}
}
