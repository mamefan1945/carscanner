namespace CarScannerMaui.Coding.DB.MQB;

internal static class VagBrakeBleeding
{
	public static ICodingContainer[] BuildBrakeBleed_MQB()
	{
		MQBSimpleOperationWith0102StatusCheck mQBSimpleOperationWith0102StatusCheck = new MQBSimpleOperationWith0102StatusCheck("Brake bleeding: First flushing cycle", "WARNING! Experimental feature! Use at your own risk!", "", "03", "3101039E01", "3102039E", "", PasswordVisible: true);
		MQBSimpleOperationWith0102StatusCheck mQBSimpleOperationWith0102StatusCheck2 = new MQBSimpleOperationWith0102StatusCheck("Brake bleeding: Bleed rear", "WARNING! Experimental feature! Use at your own risk!", "", "03", "3101039E02", "3102039E", "", PasswordVisible: true);
		MQBSimpleOperationWith0102StatusCheck mQBSimpleOperationWith0102StatusCheck3 = new MQBSimpleOperationWith0102StatusCheck("Brake bleeding: Bleed front", "WARNING! Experimental feature! Use at your own risk!", "", "03", "3101039E03", "3102039E", "", PasswordVisible: true);
		MQBSimpleOperationWith0102StatusCheck mQBSimpleOperationWith0102StatusCheck4 = new MQBSimpleOperationWith0102StatusCheck("Brake bleeding: Second flushing cycle", "WARNING! Experimental feature! Use at your own risk!", "", "03", "3101039E04", "3102039E", "", PasswordVisible: true);
		return new ICodingContainer[4] { mQBSimpleOperationWith0102StatusCheck, mQBSimpleOperationWith0102StatusCheck2, mQBSimpleOperationWith0102StatusCheck3, mQBSimpleOperationWith0102StatusCheck4 };
	}

	public static ICodingContainer[] BuildBrakeBleed_PQ262020()
	{
		MQBSimpleOperationWith0102StatusCheck mQBSimpleOperationWith0102StatusCheck = new MQBSimpleOperationWith0102StatusCheck("Brake bleeding: Preparation", "WARNING! Experimental feature! Use at your own risk!", "", "03", "3101039E0000", "3102039E", "", PasswordVisible: true);
		MQBSimpleOperationWith0102StatusCheck mQBSimpleOperationWith0102StatusCheck2 = new MQBSimpleOperationWith0102StatusCheck("Brake bleeding: Bleed front", "WARNING! Experimental feature! Use at your own risk!", "", "03", "3101039E0100", "3102039E", "", PasswordVisible: true);
		MQBSimpleOperationWith0102StatusCheck mQBSimpleOperationWith0102StatusCheck3 = new MQBSimpleOperationWith0102StatusCheck("Brake bleeding: Bleed rear", "WARNING! Experimental feature! Use at your own risk!", "", "03", "3101039E0500", "3102039E", "", PasswordVisible: true);
		MQBSimpleOperationWith0102StatusCheck mQBSimpleOperationWith0102StatusCheck4 = new MQBSimpleOperationWith0102StatusCheck("Brake bleeding: End", "WARNING! Experimental feature! Use at your own risk!", "", "03", "3101039E0700", "3102039E", "", PasswordVisible: true);
		return new ICodingContainer[4] { mQBSimpleOperationWith0102StatusCheck, mQBSimpleOperationWith0102StatusCheck2, mQBSimpleOperationWith0102StatusCheck3, mQBSimpleOperationWith0102StatusCheck4 };
	}

	public static ICodingContainer[] BuildBrakeBleed_MLBEVO_A4B9()
	{
		MQBSimpleOperationWith0102StatusCheck mQBSimpleOperationWith0102StatusCheck = new MQBSimpleOperationWith0102StatusCheck("Brake bleeding: Preparation", "WARNING! Experimental feature! Use at your own risk!", "", "03", "3101039E00", "3102039E", "", PasswordVisible: true);
		MQBSimpleOperationWith0102StatusCheck mQBSimpleOperationWith0102StatusCheck2 = new MQBSimpleOperationWith0102StatusCheck("Brake bleeding: Bleed front", "WARNING! Experimental feature! Use at your own risk!", "", "03", "3101039E05", "3102039E", "", PasswordVisible: true);
		MQBSimpleOperationWith0102StatusCheck mQBSimpleOperationWith0102StatusCheck3 = new MQBSimpleOperationWith0102StatusCheck("Brake bleeding: Bleed rear", "WARNING! Experimental feature! Use at your own risk!", "", "03", "3101039E01", "3102039E", "", PasswordVisible: true);
		MQBSimpleOperationWith0102StatusCheck mQBSimpleOperationWith0102StatusCheck4 = new MQBSimpleOperationWith0102StatusCheck("Brake bleeding: End", "WARNING! Experimental feature! Use at your own risk!", "", "03", "3101039E07", "3102039E", "", PasswordVisible: true);
		return new ICodingContainer[4] { mQBSimpleOperationWith0102StatusCheck, mQBSimpleOperationWith0102StatusCheck2, mQBSimpleOperationWith0102StatusCheck3, mQBSimpleOperationWith0102StatusCheck4 };
	}

	public static ICodingContainer[] BuildParkingBrake_MLBEVO_A4B9()
	{
		MQBSimpleOperationWith0102StatusCheck mQBSimpleOperationWith0102StatusCheck = new MQBSimpleOperationWith0102StatusCheck("Parking brake: start lining change mode", "WARNING! Experimental feature! Use at your own risk!", "", "03", "310103A1040000", "310203A1", "", PasswordVisible: true);
		MQBSimpleOperationWith0102StatusCheck mQBSimpleOperationWith0102StatusCheck2 = new MQBSimpleOperationWith0102StatusCheck("Parking brake: end lining change mode", "WARNING! Experimental feature! Use at your own risk!", "", "03", "310103A0040000", "310203A0", "", PasswordVisible: true);
		MQBSimpleOperationWith0102StatusCheck mQBSimpleOperationWith0102StatusCheck3 = new MQBSimpleOperationWith0102StatusCheck("Parking brake: start-up", "WARNING! Experimental feature! Use at your own risk!", "", "03", "31010542040000", "31020542", "", PasswordVisible: true);
		return new ICodingContainer[3] { mQBSimpleOperationWith0102StatusCheck, mQBSimpleOperationWith0102StatusCheck2, mQBSimpleOperationWith0102StatusCheck3 };
	}
}
