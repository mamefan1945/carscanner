namespace CarScannerMaui.Coding.DB.MLB_A4B9;

internal class MH2P_PartitionFormat : MQBServiceProcedure
{
	public MH2P_PartitionFormat()
	{
		Group = CodingGroup.Multimedia;
		Name = "Format MMI partitions (MIB2)";
		Unit = "5F";
		Options.Add(new MQBAdaptationOption("Navigation data", "3101025C040000"));
		Options.Add(new MQBAdaptationOption("Jukebox", "3101025C040001"));
		Options.Add(new MQBAdaptationOption("Database backup", "3101025C040002"));
		Options.Add(new MQBAdaptationOption("Gracenote DB", "3101025C040003"));
		Options.Add(new MQBAdaptationOption("Voice recognition", "3101025C040004"));
		Options.Add(new MQBAdaptationOption("Online services", "3101025C040005"));
		Options.Add(new MQBAdaptationOption("Logbook", "3101025C040006"));
		Options.Add(new MQBAdaptationOption("Cover cache memory", "3101025C040007"));
		Options.Add(new MQBAdaptationOption("OTA Update", "3101025C04000A"));
		cancelOption = new MQBAdaptationOption("Break format proccess", "3102025C");
		Options.Add(cancelOption);
	}
}
