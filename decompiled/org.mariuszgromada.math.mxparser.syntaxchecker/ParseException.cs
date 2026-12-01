using System;
using System.Text;

namespace org.mariuszgromada.math.mxparser.syntaxchecker;

public class ParseException : Exception
{
	protected bool specialConstructor;

	public Token currentToken;

	public long[][] expectedTokenSequences;

	public string[] tokenImage;

	protected string eol = "\n";

	public override string Message
	{
		get
		{
			if (!specialConstructor)
			{
				return base.Message;
			}
			StringBuilder stringBuilder = new StringBuilder();
			int num = 0;
			for (int i = 0; i < expectedTokenSequences.Length; i++)
			{
				if (num < expectedTokenSequences[i].Length)
				{
					num = expectedTokenSequences[i].Length;
				}
				for (int j = 0; j < expectedTokenSequences[i].Length; j++)
				{
					stringBuilder.Append(tokenImage[expectedTokenSequences[i][j]]).Append(" ");
				}
				if (expectedTokenSequences[i][expectedTokenSequences[i].Length - 1] != 0L)
				{
					stringBuilder.Append("...");
				}
				stringBuilder.Append(eol).Append("    ");
			}
			string text = "Encountered \"";
			Token next = currentToken.next;
			for (int k = 0; k < num; k++)
			{
				if (k != 0)
				{
					text += " ";
				}
				if (next.kind == 0)
				{
					text += tokenImage[0];
					break;
				}
				text += add_escapes(next.image);
				next = next.next;
			}
			text = text + "\" at line " + currentToken.next.beginLine + ", column " + currentToken.next.beginColumn;
			text = text + "." + eol;
			text = ((expectedTokenSequences.Length != 1) ? (text + "Was expecting one of:" + eol + "    ") : (text + "Was expecting:" + eol + "    "));
			return text + stringBuilder.ToString();
		}
	}

	public ParseException(Token currentTokenVal, long[][] expectedTokenSequencesVal, string[] tokenImageVal)
		: base("")
	{
		specialConstructor = true;
		currentToken = currentTokenVal;
		expectedTokenSequences = expectedTokenSequencesVal;
		tokenImage = tokenImageVal;
	}

	public ParseException()
	{
		specialConstructor = false;
	}

	public ParseException(string message)
		: base(message)
	{
		specialConstructor = false;
	}

	protected string add_escapes(string str)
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
				string text = "0000" + num.ToString("x");
				stringBuilder.Append("\\u" + text.Substring(text.Length - 4, text.Length));
			}
			else
			{
				stringBuilder.Append(c);
			}
		}
		return stringBuilder.ToString();
	}
}
