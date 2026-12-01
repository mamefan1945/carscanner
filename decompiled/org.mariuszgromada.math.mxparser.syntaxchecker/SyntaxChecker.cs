using System.Collections.Generic;
using System.IO;

namespace org.mariuszgromada.math.mxparser.syntaxchecker;

public class SyntaxChecker : SyntaxCheckerConstants
{
	public SyntaxCheckerTokenManager token_source;

	private SimpleCharStream jj_input_stream;

	public Token token;

	public Token jj_nt;

	private long jj_ntk;

	private long jj_gen;

	private long[] jj_la1 = new long[21];

	private static long[] jj_la1_0;

	private static long[] jj_la1_1;

	private static long[] jj_la1_2;

	private static long[] jj_la1_3;

	private static long[] jj_la1_4;

	private List<long[]> jj_expentries = new List<long[]>();

	private long[] jj_expentry;

	private long jj_kind = -1L;

	public void checkSyntax()
	{
		start();
	}

	public void start()
	{
		long num = ((jj_ntk == -1) ? jj_init_ntk() : jj_ntk);
		if (num != 0L)
		{
			long num2 = num - 46;
			if ((ulong)num2 <= 79uL)
			{
				switch ((int)num2)
				{
				case 0:
				case 2:
				case 3:
				case 14:
				case 22:
				case 23:
				case 36:
				case 37:
				case 38:
				case 39:
				case 40:
				case 41:
				case 42:
				case 43:
				case 44:
				case 45:
				case 46:
				case 47:
				case 48:
				case 49:
				case 50:
				case 51:
				case 52:
				case 53:
				case 54:
				case 55:
				case 56:
				case 57:
				case 58:
				case 59:
				case 60:
				case 61:
				case 62:
				case 63:
				case 64:
				case 65:
				case 66:
				case 67:
				case 68:
				case 69:
				case 70:
				case 71:
				case 72:
				case 73:
				case 74:
				case 75:
				case 76:
				case 77:
				case 78:
				case 79:
					expression();
					jj_consume_token(0);
					return;
				}
			}
			jj_la1[0] = jj_gen;
			jj_consume_token(-1);
			throw new ParseException();
		}
		jj_consume_token(0);
	}

	public void expression()
	{
		binaryExpression();
	}

	public void binaryExpression()
	{
		unaryRigthExpression();
		while (true)
		{
			long num = ((jj_ntk == -1) ? jj_init_ntk() : jj_ntk);
			long num2 = num - 48;
			if ((ulong)num2 > 30uL)
			{
				break;
			}
			switch ((int)num2)
			{
			case 0:
			case 1:
			case 2:
			case 3:
			case 4:
			case 5:
			case 6:
			case 11:
			case 13:
			case 14:
			case 15:
			case 16:
			case 17:
			case 18:
			case 19:
			case 22:
			case 23:
			case 24:
			case 25:
			case 26:
			case 27:
			case 28:
			case 29:
			case 30:
			{
				num = ((jj_ntk == -1) ? jj_init_ntk() : jj_ntk);
				long num3 = num - 48;
				if ((ulong)num3 <= 30uL)
				{
					switch ((int)num3)
					{
					case 0:
						jj_consume_token(48);
						unaryRigthExpression();
						continue;
					case 1:
						jj_consume_token(49);
						unaryRigthExpression();
						continue;
					case 2:
						jj_consume_token(50);
						unaryRigthExpression();
						continue;
					case 3:
						jj_consume_token(51);
						unaryRigthExpression();
						continue;
					case 6:
						jj_consume_token(54);
						unaryRigthExpression();
						continue;
					case 4:
						jj_consume_token(52);
						unaryRigthExpression();
						continue;
					case 5:
						jj_consume_token(53);
						unaryRigthExpression();
						continue;
					case 11:
						jj_consume_token(59);
						unaryRigthExpression();
						continue;
					case 13:
						jj_consume_token(61);
						unaryRigthExpression();
						continue;
					case 16:
						jj_consume_token(64);
						unaryRigthExpression();
						continue;
					case 17:
						jj_consume_token(65);
						unaryRigthExpression();
						continue;
					case 14:
						jj_consume_token(62);
						unaryRigthExpression();
						continue;
					case 15:
						jj_consume_token(63);
						unaryRigthExpression();
						continue;
					case 18:
						jj_consume_token(66);
						unaryRigthExpression();
						continue;
					case 19:
						jj_consume_token(67);
						unaryRigthExpression();
						continue;
					case 28:
						jj_consume_token(76);
						unaryRigthExpression();
						continue;
					case 26:
						jj_consume_token(74);
						unaryRigthExpression();
						continue;
					case 30:
						jj_consume_token(78);
						unaryRigthExpression();
						continue;
					case 22:
						jj_consume_token(70);
						unaryRigthExpression();
						continue;
					case 23:
						jj_consume_token(71);
						unaryRigthExpression();
						continue;
					case 24:
						jj_consume_token(72);
						unaryRigthExpression();
						continue;
					case 25:
						jj_consume_token(73);
						unaryRigthExpression();
						continue;
					case 27:
						jj_consume_token(75);
						unaryRigthExpression();
						continue;
					case 29:
						jj_consume_token(77);
						unaryRigthExpression();
						continue;
					}
				}
				jj_la1[2] = jj_gen;
				jj_consume_token(-1);
				throw new ParseException();
			}
			}
			break;
		}
		jj_la1[1] = jj_gen;
	}

	public void unaryRigthExpression()
	{
		unaryLeftExpression();
		long num = ((jj_ntk == -1) ? jj_init_ntk() : jj_ntk);
		if ((ulong)(num - 55) <= 1uL)
		{
			switch ((jj_ntk == -1) ? jj_init_ntk() : jj_ntk)
			{
			case 55L:
				jj_consume_token(55);
				break;
			case 56L:
				jj_consume_token(56);
				break;
			default:
				jj_la1[3] = jj_gen;
				jj_consume_token(-1);
				throw new ParseException();
			}
		}
		else
		{
			jj_la1[4] = jj_gen;
		}
	}

	public void unaryLeftExpression()
	{
		long num = ((jj_ntk == -1) ? jj_init_ntk() : jj_ntk);
		if ((ulong)(num - 68) <= 1uL)
		{
			switch ((jj_ntk == -1) ? jj_init_ntk() : jj_ntk)
			{
			case 68L:
				jj_consume_token(68);
				break;
			case 69L:
				jj_consume_token(69);
				break;
			default:
				jj_la1[5] = jj_gen;
				jj_consume_token(-1);
				throw new ParseException();
			}
		}
		else
		{
			jj_la1[6] = jj_gen;
		}
		itemExpression();
	}

	public void itemExpression()
	{
		long num = ((jj_ntk == -1) ? jj_init_ntk() : jj_ntk);
		if ((ulong)(num - 48) <= 1uL)
		{
			switch ((jj_ntk == -1) ? jj_init_ntk() : jj_ntk)
			{
			case 48L:
				jj_consume_token(48);
				break;
			case 49L:
				jj_consume_token(49);
				break;
			default:
				jj_la1[7] = jj_gen;
				jj_consume_token(-1);
				throw new ParseException();
			}
		}
		else
		{
			jj_la1[8] = jj_gen;
		}
		num = ((jj_ntk == -1) ? jj_init_ntk() : jj_ntk);
		long num2 = num - 46;
		if ((ulong)num2 <= 79uL)
		{
			switch ((int)num2)
			{
			case 36:
			case 37:
			case 38:
			case 39:
			case 40:
			case 41:
			case 42:
			case 43:
			case 44:
			case 45:
			case 46:
			case 47:
			case 48:
			case 49:
			case 50:
			case 51:
			case 52:
			case 53:
			case 54:
			case 55:
			case 56:
			case 57:
			case 58:
			case 59:
			case 60:
			case 61:
			case 62:
			case 63:
			case 64:
			case 65:
			case 66:
			case 67:
			case 68:
			case 69:
			case 70:
			case 71:
			case 72:
			case 73:
			case 74:
			case 75:
			case 76:
			{
				long num3 = ((jj_ntk == -1) ? jj_init_ntk() : jj_ntk);
				long num5 = num3 - 82;
				if ((ulong)num5 <= 40uL)
				{
					switch ((int)num5)
					{
					case 0:
						jj_consume_token(82);
						return;
					case 39:
						jj_consume_token(121);
						return;
					case 38:
						jj_consume_token(120);
						return;
					case 37:
						jj_consume_token(119);
						return;
					case 1:
						jj_consume_token(83);
						return;
					case 2:
						jj_consume_token(84);
						return;
					case 3:
						jj_consume_token(85);
						return;
					case 4:
						jj_consume_token(86);
						return;
					case 5:
						jj_consume_token(87);
						return;
					case 6:
						jj_consume_token(88);
						return;
					case 7:
						jj_consume_token(89);
						return;
					case 8:
						jj_consume_token(90);
						return;
					case 9:
						jj_consume_token(91);
						return;
					case 10:
						jj_consume_token(92);
						return;
					case 11:
						jj_consume_token(93);
						return;
					case 12:
						jj_consume_token(94);
						return;
					case 13:
						jj_consume_token(95);
						return;
					case 14:
						jj_consume_token(96);
						return;
					case 15:
						jj_consume_token(97);
						return;
					case 16:
						jj_consume_token(98);
						return;
					case 17:
						jj_consume_token(99);
						return;
					case 18:
						jj_consume_token(100);
						return;
					case 19:
						jj_consume_token(101);
						return;
					case 20:
						jj_consume_token(102);
						return;
					case 21:
						jj_consume_token(103);
						return;
					case 22:
						jj_consume_token(104);
						return;
					case 23:
						jj_consume_token(105);
						return;
					case 24:
						jj_consume_token(106);
						return;
					case 25:
						jj_consume_token(107);
						return;
					case 26:
						jj_consume_token(108);
						return;
					case 27:
						jj_consume_token(109);
						return;
					case 28:
						jj_consume_token(110);
						return;
					case 29:
						jj_consume_token(111);
						return;
					case 30:
						jj_consume_token(112);
						return;
					case 31:
						jj_consume_token(113);
						return;
					case 32:
						jj_consume_token(114);
						return;
					case 33:
						jj_consume_token(115);
						return;
					case 34:
						jj_consume_token(116);
						return;
					case 35:
						jj_consume_token(117);
						return;
					case 36:
						jj_consume_token(118);
						return;
					case 40:
						jj_consume_token(122);
						return;
					}
				}
				jj_la1[9] = jj_gen;
				jj_consume_token(-1);
				throw new ParseException();
			}
			case 14:
			case 77:
			case 78:
			case 79:
			{
				long num3 = ((jj_ntk == -1) ? jj_init_ntk() : jj_ntk);
				if (num3 != 60)
				{
					long num4 = num3 - 123;
					if ((ulong)num4 > 2uL)
					{
						goto IL_04e1;
					}
					switch ((int)num4)
					{
					case 0:
					case 2:
						break;
					case 1:
						goto IL_04d6;
					default:
						goto IL_04e1;
					}
				}
				grIdentifier();
				goto IL_04fe;
			}
			case 0:
				{
					jj_consume_token(46);
					expression();
					jj_consume_token(47);
					return;
				}
				IL_04e1:
				jj_la1[10] = jj_gen;
				jj_consume_token(-1);
				throw new ParseException();
				IL_04d6:
				jj_consume_token(124);
				goto IL_04fe;
				IL_04fe:
				if (((jj_ntk == -1) ? jj_init_ntk() : jj_ntk) == 46)
				{
					jj_consume_token(46);
					argumentList();
					jj_consume_token(47);
				}
				else
				{
					jj_la1[11] = jj_gen;
				}
				return;
			}
		}
		jj_la1[12] = jj_gen;
		jj_consume_token(-1);
		throw new ParseException();
	}

	public void argumentList()
	{
		long num = ((jj_ntk == -1) ? jj_init_ntk() : jj_ntk);
		long num2 = num - 46;
		if ((ulong)num2 <= 79uL)
		{
			switch ((int)num2)
			{
			case 0:
			case 2:
			case 3:
			case 14:
			case 22:
			case 23:
			case 36:
			case 37:
			case 38:
			case 39:
			case 40:
			case 41:
			case 42:
			case 43:
			case 44:
			case 45:
			case 46:
			case 47:
			case 48:
			case 49:
			case 50:
			case 51:
			case 52:
			case 53:
			case 54:
			case 55:
			case 56:
			case 57:
			case 58:
			case 59:
			case 60:
			case 61:
			case 62:
			case 63:
			case 64:
			case 65:
			case 66:
			case 67:
			case 68:
			case 69:
			case 70:
			case 71:
			case 72:
			case 73:
			case 74:
			case 75:
			case 76:
			case 77:
			case 78:
			case 79:
				expression();
				while (true)
				{
					long num3 = ((jj_ntk == -1) ? jj_init_ntk() : jj_ntk);
					if ((ulong)(num3 - 57) > 1uL)
					{
						break;
					}
					switch ((jj_ntk == -1) ? jj_init_ntk() : jj_ntk)
					{
					case 57L:
						jj_consume_token(57);
						break;
					case 58L:
						jj_consume_token(58);
						break;
					default:
						jj_la1[14] = jj_gen;
						jj_consume_token(-1);
						throw new ParseException();
					}
					expression();
				}
				jj_la1[13] = jj_gen;
				return;
			}
		}
		jj_la1[15] = jj_gen;
	}

	public void grIdentifier()
	{
		switch ((jj_ntk == -1) ? jj_init_ntk() : jj_ntk)
		{
		case 123L:
			jj_consume_token(123);
			break;
		case 60L:
			jj_consume_token(60);
			break;
		case 125L:
		{
			jj_consume_token(125);
			long num4;
			do
			{
				switch ((jj_ntk == -1) ? jj_init_ntk() : jj_ntk)
				{
				case 79L:
					jj_consume_token(79);
					break;
				case 123L:
					jj_consume_token(123);
					while (true)
					{
						long num = ((jj_ntk == -1) ? jj_init_ntk() : jj_ntk);
						long num2 = num - 46;
						if ((ulong)num2 <= 22uL)
						{
							switch ((int)num2)
							{
							case 7:
							case 9:
							case 10:
							case 12:
							case 13:
							case 14:
							case 15:
							case 17:
							case 19:
								goto end_IL_008e;
							case 0:
							case 1:
							case 2:
							case 3:
							case 4:
							case 5:
							case 6:
							case 8:
							case 11:
							case 16:
							case 18:
							case 20:
							case 21:
							case 22:
								goto IL_0131;
							}
						}
						if (num != 82)
						{
							break;
						}
						goto IL_0131;
						IL_021c:
						jj_consume_token(46);
						continue;
						IL_020e:
						jj_consume_token(51);
						continue;
						IL_022a:
						jj_consume_token(47);
						continue;
						IL_01f2:
						jj_consume_token(67);
						continue;
						IL_0200:
						jj_consume_token(50);
						continue;
						IL_0131:
						num = ((jj_ntk == -1) ? jj_init_ntk() : jj_ntk);
						long num3 = num - 46;
						if ((ulong)num3 <= 22uL)
						{
							switch ((int)num3)
							{
							case 22:
								goto IL_01c8;
							case 8:
								goto IL_01d6;
							case 6:
								goto IL_01e4;
							case 21:
								goto IL_01f2;
							case 4:
								goto IL_0200;
							case 5:
								goto IL_020e;
							case 0:
								goto IL_021c;
							case 1:
								goto IL_022a;
							case 3:
								goto IL_0238;
							case 2:
								goto IL_0246;
							case 11:
								goto IL_0254;
							case 20:
								goto IL_0262;
							case 18:
								goto IL_0270;
							case 16:
								goto IL_027e;
							case 7:
							case 9:
							case 10:
							case 12:
							case 13:
							case 14:
							case 15:
							case 17:
							case 19:
								goto IL_029a;
							}
						}
						if (num != 82)
						{
							goto IL_029a;
						}
						jj_consume_token(82);
						continue;
						IL_01d6:
						jj_consume_token(54);
						continue;
						IL_01c8:
						jj_consume_token(68);
						continue;
						IL_01e4:
						jj_consume_token(52);
						continue;
						IL_029a:
						jj_la1[17] = jj_gen;
						jj_consume_token(-1);
						throw new ParseException();
						IL_027e:
						jj_consume_token(62);
						continue;
						IL_0270:
						jj_consume_token(64);
						continue;
						IL_0262:
						jj_consume_token(66);
						continue;
						IL_0254:
						jj_consume_token(57);
						continue;
						IL_0246:
						jj_consume_token(48);
						continue;
						IL_0238:
						jj_consume_token(49);
						continue;
						end_IL_008e:
						break;
					}
					jj_la1[16] = jj_gen;
					break;
				default:
					jj_la1[18] = jj_gen;
					jj_consume_token(-1);
					throw new ParseException();
				}
				num4 = ((jj_ntk == -1) ? jj_init_ntk() : jj_ntk);
			}
			while (num4 == 79 || num4 == 123);
			jj_la1[19] = jj_gen;
			jj_consume_token(126);
			break;
		}
		default:
			jj_la1[20] = jj_gen;
			jj_consume_token(-1);
			throw new ParseException();
		}
	}

	static SyntaxChecker()
	{
		jj_la1_init_0();
		jj_la1_init_1();
		jj_la1_init_2();
		jj_la1_init_3();
		jj_la1_init_4();
	}

	private static void jj_la1_init_0()
	{
		long[] array = new long[21];
		array[0] = 1L;
		jj_la1_0 = array;
	}

	private static void jj_la1_init_1()
	{
		jj_la1_1 = new long[21]
		{
			268648448L, 3900637184L, 3900637184L, 25165824L, 25165824L, 0L, 0L, 196608L, 196608L, 0L,
			268435456L, 16384L, 268451840L, 100663296L, 100663296L, 268648448L, 1113571328L, 1113571328L, 0L, 0L,
			268435456L
		};
	}

	private static void jj_la1_init_2()
	{
		jj_la1_2 = new long[21]
		{
			4294705200L, 32719L, 32719L, 0L, 0L, 48L, 48L, 0L, 0L, 4294705152L,
			0L, 0L, 4294705152L, 0L, 0L, 4294705200L, 262173L, 262173L, 32768L, 32768L,
			0L
		};
	}

	private static void jj_la1_init_3()
	{
		jj_la1_3 = new long[21]
		{
			1073741823L, 0L, 0L, 0L, 0L, 0L, 0L, 0L, 0L, 134217727L,
			939524096L, 0L, 1073741823L, 0L, 0L, 1073741823L, 0L, 0L, 134217728L, 134217728L,
			671088640L
		};
	}

	private static void jj_la1_init_4()
	{
		jj_la1_4 = new long[21];
	}

	public SyntaxChecker(Stream stream)
	{
		jj_input_stream = new SimpleCharStream(stream, 1, 1);
		token_source = new SyntaxCheckerTokenManager(jj_input_stream);
		token = new Token();
		jj_ntk = -1L;
		jj_gen = 0L;
		for (int num = 0; num < 21; num++)
		{
			jj_la1[num] = -1L;
		}
	}

	public void ReInit(Stream stream)
	{
		jj_input_stream.ReInit(stream, 1, 1);
		token_source.ReInit(jj_input_stream);
		token = new Token();
		jj_ntk = -1L;
		jj_gen = 0L;
		for (int num = 0; num < 21; num++)
		{
			jj_la1[num] = -1L;
		}
	}

	public SyntaxChecker(TextReader stream)
	{
		jj_input_stream = new SimpleCharStream(stream, 1, 1);
		token_source = new SyntaxCheckerTokenManager(jj_input_stream);
		token = new Token();
		jj_ntk = -1L;
		jj_gen = 0L;
		for (int num = 0; num < 21; num++)
		{
			jj_la1[num] = -1L;
		}
	}

	public void ReInit(TextReader stream)
	{
		jj_input_stream.ReInit(stream, 1, 1);
		token_source.ReInit(jj_input_stream);
		token = new Token();
		jj_ntk = -1L;
		jj_gen = 0L;
		for (int num = 0; num < 21; num++)
		{
			jj_la1[num] = -1L;
		}
	}

	public SyntaxChecker(SyntaxCheckerTokenManager tm)
	{
		token_source = tm;
		token = new Token();
		jj_ntk = -1L;
		jj_gen = 0L;
		for (int num = 0; num < 21; num++)
		{
			jj_la1[num] = -1L;
		}
	}

	public void ReInit(SyntaxCheckerTokenManager tm)
	{
		token_source = tm;
		token = new Token();
		jj_ntk = -1L;
		jj_gen = 0L;
		for (int num = 0; num < 21; num++)
		{
			jj_la1[num] = -1L;
		}
	}

	private Token jj_consume_token(int kind)
	{
		Token token;
		if ((token = this.token).next != null)
		{
			this.token = this.token.next;
		}
		else
		{
			this.token = (this.token.next = token_source.getNextToken());
		}
		jj_ntk = -1L;
		if (this.token.kind == kind)
		{
			jj_gen++;
			return this.token;
		}
		this.token = token;
		jj_kind = kind;
		throw generateParseException();
	}

	public Token getNextToken()
	{
		if (token.next != null)
		{
			token = token.next;
		}
		else
		{
			token = (token.next = token_source.getNextToken());
		}
		jj_ntk = -1L;
		jj_gen++;
		return token;
	}

	public Token getToken(int index)
	{
		Token token = this.token;
		for (int num = 0; num < index; num++)
		{
			token = ((token.next == null) ? (token.next = token_source.getNextToken()) : token.next);
		}
		return token;
	}

	private long jj_init_ntk()
	{
		if ((jj_nt = token.next) == null)
		{
			return jj_ntk = (token.next = token_source.getNextToken()).kind;
		}
		return jj_ntk = jj_nt.kind;
	}

	public ParseException generateParseException()
	{
		jj_expentries.Clear();
		bool[] array = new bool[129];
		for (int num = 0; num < 129; num++)
		{
			array[num] = false;
		}
		if (jj_kind >= 0)
		{
			array[jj_kind] = true;
			jj_kind = -1L;
		}
		for (int num2 = 0; num2 < 21; num2++)
		{
			if (jj_la1[num2] != jj_gen)
			{
				continue;
			}
			for (int num3 = 0; num3 < 32; num3++)
			{
				if ((jj_la1_0[num2] & (1 << num3)) != 0L)
				{
					array[num3] = true;
				}
				if ((jj_la1_1[num2] & (1 << num3)) != 0L)
				{
					array[32 + num3] = true;
				}
				if ((jj_la1_2[num2] & (1 << num3)) != 0L)
				{
					array[64 + num3] = true;
				}
				if ((jj_la1_3[num2] & (1 << num3)) != 0L)
				{
					array[96 + num3] = true;
				}
				if ((jj_la1_4[num2] & (1 << num3)) != 0L)
				{
					array[128 + num3] = true;
				}
			}
		}
		for (int num4 = 0; num4 < 129; num4++)
		{
			if (array[num4])
			{
				jj_expentry = new long[1];
				jj_expentry[0] = num4;
				jj_expentries.Add(jj_expentry);
			}
		}
		long[][] array2 = new long[jj_expentries.Count][];
		for (int num5 = 0; num5 < jj_expentries.Count; num5++)
		{
			array2[num5] = jj_expentries[num5];
		}
		return new ParseException(token, array2, tokenImage);
	}

	public void enable_tracing()
	{
	}

	public void disable_tracing()
	{
	}
}
