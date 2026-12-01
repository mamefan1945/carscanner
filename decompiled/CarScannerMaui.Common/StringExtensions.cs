using System;
using System.Linq;

namespace CarScannerMaui.Common;

public static class StringExtensions
{
	public ref struct LineSplitEnumerator(ReadOnlySpan<char> str)
	{
		private ReadOnlySpan<char> _str = str;

		public LineSplitEntry Current { get; private set; } = default;

		public LineSplitEnumerator GetEnumerator()
		{
			return this;
		}

		public bool MoveNext()
		{
			ReadOnlySpan<char> str = _str;
			if (str.Length == 0)
			{
				return false;
			}
			int num = str.IndexOfAny('\r', '\n');
			if (num == -1)
			{
				_str = ReadOnlySpan<char>.Empty;
				Current = new LineSplitEntry(str, ReadOnlySpan<char>.Empty);
				return true;
			}
			if (num < str.Length - 1 && str[num] == '\r' && str[num + 1] == '\n')
			{
				Current = new LineSplitEntry(str.Slice(0, num), str.Slice(num, 2));
				_str = str.Slice(num + 2);
				return true;
			}
			Current = new LineSplitEntry(str.Slice(0, num), str.Slice(num, 1));
			_str = str.Slice(num + 1);
			return true;
		}
	}

	public readonly ref struct LineSplitEntry(ReadOnlySpan<char> line, ReadOnlySpan<char> separator)
	{
		public ReadOnlySpan<char> Line { get; } = line;

		public ReadOnlySpan<char> Separator { get; } = separator;

		public void Deconstruct(out ReadOnlySpan<char> line, out ReadOnlySpan<char> separator)
		{
			line = Line;
			separator = Separator;
		}

		public static implicit operator ReadOnlySpan<char>(LineSplitEntry entry)
		{
			return entry.Line;
		}
	}

	public static LineSplitEnumerator SplitLines(this string str)
	{
		return new LineSplitEnumerator(str);
	}

	public static bool EqualsWithoutSpacesAndPunctuationTo(this string one, string other)
	{
		return IsStringsEqualsWithoutSpacesAndPunctuation(one, other);
	}

	public static bool IsStringsEqualsWithoutSpacesAndPunctuation(string one, string two)
	{
		if (one == null && two == null)
		{
			return true;
		}
		if (one == null || two == null)
		{
			return false;
		}
		if (one.Length == two.Length)
		{
			return one.Equals(two, StringComparison.OrdinalIgnoreCase);
		}
		string text = new string(one.Where((char c2) => !char.IsPunctuation(c2) && !char.IsSeparator(c2) && !char.IsControl(c2) && c2 != ' ').ToArray());
		string value = new string(two.Where((char c2) => !char.IsPunctuation(c2) && !char.IsSeparator(c2) && !char.IsControl(c2) && c2 != ' ').ToArray());
		if (text.Equals(value, StringComparison.OrdinalIgnoreCase))
		{
			return true;
		}
		return false;
	}
}
