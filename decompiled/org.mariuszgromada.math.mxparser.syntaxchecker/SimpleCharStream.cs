using System;
using System.IO;

namespace org.mariuszgromada.math.mxparser.syntaxchecker;

public class SimpleCharStream
{
	public static bool staticFlag = false;

	private int bufsize;

	private int available;

	private int tokenBegin;

	public int bufpos = -1;

	protected int[] bufline;

	protected int[] bufcolumn;

	protected int column;

	protected int line = 1;

	protected bool prevCharIsCR;

	protected bool prevCharIsLF;

	protected TextReader inputStream;

	protected char[] buffer;

	protected int maxNextCharInd;

	protected int inBuf;

	protected int tabSize = 8;

	private bool stream_closed;

	private static IOException staticIOException = new IOException();

	protected void setTabSize(int i)
	{
		tabSize = i;
	}

	protected int getTabSize(int i)
	{
		return tabSize;
	}

	protected void ExpandBuff(bool wrapAround)
	{
		char[] destinationArray = new char[bufsize + 2048];
		int[] destinationArray2 = new int[bufsize + 2048];
		int[] destinationArray3 = new int[bufsize + 2048];
		try
		{
			if (wrapAround)
			{
				Array.Copy(buffer, tokenBegin, destinationArray, 0, bufsize - tokenBegin);
				Array.Copy(buffer, 0, destinationArray, bufsize - tokenBegin, bufpos);
				buffer = destinationArray;
				Array.Copy(bufline, tokenBegin, destinationArray2, 0, bufsize - tokenBegin);
				Array.Copy(bufline, 0, destinationArray2, bufsize - tokenBegin, bufpos);
				bufline = destinationArray2;
				Array.Copy(bufcolumn, tokenBegin, destinationArray3, 0, bufsize - tokenBegin);
				Array.Copy(bufcolumn, 0, destinationArray3, bufsize - tokenBegin, bufpos);
				bufcolumn = destinationArray3;
				maxNextCharInd = (bufpos += bufsize - tokenBegin);
			}
			else
			{
				Array.Copy(buffer, tokenBegin, destinationArray, 0, bufsize - tokenBegin);
				buffer = destinationArray;
				Array.Copy(bufline, tokenBegin, destinationArray2, 0, bufsize - tokenBegin);
				bufline = destinationArray2;
				Array.Copy(bufcolumn, tokenBegin, destinationArray3, 0, bufsize - tokenBegin);
				bufcolumn = destinationArray3;
				maxNextCharInd = (bufpos -= tokenBegin);
			}
		}
		catch (Exception ex)
		{
			throw new Exception(ex.ToString());
		}
		bufsize += 2048;
		available = bufsize;
		tokenBegin = 0;
	}

	protected void FillBuff()
	{
		if (maxNextCharInd == available)
		{
			if (available == bufsize)
			{
				if (tokenBegin > 2048)
				{
					bufpos = (maxNextCharInd = 0);
					available = tokenBegin;
				}
				else if (tokenBegin < 0)
				{
					bufpos = (maxNextCharInd = 0);
				}
				else
				{
					ExpandBuff(wrapAround: false);
				}
			}
			else if (available > tokenBegin)
			{
				available = bufsize;
			}
			else if (tokenBegin - available < 2048)
			{
				ExpandBuff(wrapAround: true);
			}
			else
			{
				available = tokenBegin;
			}
		}
		try
		{
			int num;
			if (stream_closed || (num = inputStream.Read(buffer, maxNextCharInd, available - maxNextCharInd)) <= 0)
			{
				stream_closed = true;
				inputStream.Dispose();
				throw staticIOException;
			}
			maxNextCharInd += num;
		}
		catch (IOException ex)
		{
			bufpos--;
			backup(0);
			if (tokenBegin == -1)
			{
				tokenBegin = bufpos;
			}
			throw ex;
		}
	}

	public char BeginToken()
	{
		tokenBegin = -1;
		char result = readChar();
		tokenBegin = bufpos;
		return result;
	}

	protected void UpdateLineColumn(char c)
	{
		column++;
		if (prevCharIsLF)
		{
			prevCharIsLF = false;
			line += (column = 1);
		}
		else if (prevCharIsCR)
		{
			prevCharIsCR = false;
			if (c == '\n')
			{
				prevCharIsLF = true;
			}
			else
			{
				line += (column = 1);
			}
		}
		switch (c)
		{
		case '\r':
			prevCharIsCR = true;
			break;
		case '\n':
			prevCharIsLF = true;
			break;
		case '\t':
			column--;
			column += tabSize - column % tabSize;
			break;
		}
		bufline[bufpos] = line;
		bufcolumn[bufpos] = column;
	}

	public char readChar()
	{
		if (inBuf > 0)
		{
			inBuf--;
			if (++bufpos == bufsize)
			{
				bufpos = 0;
			}
			return buffer[bufpos];
		}
		if (++bufpos >= maxNextCharInd)
		{
			FillBuff();
		}
		char c = buffer[bufpos];
		UpdateLineColumn(c);
		return c;
	}

	public int getColumn()
	{
		return bufcolumn[bufpos];
	}

	public int getLine()
	{
		return bufline[bufpos];
	}

	public int getEndColumn()
	{
		return bufcolumn[bufpos];
	}

	public int getEndLine()
	{
		return bufline[bufpos];
	}

	public int getBeginColumn()
	{
		return bufcolumn[tokenBegin];
	}

	public int getBeginLine()
	{
		return bufline[tokenBegin];
	}

	public void backup(int amount)
	{
		inBuf += amount;
		if ((bufpos -= amount) < 0)
		{
			bufpos += bufsize;
		}
	}

	public SimpleCharStream(TextReader dstream, int startline, int startcolumn, int buffersize)
	{
		inputStream = dstream;
		line = startline;
		column = startcolumn - 1;
		available = (bufsize = buffersize);
		buffer = new char[buffersize];
		bufline = new int[buffersize];
		bufcolumn = new int[buffersize];
	}

	public SimpleCharStream(TextReader dstream, int startline, int startcolumn)
		: this(dstream, startline, startcolumn, 4096)
	{
	}

	public SimpleCharStream(TextReader dstream)
		: this(dstream, 1, 1, 4096)
	{
	}

	public void ReInit(TextReader dstream, int startline, int startcolumn, int buffersize)
	{
		inputStream = dstream;
		line = startline;
		column = startcolumn - 1;
		if (buffer == null || buffersize != buffer.Length)
		{
			available = (bufsize = buffersize);
			buffer = new char[buffersize];
			bufline = new int[buffersize];
			bufcolumn = new int[buffersize];
		}
		prevCharIsLF = (prevCharIsCR = false);
		tokenBegin = (inBuf = (maxNextCharInd = 0));
		bufpos = -1;
	}

	public void ReInit(TextReader dstream, int startline, int startcolumn)
	{
		ReInit(dstream, startline, startcolumn, 4096);
	}

	public void ReInit(TextReader dstream)
	{
		ReInit(dstream, 1, 1, 4096);
	}

	public SimpleCharStream(Stream dstream, int startline, int startcolumn, int buffersize)
		: this(new StreamReader(dstream), startline, startcolumn, buffersize)
	{
	}

	public SimpleCharStream(Stream dstream, int startline, int startcolumn)
		: this(dstream, startline, startcolumn, 4096)
	{
	}

	public SimpleCharStream(Stream dstream)
		: this(dstream, 1, 1, 4096)
	{
	}

	public void ReInit(Stream dstream, int startline, int startcolumn, int buffersize)
	{
		ReInit(new StreamReader(dstream), startline, startcolumn, buffersize);
	}

	public void ReInit(Stream dstream)
	{
		ReInit(dstream, 1, 1, 4096);
	}

	public void ReInit(Stream dstream, int startline, int startcolumn)
	{
		ReInit(dstream, startline, startcolumn, 4096);
	}

	public string GetImage()
	{
		if (bufpos >= tokenBegin)
		{
			return new string(buffer, tokenBegin, bufpos - tokenBegin + 1);
		}
		return new string(buffer, tokenBegin, bufsize - tokenBegin) + new string(buffer, 0, bufpos + 1);
	}

	public char[] GetSuffix(int len)
	{
		char[] array = new char[len];
		if (bufpos + 1 >= len)
		{
			Array.Copy(buffer, bufpos - len + 1, array, 0, len);
		}
		else
		{
			Array.Copy(buffer, bufsize - (len - bufpos - 1), array, 0, len - bufpos - 1);
			Array.Copy(buffer, 0, array, len - bufpos - 1, bufpos + 1);
		}
		return array;
	}

	public void Done()
	{
		buffer = null;
		bufline = null;
		bufcolumn = null;
	}

	public void adjustBeginLineColumn(int newLine, int newCol)
	{
		int num = tokenBegin;
		int num2 = ((bufpos < tokenBegin) ? (bufsize - tokenBegin + bufpos + 1 + inBuf) : (bufpos - tokenBegin + inBuf + 1));
		int i = 0;
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		for (; i < num2; i++)
		{
			if (bufline[num3 = num % bufsize] != bufline[num4 = ++num % bufsize])
			{
				break;
			}
			bufline[num3] = newLine;
			int num6 = num5 + bufcolumn[num4] - bufcolumn[num3];
			bufcolumn[num3] = newCol + num5;
			num5 = num6;
		}
		if (i < num2)
		{
			bufline[num3] = newLine++;
			bufcolumn[num3] = newCol + num5;
			while (i++ < num2)
			{
				if (bufline[num3 = num % bufsize] != bufline[++num % bufsize])
				{
					bufline[num3] = newLine++;
				}
				else
				{
					bufline[num3] = newLine;
				}
			}
		}
		line = bufline[num3];
		column = bufcolumn[num3];
	}
}
