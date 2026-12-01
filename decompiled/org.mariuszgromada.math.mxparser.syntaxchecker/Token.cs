namespace org.mariuszgromada.math.mxparser.syntaxchecker;

public class Token
{
	public int kind;

	public int beginLine;

	public int beginColumn;

	public int endLine;

	public int endColumn;

	public string image;

	public Token next;

	public Token specialToken;

	public Token()
		: this(-1, null)
	{
	}

	public Token(int kind)
		: this(kind, null)
	{
	}

	public Token(int kind, string image)
	{
		this.kind = kind;
		this.image = image;
	}

	public override string ToString()
	{
		return image;
	}

	public static Token newToken(int ofKind, string img)
	{
		return new Token(ofKind, img);
	}
}
