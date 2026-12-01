using System;
using System.ComponentModel;
using System.Threading.Tasks;
using CarScannerMaui.OBD2;

namespace CarScannerMaui.Coding.DB.Renault;

internal abstract class RenaultService31Base : CustomizableCodingTemplate, IServiceProcedure, ICodingContainer, INotifyPropertyChanged
{
	public override bool HasCurrentState
	{
		get
		{
			return true;
		}
		set
		{
			base.HasCurrentState = value;
		}
	}

	public override async Task<CodingRequestResult> UpdateCurrentState(string password, IProgress<string> progress = null)
	{
		BuildDefaultBeforeAndAfterCommands();
		CurrentState = "";
		OnStatusUpdateRequested();
		return CodingRequestResult.Success;
	}

	protected virtual void OnStatusUpdateRequested()
	{
	}

	public override async Task<CodingRequestResult> Execute(string password, string value, string UserFriendlyValue, IProgress<string> progress, byte[] originalData = null, bool skipIfTheSameData = false)
	{
		BuildDefaultBeforeAndAfterCommands();
		OBDRequest pid = new OBDRequest(value, RequestHeader, BeforeCommands, AfterCommands, Repeat: false);
		App.OBDReader.ReplaceQueue(pid);
		await App.OBDReader.WaitForCommandQueue();
		return CodingRequestResult.OperationInProgress;
	}

	protected override void BuildDefaultBeforeAndAfterCommands()
	{
		if (string.IsNullOrEmpty(ExtendedAddress))
		{
			BeforeCommands = $"ATFCSH{RequestHeader};ATFCSD300000;ATFCSM1;ATAL;ATCRA{ResponseHeader};ATST{ATST}";
			AfterCommands = "ATFCSM0;ATSTDEF;ATAR";
		}
		else
		{
			BeforeCommands = $"ATFCSH{RequestHeader};ATFCSD300000;ATFCSM1;ATAL;ATCRA{ResponseHeader};ATCEA{ExtendedAddress};ATTA{ExtendedAddress};ATST{ATST}";
			AfterCommands = "ATFCSM0;ATSTDEF;ATAR;ATCEA";
		}
	}
}
