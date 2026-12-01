using System;
using System.Runtime.InteropServices;

namespace CarScannerMaui.Settings;

[AttributeUsage(AttributeTargets.Property, Inherited = false)]
[ComVisible(true)]
public sealed class BackupableAttribute : Attribute
{
	internal static Attribute GetCustomAttribute(Type type)
	{
		return new BackupableAttribute();
	}

	internal static bool IsDefined(Type type)
	{
		return type.IsSerializable;
	}
}
