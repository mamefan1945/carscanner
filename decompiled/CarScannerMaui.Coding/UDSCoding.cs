using System.Collections.Generic;
using CarScannerMaui.OBD2.PIDS;
using Newtonsoft.Json;

namespace CarScannerMaui.Coding;

internal class UDSCoding : KWP2000Coding
{
	protected override string WriteCommand => "2E";

	protected override string ReadService => "22";

	protected override string OpenSessionCommand => "";

	protected override string CloseSessionCommand => "";

	protected override CodingLogItem.CodingTypes CodingType => CodingLogItem.CodingTypes.UDS;

	[JsonConstructor]
	public UDSCoding(int UID, string Name, string Description, string Password, string PasswordHint, IEnumerable<TranslationItem> Translations, AdaptationValueTypes ValueType, string Address, string RequestHeader, string ResponseHeader, int StartByteId, int DataLength, double Multiplier, double Offset, bool IsSigned, bool ReversedByteSet, bool RequiresPro, IEnumerable<MQBAdaptationOption> Options)
		: base(UID, Name, Description, Password, PasswordHint, Translations, ValueType, Address, RequestHeader, ResponseHeader, StartByteId, DataLength, Multiplier, Offset, IsSigned, ReversedByteSet, RequiresPro, Options)
	{
	}
}
