using System;
using System.Threading.Tasks;

namespace CarScannerMaui.Coding;

internal class MQBAlternativeContainerFor5FMIB25 : MQBAlternativeContainer
{
	public MQBAlternativeContainerFor5FMIB25(string Address, string Password, int StartByteId, int DataLength, double Multiplier, double Offset, bool IsSigned = false, bool ReversedByteSet = false)
		: base(Address, Password, StartByteId, DataLength, Multiplier, Offset, IsSigned, ReversedByteSet)
	{
	}

	public MQBAlternativeContainerFor5FMIB25(string Address, string Password, Func<byte[], string, MQBAlternativeCoding, byte[]> ChangeDataDelegate, Func<byte[], MQBAlternativeCoding, string> GetCurrentStateDelegate)
		: base(Address, Password, ChangeDataDelegate, GetCurrentStateDelegate)
	{
	}

	public MQBAlternativeContainerFor5FMIB25(string Address, Func<byte[], string, MQBAlternativeCoding, byte[]> ChangeDataDelegate, Func<byte[], MQBAlternativeCoding, string> GetCurrentStateDelegate)
		: this(Address, "", ChangeDataDelegate, GetCurrentStateDelegate)
	{
	}

	public override async Task<bool> CheckIsSupported(string requestHeader, string responseHeader, MQBAlternativeCoding coding)
	{
		if (string.IsNullOrEmpty(coding.ECU) || string.IsNullOrEmpty(coding.Device) || string.IsNullOrEmpty(coding.ASAM))
		{
			await coding.RequestDeviceIdentsAsync();
		}
		if (coding.IsMIB3())
		{
			return false;
		}
		return true;
	}
}
