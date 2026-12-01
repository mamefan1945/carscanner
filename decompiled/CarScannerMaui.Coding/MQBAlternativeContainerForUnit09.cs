using System;
using System.Linq;
using System.Threading.Tasks;

namespace CarScannerMaui.Coding;

internal class MQBAlternativeContainerForUnit09 : MQBAlternativeContainer
{
	public bool RequiresNewBCM { get; set; }

	public MQBAlternativeContainerForUnit09(bool RequiresNewBCM, string Address, string Password, int StartByteId, int DataLength, double Multiplier, double Offset, bool IsSigned = false, bool ReversedByteSet = false)
		: base(Address, Password, StartByteId, DataLength, Multiplier, Offset, IsSigned, ReversedByteSet)
	{
		this.RequiresNewBCM = RequiresNewBCM;
	}

	public MQBAlternativeContainerForUnit09(bool RequiresNewBCM, string Address, string Password, Func<byte[], string, MQBAlternativeCoding, byte[]> ChangeDataDelegate, Func<byte[], MQBAlternativeCoding, string> GetCurrentStateDelegate)
		: base(Address, Password, ChangeDataDelegate, GetCurrentStateDelegate)
	{
		this.RequiresNewBCM = RequiresNewBCM;
	}

	public MQBAlternativeContainerForUnit09(bool RequiresNewBCM, string Address, Func<byte[], string, MQBAlternativeCoding, byte[]> ChangeDataDelegate, Func<byte[], MQBAlternativeCoding, string> GetCurrentStateDelegate)
		: this(RequiresNewBCM, Address, "", ChangeDataDelegate, GetCurrentStateDelegate)
	{
	}

	public override async Task<bool> CheckIsSupported(string requestHeader, string responseHeader, MQBAlternativeCoding coding)
	{
		Tuple<byte[], CodingRequestResult> tuple = await new MQBLongCoding
		{
			Address = "0600",
			RequestHeader = "70E",
			ResponseHeader = "778"
		}.GetCurrentStateRawData("");
		if (tuple.Item2 == CodingRequestResult.Success && tuple.Item1 != null && tuple.Item1.Length != 0)
		{
			bool flag = tuple.Item1.Count((byte b2) => b2 == 0) >= tuple.Item1.Length - 1;
			if (RequiresNewBCM)
			{
				return flag;
			}
			return !flag;
		}
		if (RequiresNewBCM)
		{
			return true;
		}
		return false;
	}
}
