using System.Text;

namespace CarScannerMaui.OBD2.PIDS;

public class PID0101DataItem
{
	public enum VehicleTypes
	{
		SparkIgnition,
		CompressionIgnition
	}

	public bool MIL_ON { get; set; }

	public int DTCs { get; set; }

	public VehicleTypes VehicleType { get; set; }

	public ECUTest[] ECUTests { get; set; }

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine(PID.GetResourceString("PID_Status_MIL") + (MIL_ON ? PID.GetResourceString("PID_Status_MIL_ON") : PID.GetResourceString("PID_Status_MIL_OFF")));
		stringBuilder.AppendLine(PID.GetResourceString("PID_Status_DTCnumber") + DTCs);
		if (ECUTests != null)
		{
			ECUTest[] eCUTests = ECUTests;
			foreach (ECUTest eCUTest in eCUTests)
			{
				stringBuilder.AppendLine(eCUTest.ToString());
			}
		}
		return stringBuilder.ToString();
	}
}
