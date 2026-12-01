using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CarScannerMaui.OBD2;
using CarScannerMaui.OBD2.PIDS;

namespace CarScannerMaui;

public class FreezeFrameViewModel : INotifyPropertyChanged
{
	private ObservableCollection<PIDAdapter> _FFPIDS = new ObservableCollection<PIDAdapter>();

	private OBDDataReader reader;

	public ObservableCollection<PIDAdapter> FFPIDS => _FFPIDS;

	public int FreezeFrameNumber { get; set; }

	public event PropertyChangedEventHandler PropertyChanged;

	public FreezeFrameViewModel(OBDDataReader reader)
	{
		this.reader = reader;
	}

	private void UpdateFromCarData()
	{
		IEnumerable<PID> enumerable = reader.CurrentCarData.Mode02PIDs.Where((PID pID) => pID.IsAvailable && !(pID is PID_SupportedPids));
		FFPIDS.Clear();
		foreach (PID item2 in enumerable)
		{
			PIDAdapter item = new PIDAdapter(item2);
			FFPIDS.Add(item);
		}
	}

	private string FreezeFrameReport()
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (PIDAdapter fFPID in _FFPIDS)
		{
			stringBuilder.Append(fFPID.Name);
			stringBuilder.Append(": ");
			stringBuilder.Append(fFPID.Value);
			stringBuilder.Append(" ");
			stringBuilder.Append(fFPID.Units);
			stringBuilder.AppendLine();
		}
		return stringBuilder.ToString();
	}

	private bool HasFreezeFrameData()
	{
		IEnumerable<PID> enumerable = reader.CurrentCarData.Mode02PIDs.Where((PID pID) => pID.IsAvailable && !(pID is PID_SupportedPids));
		if (enumerable == null)
		{
			return false;
		}
		if (enumerable.Count() > 0)
		{
			return true;
		}
		return false;
	}

	public async Task<string> GetFreezeFrame()
	{
		FFPIDS.Clear();
		if (!OBDReaderSimulator.Current.IsActive)
		{
			await ReadFreezeFrame(FreezeFrameNumber);
		}
		else
		{
			reader.CurrentCarData.CreateMode02PIDs();
			OBDReaderSimulator.Current.CreateFreezeFrame();
		}
		if (!HasFreezeFrameData())
		{
			return "NO FREEZE FRAME DATA";
		}
		UpdateFromCarData();
		return FreezeFrameReport();
	}

	private async Task ReadFreezeFrame(int FreezeFrameNumber = 0)
	{
		reader.CurrentCarData.FreezeFrameNumber = FreezeFrameNumber;
		reader.CurrentCarData.CreateMode02PIDs();
		await reader.ClearRequestQueue();
		List<OBDRequest> requests = new List<OBDRequest>();
		for (int num = 512; num <= 672; num += 32)
		{
			OBDRequest oBDRequest = new OBDRequest(num.ToString("X4") + FreezeFrameNumber.ToString("X2"), Repeat: false);
			PreprocessRequest(oBDRequest);
			requests.Add(oBDRequest);
		}
		reader.ReplaceQueue(requests);
		await reader.WaitForCommandQueue();
		requests.Clear();
		foreach (PID item in reader.CurrentCarData.Mode02PIDs.Where((PID pID) => pID.IsAvailable && !(pID is PID_SupportedPids)))
		{
			string command = "02" + item.Command.Substring(2) + reader.CurrentCarData.FreezeFrameNumber.ToString("X2", CultureInfo.InvariantCulture);
			requests.Add(new OBDRequest(command, Repeat: false));
		}
		reader.ReplaceQueue(requests);
		await reader.WaitForCommandQueue();
	}

	private OBDRequest PreprocessRequest(OBDRequest Request)
	{
		if (Request.Command.Length == 4 && Request.Command.StartsWith("02", StringComparison.Ordinal))
		{
			return new OBDRequest(Request.Command + reader.CurrentCarData.FreezeFrameNumber.ToString("X2", CultureInfo.InvariantCulture), Request.Repeat);
		}
		return Request;
	}
}
