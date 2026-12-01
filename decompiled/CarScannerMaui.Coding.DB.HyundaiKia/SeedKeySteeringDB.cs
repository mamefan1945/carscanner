namespace CarScannerMaui.Coding.DB.HyundaiKia;

internal class SeedKeySteeringDB : HyundaiKiaKnownSeedKeyBase
{
	public SeedKeySteeringDB()
		: base("7D4", "7DC")
	{
		FillDictionaryFromString("0017=00B8;0055=02AB;007A=03D6;003B=01DF;0003=001A;0069=034D;004F=027B;0028=0144");
	}
}
