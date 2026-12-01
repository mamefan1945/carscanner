using System.CodeDom.Compiler;

namespace Microsoft.Maui.Controls.Generated;

[GeneratedCode("Microsoft.Maui.Controls.BindingSourceGen, Version=10.0.0.0, Culture=neutral, PublicKeyToken=null", "10.0.0.0")]
internal static class GeneratedBindingInterceptors
{
	private static bool ShouldUseSetter(BindingMode mode, BindableProperty bindableProperty)
	{
		switch (mode)
		{
		case BindingMode.Default:
			if (bindableProperty.DefaultBindingMode != BindingMode.OneWayToSource)
			{
				return bindableProperty.DefaultBindingMode == BindingMode.TwoWay;
			}
			return true;
		default:
			return false;
		case BindingMode.TwoWay:
		case BindingMode.OneWayToSource:
			return true;
		}
	}

	private static bool ShouldUseSetter(BindingMode mode)
	{
		if (mode != BindingMode.OneWayToSource && mode != BindingMode.TwoWay)
		{
			return mode == BindingMode.Default;
		}
		return true;
	}
}
