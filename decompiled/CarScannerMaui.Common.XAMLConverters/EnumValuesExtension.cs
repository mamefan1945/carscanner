using System;
using System.Collections;
using System.Collections.Generic;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Xaml;

namespace CarScannerMaui.Common.XAMLConverters;

[ContentProperty("EnumType")]
public class EnumValuesExtension : IMarkupExtension<IEnumerable>, IMarkupExtension
{
	public Type EnumType { get; set; }

	public IList<object> Values { get; } = new List<object>();

	public IEnumerable ProvideValue(IServiceProvider serviceProvider)
	{
		if (Values != null && Values.Count > 0)
		{
			return Values;
		}
		if (EnumType == null)
		{
			throw new InvalidOperationException("EnumType не задан");
		}
		if (EnumType == typeof(bool))
		{
			return new bool[2] { false, true };
		}
		if (!EnumType.IsEnum)
		{
			throw new InvalidOperationException("EnumType должен быть enum, а на самом деле " + EnumType.GetType());
		}
		return Enum.GetValues(EnumType);
	}

	object IMarkupExtension.ProvideValue(IServiceProvider serviceProvider)
	{
		return ProvideValue(serviceProvider);
	}
}
