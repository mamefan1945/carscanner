using System;

namespace CarScannerMaui.Common;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Method, Inherited = false, AllowMultiple = false)]
public sealed class BabelStringEncryptionAttribute : Attribute
{
}
