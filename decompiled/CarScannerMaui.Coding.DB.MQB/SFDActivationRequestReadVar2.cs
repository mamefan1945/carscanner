namespace CarScannerMaui.Coding.DB.MQB;

internal class SFDActivationRequestReadVar2 : SFDActivationRequestReadVar1
{
	public SFDActivationRequestReadVar2(string title, string requestHeader, string responseHeader, string protocol)
		: base(title, requestHeader, responseHeader, protocol)
	{
		ReadModeAndAddress = "3101C00802";
	}
}
