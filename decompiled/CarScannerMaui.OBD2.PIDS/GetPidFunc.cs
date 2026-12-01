using CarScannerMaui.ViewModels;
using org.mariuszgromada.math.mxparser;

namespace CarScannerMaui.OBD2.PIDS;

internal class GetPidFunc : FunctionExtension
{
	private double a;

	public double calculate()
	{
		CarData carData = App.OBDReader?.CurrentCarData;
		if (carData == null || !double.IsFinite(a) || a < -2147483648.0 || a > 2147483647.0)
		{
			return double.NaN;
		}
		IPID iPID = carData.FindPIDById((int)a);
		if (iPID != null && iPID is IPIDFloatValue iPIDFloatValue)
		{
			if (iPID is CustomPID { IsAction: not false } customPID)
			{
				LiveDataBaseModel.ExecuteAction(customPID);
				return 1.0;
			}
			return iPIDFloatValue.Value;
		}
		return double.NaN;
	}

	public FunctionExtension clone()
	{
		return new GetPidFunc
		{
			a = a
		};
	}

	public int getParametersNumber()
	{
		return 1;
	}

	public void setParameterValue(int parameterIndex, double parameterValue)
	{
		if (parameterIndex == 0)
		{
			a = parameterValue;
		}
	}

	public string getParameterName(int parameterIndex)
	{
		return "";
	}
}
