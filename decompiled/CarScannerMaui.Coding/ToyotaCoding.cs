using System.Collections.Generic;
using CarScannerMaui.OBD2.PIDS;
using Newtonsoft.Json;

namespace CarScannerMaui.Coding;

internal class ToyotaCoding : KWP2000Coding
{
	protected override string WriteCommand => "3B";

	protected override string OpenSessionCommand => "1003";

	protected override string CloseSessionCommand => "";

	protected override CodingLogItem.CodingTypes CodingType => CodingLogItem.CodingTypes.TOYOTA;

	[JsonConstructor]
	public ToyotaCoding(int UID, string Name, string Description, string Password, string PasswordHint, IEnumerable<TranslationItem> Translations, AdaptationValueTypes ValueType, string Address, string RequestHeader, string ResponseHeader, int StartByteId, int DataLength, double Multiplier, double Offset, bool IsSigned, bool ReversedByteSet, bool RequiresPro, IEnumerable<MQBAdaptationOption> Options)
		: base(UID, Name, Description, Password, PasswordHint, Translations, ValueType, Address, RequestHeader, ResponseHeader, StartByteId, DataLength, Multiplier, Offset, IsSigned, ReversedByteSet, RequiresPro, Options)
	{
	}
}
