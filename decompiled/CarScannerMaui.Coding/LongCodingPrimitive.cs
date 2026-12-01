using System;

namespace CarScannerMaui.Coding;

internal class LongCodingPrimitive
{
	public string Title { get; set; }

	public Func<byte[], bool> CheckDataDelegate { get; set; }

	public Func<byte[], byte[]> ChangeDataDelegate { get; set; }

	public LongCodingPrimitive(string Title, Func<byte[], bool> CheckDataDelegate, Func<byte[], byte[]> ChangeDataDelegate)
	{
		this.Title = Title;
		this.CheckDataDelegate = CheckDataDelegate;
		this.ChangeDataDelegate = ChangeDataDelegate;
	}
}
