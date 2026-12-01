using System;

namespace CarScannerMaui.Common;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum | AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Event | AttributeTargets.Interface, Inherited = false, AllowMultiple = false)]
public sealed class BabelRenameAttribute : Attribute
{
}
