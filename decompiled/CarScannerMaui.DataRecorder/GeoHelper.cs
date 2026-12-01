using Microsoft.Maui.Devices.Sensors;
using Microsoft.Maui.Graphics;
using Microsoft.Maui.Maps;

namespace CarScannerMaui.DataRecorder;

internal static class GeoHelper
{
	public static Point ToPoint(this Location pos)
	{
		return new Point(pos.Latitude, pos.Longitude);
	}

	public static Location ToLocation(this Point point)
	{
		return new Location(point.X, point.Y);
	}

	public static double GetDistanceMeters(Location pos1, Location pos2)
	{
		return Distance.BetweenPositions(pos1, pos2).Meters;
	}

	public static double GetDistanceToPoint(this Point p1, Point p2)
	{
		return GetDistanceMeters(p1.ToLocation(), p2.ToLocation());
	}

	public static double GetDistanceToPoint(this PointWithTime p1, PointWithTime p2)
	{
		return GetDistanceMeters(p1.ToPosition(), p2.ToPosition());
	}

	public static double GetDistanceToPoint(this PointWithTime p1, Point p2)
	{
		return GetDistanceMeters(p1.ToPosition(), p2.ToLocation());
	}

	public static double GetDistanceToPoint(this Point p1, PointWithTime p2)
	{
		return GetDistanceMeters(p1.ToLocation(), p2.ToPosition());
	}

	public static Location ToLocation(this PointWithTime point)
	{
		return new Location(point.X, point.Y);
	}
}
