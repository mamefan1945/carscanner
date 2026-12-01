using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json.Serialization;

namespace CarScannerMaui.Common;

public class DictionaryAsArrayResolver2 : DefaultContractResolver
{
	protected override JsonContract CreateContract(Type objectType)
	{
		if (objectType.GetInterfaces().Any((Type type) => type == typeof(IDictionary) || (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(IDictionary<, >))))
		{
			return base.CreateArrayContract(objectType);
		}
		return base.CreateContract(objectType);
	}
}
