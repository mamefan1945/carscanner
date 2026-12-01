namespace org.mariuszgromada.math.mxparser;

internal class ArgumentParameter
{
	internal Argument argument;

	internal double initialValue;

	internal int initialType;

	internal int presence;

	internal int index;

	internal ArgumentParameter()
	{
		argument = null;
		initialValue = double.NaN;
		initialType = -1;
		presence = -1;
	}
}
