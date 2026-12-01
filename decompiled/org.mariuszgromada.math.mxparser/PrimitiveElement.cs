using System;

namespace org.mariuszgromada.math.mxparser;

[CLSCompliant(true)]
public class PrimitiveElement
{
	private int myTypeId;

	public PrimitiveElement(int typeId)
	{
		myTypeId = typeId;
	}

	public int getMyTypeId()
	{
		return myTypeId;
	}
}
