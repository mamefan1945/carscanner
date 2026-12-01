using Microsoft.Maui.Devices.Sensors;
using Microsoft.Maui.Graphics;

namespace CarScannerMaui.DataRecorder;

public struct PointWithTime
{
	public double X { get; set; }

	public double Y { get; set; }

	public double TimeSeconds { get; set; }

	public int Index { get; set; }

	public bool IsEmpty
	{
		get
		{
			if (X == 0.0 && Y == 0.0 && TimeSeconds == 0.0)
			{
				return true;
			}
			return false;
		}
	}

	public static PointWithTime Zero => new PointWithTime(0.0, 0.0, 0.0);

	public Point ToPoint()
	{
		return new Point(X, Y);
	}

	public Location ToPosition()
	{
		return new Location(X, Y);
	}

	public PointWithTime(double x, double y, double time)
	{
		X = x;
		Y = y;
		TimeSeconds = time;
		Index = -1;
	}

	public PointWithTime(Point p, double time)
	{
		X = p.X;
		Y = p.Y;
		TimeSeconds = time;
		Index = -1;
	}

	public bool EqualsToPoint(Point p)
	{
		if (X == p.X && Y == p.Y)
		{
			return true;
		}
		return false;
	}

	public override bool Equals(object obj)
	{
		if (obj is PointWithTime p)
		{
			return Equals(p);
		}
		return false;
	}

	public bool Equals(PointWithTime p)
	{
		if (X == p.X && Y == p.Y)
		{
			return TimeSeconds == p.TimeSeconds;
		}
		return false;
	}

	public static bool operator ==(PointWithTime lhs, PointWithTime rhs)
	{
		return lhs.Equals(rhs);
	}

	public static bool operator !=(PointWithTime lhs, PointWithTime rhs)
	{
		return !(lhs == rhs);
	}

	public override int GetHashCode()
	{
		return (X, Y, TimeSeconds).GetHashCode();
	}
}
