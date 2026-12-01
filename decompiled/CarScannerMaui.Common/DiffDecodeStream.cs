using System;
using System.IO;
using System.Text;

namespace CarScannerMaui.Common;

public class DiffDecodeStream : Stream
{
	private Stream oldDataStream;

	private Stream newDataStream;

	private MemoryStream ms;

	public override bool CanRead => true;

	public override bool CanSeek => true;

	public override bool CanWrite => false;

	public override long Length => ms.Length;

	public override long Position
	{
		get
		{
			return ms.Position;
		}
		set
		{
			ms.Position = value;
		}
	}

	public DiffDecodeStream(Stream oldDataStream, Stream newDataStream)
	{
		this.oldDataStream = oldDataStream;
		this.newDataStream = newDataStream;
	}

	[BabelProtect]
	public void a()
	{
		BinaryReader binaryReader = new BinaryReader(newDataStream, Encoding.Default, leaveOpen: true);
		try
		{
			ms = new MemoryStream();
			long num2 = default;
			byte[] array3 = default;
			byte[] array = default;
			uint num5 = default;
			byte[] array4 = default;
			while (true)
			{
				IL_0054:
				int num = af.c(59);
				while (true)
				{
					switch (num ^ 0x7A)
					{
					case 121:
						num2 = binaryReader.ReadInt64();
						num = 4;
						continue;
					case 122:
						array3 = binaryReader.ReadBytes(4);
						num = 3;
						continue;
					case 123:
						ms.Write(array, 0, array.Length);
						num = 251;
						continue;
					case 124:
						oldDataStream.Seek(0L, SeekOrigin.Begin);
						num = 7;
						continue;
					case 125:
						if (num2 < oldDataStream.Length)
						{
							num = 250;
							continue;
						}
						oldDataStream.CopyTo(ms);
						goto case 129;
					case 126:
						ms = new MemoryStream((int)num2);
						num = 6;
						continue;
					case 127:
						oldDataStream.Read(array, 0, array.Length);
						num = 1;
						continue;
					case 128:
						array = new byte[num2];
						num = al.ac(77);
						continue;
					case 129:
						ms.Seek(0L, SeekOrigin.Begin);
						while (newDataStream.Position < newDataStream.Length)
						{
							uint num3 = binaryReader.ReadUInt32();
							while (true)
							{
								int num4 = af.d(93);
								while (true)
								{
									switch (num4 ^ 0x79)
									{
									case 122:
										num5 = binaryReader.ReadUInt32();
										num4 = 2;
										continue;
									case 123:
										if (newDataStream.Length - newDataStream.Position < num5)
										{
											num4 = 5;
											continue;
										}
										goto end_IL_0159;
									case 124:
										throw new Exception();
									}
									break;
								}
								continue;
								end_IL_0159:
								break;
							}
							byte[] array2 = binaryReader.ReadBytes((int)num5);
							ms.Seek(num3, SeekOrigin.Begin);
							ms.Write(array2, 0, array2.Length);
						}
						ms.Seek(0L, SeekOrigin.Begin);
						while (true)
						{
							IL_0219:
							int num6 = al.ab(74);
							while (true)
							{
								switch (num6 ^ 0x7B)
								{
								case 121:
									array4 = Crc32.Calculate(ms);
									num6 = af.c(55);
									continue;
								case 122:
									if (array3[3] != array4[3])
									{
										num6 = 5;
										continue;
									}
									if (ms.Length == num2)
									{
										goto end_IL_01f0;
									}
									throw new Exception();
								case 123:
									if (array3[1] == array4[1])
									{
										num6 = 6;
										continue;
									}
									goto case 126;
								case 124:
									if (array3[0] == array4[0])
									{
										num6 = 0;
										continue;
									}
									goto case 126;
								case 125:
									if (array3[2] == array4[2])
									{
										num6 = 1;
										continue;
									}
									goto case 126;
								case 126:
									throw new Exception();
								}
								goto IL_0219;
								continue;
								end_IL_01f0:
								break;
							}
							break;
						}
						goto end_IL_001f;
					}
					goto IL_0054;
					continue;
					end_IL_001f:
					break;
				}
				break;
			}
		}
		finally
		{
			if (binaryReader != null && 0 == 0)
			{
				((IDisposable)binaryReader).Dispose();
			}
		}
		ms.Seek(0L, SeekOrigin.Begin);
	}

	public override void Flush()
	{
		throw new NotImplementedException();
	}

	public override int Read(byte[] buffer, int offset, int count)
	{
		return ms.Read(buffer, offset, count);
	}

	public override long Seek(long offset, SeekOrigin origin)
	{
		return ms.Seek((int)offset, origin);
	}

	public override void SetLength(long value)
	{
		throw new NotImplementedException();
	}

	public override void Write(byte[] buffer, int offset, int count)
	{
		throw new NotImplementedException();
	}

	protected override void Dispose(bool disposing)
	{
		try
		{
			ms?.Dispose();
		}
		catch (Exception)
		{
		}
		base.Dispose(disposing);
	}
}
