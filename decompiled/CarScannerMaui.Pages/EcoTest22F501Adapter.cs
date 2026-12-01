using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using CarScannerMaui.OBD2.PIDS;

namespace CarScannerMaui.Pages;

internal sealed class EcoTest22F501Adapter : IDisposable
{
	private sealed class TestPair
	{
		public bool SupportedReceived;

		public bool ReadyReceived;

		public bool Supported;

		public bool Complete;

		public ECUTest? Test;

		public required PIDWithFloatValueFormula SupportedPid { get; init; }

		public required PIDWithFloatValueFormula ReadyPid { get; init; }
	}

	private const string Command = "22F501";

	private const int GeneratedIdsOffset = 500000;

	private static readonly (int SupportedId, int ReadyId)[] TestIds = new (int, int)[20]
	{
		(1094, 1098),
		(1095, 1099),
		(1096, 1100),
		(1097, 1101),
		(1102, 1106),
		(1103, 1107),
		(1104, 1108),
		(1105, 1109),
		(1110, 1114),
		(1111, 1115),
		(1112, 1116),
		(1113, 1117),
		(1118, 1122),
		(1119, 1123),
		(1120, 1124),
		(1121, 1125),
		(1126, 1130),
		(1127, 1131),
		(1128, 1132),
		(1129, 1133)
	};

	private readonly object _sync = new object();

	private readonly List<TestPair> _pairs;

	private readonly Dictionary<PID, (TestPair Pair, bool IsSupported)> _bindings;

	private bool _started;

	private bool _disposed;

	public PID RequestPid { get; }

	public event EventHandler? DataChanged;

	private EcoTest22F501Adapter(List<TestPair> pairs)
	{
		_pairs = pairs;
		_bindings = new Dictionary<PID, (TestPair, bool)>(pairs.Count * 2);
		foreach (TestPair pair in pairs)
		{
			_bindings.Add(pair.SupportedPid, (pair, true));
			_bindings.Add(pair.ReadyPid, (pair, false));
		}
		RequestPid = pairs[0].SupportedPid;
	}

	public static EcoTest22F501Adapter? TryCreate(IReadOnlyList<PID> pidCollection)
	{
		if (pidCollection == null)
		{
			return null;
		}
		Dictionary<int, PIDWithFloatValueFormula> dictionary = new Dictionary<int, PIDWithFloatValueFormula>();
		foreach (PID item in pidCollection)
		{
			if (item is PIDWithFloatValueFormula value && item.IsAvailable && string.Equals(item.Command, "22F501", StringComparison.OrdinalIgnoreCase))
			{
				int num = ((item.Id >= 500000) ? (item.Id - 500000) : item.Id);
				if (num >= 1094 && num <= 1133)
				{
					dictionary.TryAdd(num, value);
				}
			}
		}
		List<TestPair> list = new List<TestPair>(TestIds.Length);
		(int, int)[] testIds = TestIds;
		for (int num2 = 0; num2 < testIds.Length; num2++)
		{
			var (key, key2) = testIds[num2];
			if (dictionary.TryGetValue(key, out var value2) && dictionary.TryGetValue(key2, out var value3))
			{
				list.Add(new TestPair
				{
					SupportedPid = value2,
					ReadyPid = value3
				});
			}
		}
		if (list.Count != 0)
		{
			return new EcoTest22F501Adapter(list);
		}
		return null;
	}

	public void Start()
	{
		lock (_sync)
		{
			if (_disposed || _started)
			{
				return;
			}
			_started = true;
		}
		foreach (PID key in _bindings.Keys)
		{
			key.ValueChanged += Pid_ValueChanged;
		}
	}

	public void Stop()
	{
		lock (_sync)
		{
			if (!_started)
			{
				return;
			}
			_started = false;
		}
		foreach (PID key in _bindings.Keys)
		{
			key.ValueChanged -= Pid_ValueChanged;
		}
	}

	private void Pid_ValueChanged(object? sender, PID e)
	{
		bool flag = false;
		lock (_sync)
		{
			if (!_started || !_bindings.TryGetValue(e, out (TestPair, bool) value))
			{
				return;
			}
			double value2 = ((IPIDFloatValue)e).Value;
			if (value2 != 0.0 && value2 != 1.0)
			{
				return;
			}
			if (value.Item2)
			{
				bool flag2 = value2 == 1.0;
				flag = !value.Item1.SupportedReceived || value.Item1.Supported != flag2;
				value.Item1.SupportedReceived = true;
				value.Item1.Supported = flag2;
			}
			else
			{
				bool flag3 = value2 == 0.0;
				flag = !value.Item1.ReadyReceived || value.Item1.Complete != flag3;
				value.Item1.ReadyReceived = true;
				value.Item1.Complete = flag3;
			}
			flag &= value.Item1.SupportedReceived && value.Item1.ReadyReceived;
		}
		if (flag)
		{
			DataChanged?.Invoke(this, EventArgs.Empty);
		}
	}

	public void ApplyTo(ObservableCollection<ECUTest> group)
	{
		(TestPair, bool, bool)[] array;
		lock (_sync)
		{
			array = (from testPair2 in _pairs
				where testPair2.SupportedReceived && testPair2.ReadyReceived
				select (x: testPair2, Supported: testPair2.Supported, Complete: testPair2.Complete)).ToArray();
		}
		(TestPair, bool, bool)[] array2 = array;
		for (int num = 0; num < array2.Length; num++)
		{
			var (testPair, flag, flag2) = array2[num];
			if (testPair.Test == null)
			{
				testPair.Test = new ECUTest(testPair.SupportedPid.Name)
				{
					Available = flag,
					Complete = flag2
				};
				group.Add(testPair.Test);
				continue;
			}
			if (testPair.Test.Available != flag)
			{
				testPair.Test.Available = flag;
			}
			if (testPair.Test.Complete != flag2)
			{
				testPair.Test.Complete = flag2;
			}
		}
	}

	public void Dispose()
	{
		Stop();
		lock (_sync)
		{
			_disposed = true;
		}
		DataChanged = null;
	}
}
