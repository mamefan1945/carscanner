using System;

namespace CarScannerMaui.CarPlay;

public readonly struct CarDashboardImageSize(int width, int height) : IEquatable<CarDashboardImageSize>
{
	public int Width { get; } = Math.Max(1, width);

	public int Height { get; } = Math.Max(1, height);

	public bool Equals(CarDashboardImageSize other)
	{
		if (Width == other.Width)
		{
			return Height == other.Height;
		}
		return false;
	}

	public override bool Equals(object? obj)
	{
		if (obj is CarDashboardImageSize other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(Width, Height);
	}

	public override string ToString()
	{
		return $"{Width}x{Height}";
	}

	public static bool operator ==(CarDashboardImageSize left, CarDashboardImageSize right)
	{
		return left.Equals(right);
	}

	public static bool operator !=(CarDashboardImageSize left, CarDashboardImageSize right)
	{
		return !left.Equals(right);
	}
}
