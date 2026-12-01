using System;
using System.IO;
using System.Text;

namespace org.mariuszgromada.math.mxparser.syntaxchecker;

public class TokenMgrError : Exception
{
	public class EOFException : IOException
	{
	}

	public static int LEXICAL_ERROR = 0;

	public static int STATIC_LEXER_ERROR = 1;

	public static int INVALID_LEXICAL_STATE = 2;

	public static int LOOP_DETECTED = 3;

	private int errorCode;

	public override string Message => base.Message;

	public static string addEscapes(string str)
	{
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < str.Length; i++)
		{
			switch (str[i])
			{
			case '\b':
				stringBuilder.Append("\\b");
				continue;
			case '\t':
				stringBuilder.Append("\\t");
				continue;
			case '\n':
				stringBuilder.Append("\\n");
				continue;
			case '\f':
				stringBuilder.Append("\\f");
				continue;
			case '\r':
				stringBuilder.Append("\\r");
				continue;
			case '"':
				stringBuilder.Append("\\\"");
				continue;
			case '\'':
				stringBuilder.Append("\\'");
				continue;
			case '\\':
				stringBuilder.Append("\\\\");
				continue;
			case '\0':
				continue;
			}
			char c;
			if ((c = str[i]) < ' ' || c > '~')
			{
				int num = c;
				string text = "0000" + num.ToString("X");
				stringBuilder.Append("\\u" + text.Substring(text.Length - 4, text.Length));
			}
			else
			{
				stringBuilder.Append(c);
			}
		}
		return stringBuilder.ToString();
	}

	protected static string LexicalError(bool EOFSeen, int lexState, int errorLine, int errorColumn, string errorAfter, char curChar)
	{
		string[] array = new string[9]
		{
			"Lexical error at line ",
			errorLine.ToString(),
			", column ",
			errorColumn.ToString(),
			".  Encountered: ",
			null,
			null,
			null,
			null
		};
		string text;
		if (!EOFSeen)
		{
			string[] array2 = new string[5]
			{
				"\"",
				addEscapes(curChar.ToString() ?? ""),
				"\" (",
				null,
				null
			};
			int num = curChar;
			array2[3] = num.ToString();
			array2[4] = "), ";
			text = string.Concat(array2);
		}
		else
		{
			text = "<EOF> ";
		}
		array[5] = text;
		array[6] = "after : \"";
		array[7] = addEscapes(errorAfter);
		array[8] = "\"";
		return string.Concat(array);
	}

	public TokenMgrError()
	{
	}

	public TokenMgrError(string message, int reason)
		: base(message)
	{
		errorCode = reason;
	}

	public TokenMgrError(bool EOFSeen, int lexState, int errorLine, int errorColumn, string errorAfter, char curChar, int reason)
		: this(LexicalError(EOFSeen, lexState, errorLine, errorColumn, errorAfter, curChar), reason)
	{
	}
}
