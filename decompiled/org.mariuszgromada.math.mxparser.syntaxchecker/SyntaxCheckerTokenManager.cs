using System;
using System.IO;

namespace org.mariuszgromada.math.mxparser.syntaxchecker;

public class SyntaxCheckerTokenManager : SyntaxCheckerConstants
{
	public TextWriter debugStream = new StreamWriter(new MemoryStream());

	private static int[] jjnextStates = new int[110]
	{
		241, 19, 242, 21, 243, 244, 245, 246, 43, 41,
		44, 39, 38, 39, 40, 41, 35, 34, 66, 68,
		70, 71, 73, 75, 62, 64, 53, 54, 55, 57,
		59, 48, 51, 77, 80, 83, 86, 89, 92, 95,
		98, 101, 213, 214, 215, 216, 217, 218, 219, 220,
		221, 222, 223, 224, 225, 226, 227, 228, 229, 230,
		231, 232, 233, 234, 235, 236, 237, 238, 239, 77,
		80, 83, 86, 89, 92, 95, 98, 101, 107, 111,
		115, 119, 123, 127, 131, 135, 139, 143, 147, 151,
		155, 159, 163, 167, 171, 175, 179, 183, 187, 191,
		195, 199, 203, 207, 211, 22, 23, 34, 35, 36
	};

	public static string[] jjstrLiteralImages;

	public static string[] lexStateNames;

	private static ulong[] jjtoToken;

	private static long[] jjtoSkip;

	protected SimpleCharStream input_stream;

	private long[] jjrounds = new long[248];

	private int[] jjstateSet = new int[496];

	protected char curChar;

	private int curLexState;

	private int defaultLexState;

	private int jjnewStateCnt;

	private long jjround;

	private int jjmatchedPos;

	private int jjmatchedKind;

	public void setDebugStream(TextWriter ds)
	{
		debugStream = ds;
	}

	private int jjStopStringLiteralDfa_0(int pos, ulong active0, ulong active1)
	{
		switch (pos)
		{
		case 0:
			if ((active1 & 0x10) != 0L)
			{
				return 66;
			}
			if ((active0 & 0x8000000000000L) != 0L)
			{
				return 16;
			}
			if ((active0 & 0x1000000000000L) != 0L)
			{
				return 248;
			}
			if ((active0 & 0x2000000000000L) != 0L || (active1 & 0x140) != 0L)
			{
				return 249;
			}
			if ((active0 & 0xC000000000000000uL) != 0L || (active1 & 0xA80) != 0L)
			{
				return 3;
			}
			if ((active0 & 0x80000000000000L) != 0L)
			{
				return 5;
			}
			if ((active1 & 0x2000000000000000L) != 0L)
			{
				return 62;
			}
			if ((active1 & 0x20) != 0L)
			{
				jjmatchedKind = 79;
				return 53;
			}
			return -1;
		case 1:
			if ((active1 & 0x40) != 0L)
			{
				jjmatchedKind = 127;
				jjmatchedPos = 1;
				return -1;
			}
			return -1;
		default:
			return -1;
		}
	}

	private int jjStartNfa_0(int pos, ulong active0, ulong active1)
	{
		return jjMoveNfa_0(jjStopStringLiteralDfa_0(pos, active0, active1), pos + 1);
	}

	private int jjStopAtPos(int pos, int kind)
	{
		jjmatchedKind = kind;
		jjmatchedPos = pos;
		return pos + 1;
	}

	private int jjStartNfaWithStates_0(int pos, int kind, int state)
	{
		jjmatchedKind = kind;
		jjmatchedPos = pos;
		try
		{
			curChar = input_stream.readChar();
		}
		catch (IOException)
		{
			return pos + 1;
		}
		return jjMoveNfa_0(state, pos + 1);
	}

	private int jjMoveStringLiteralDfa0_0()
	{
		switch ((int)curChar)
		{
		case 33:
			return jjStartNfaWithStates_0(0, 55, 5);
		case 35:
			return jjStopAtPos(0, 54);
		case 37:
			return jjStopAtPos(0, 56);
		case 40:
			jjmatchedKind = 46;
			return jjMoveStringLiteralDfa1_0(0uL, 16384uL);
		case 41:
			return jjStopAtPos(0, 47);
		case 42:
			return jjStopAtPos(0, 50);
		case 43:
			return jjStartNfaWithStates_0(0, 48, 248);
		case 44:
			return jjStopAtPos(0, 57);
		case 45:
			jjmatchedKind = 49;
			return jjMoveStringLiteralDfa1_0(0uL, 320uL);
		case 47:
			return jjStartNfaWithStates_0(0, 51, 16);
		case 59:
			return jjStopAtPos(0, 58);
		case 60:
			jjmatchedKind = 62;
			return jjMoveStringLiteralDfa1_0(9223372036854775808uL, 2688uL);
		case 62:
			jjmatchedKind = 64;
			return jjMoveStringLiteralDfa1_0(0uL, 2uL);
		case 64:
			return jjMoveStringLiteralDfa1_0(0uL, 32uL);
		case 91:
			return jjStartNfaWithStates_0(0, 125, 62);
		case 93:
			return jjStopAtPos(0, 126);
		case 94:
			jjmatchedKind = 52;
			return jjMoveStringLiteralDfa1_0(9007199254740992uL, 0uL);
		case 126:
			return jjStartNfaWithStates_0(0, 68, 66);
		default:
			return jjMoveNfa_0(0, 0);
		}
	}

	private int jjMoveStringLiteralDfa1_0(ulong active0, ulong active1)
	{
		try
		{
			curChar = input_stream.readChar();
		}
		catch (IOException)
		{
			jjStopStringLiteralDfa_0(0, active0, active1);
			return 1;
		}
		switch ((int)curChar)
		{
		case 43:
			return jjMoveStringLiteralDfa2_0(active0, 0uL, active1, 16384uL);
		case 45:
			return jjMoveStringLiteralDfa2_0(active0, 0uL, active1, 2240uL);
		case 47:
			return jjMoveStringLiteralDfa2_0(active0, 0uL, active1, 768uL);
		case 61:
			if ((active0 & 0x8000000000000000uL) != 0L)
			{
				return jjStopAtPos(1, 63);
			}
			if ((active1 & 2) != 0L)
			{
				return jjStopAtPos(1, 65);
			}
			break;
		case 94:
			if ((active0 & 0x20000000000000L) != 0L)
			{
				return jjStopAtPos(1, 53);
			}
			break;
		case 126:
			if ((active1 & 0x20) != 0L)
			{
				return jjStopAtPos(1, 69);
			}
			break;
		}
		return jjStartNfa_0(0, active0, active1);
	}

	private int jjMoveStringLiteralDfa2_0(ulong old0, ulong active0, ulong old1, ulong active1)
	{
		if (((active0 &= old0) | (active1 &= old1)) == 0L)
		{
			return jjStartNfa_0(0, old0, old1);
		}
		try
		{
			curChar = input_stream.readChar();
		}
		catch (IOException)
		{
			jjStopStringLiteralDfa_0(1, 0uL, active1);
			return 2;
		}
		switch ((int)curChar)
		{
		case 41:
			if ((active1 & 0x4000) != 0L)
			{
				return jjStopAtPos(2, 78);
			}
			break;
		case 45:
			if ((active1 & 0x80) != 0L)
			{
				return jjStopAtPos(2, 71);
			}
			if ((active1 & 0x200) != 0L)
			{
				return jjStopAtPos(2, 73);
			}
			break;
		case 62:
			if ((active1 & 0x40) != 0L)
			{
				return jjStopAtPos(2, 70);
			}
			if ((active1 & 0x100) != 0L)
			{
				return jjStopAtPos(2, 72);
			}
			if ((active1 & 0x800) != 0L)
			{
				return jjStopAtPos(2, 75);
			}
			break;
		}
		return jjStartNfa_0(1, 0uL, active1);
	}

	private void jjCheckNAdd(int state)
	{
		if (jjrounds[state] != jjround)
		{
			jjstateSet[jjnewStateCnt++] = state;
			jjrounds[state] = jjround;
		}
	}

	private void jjAddStates(int start, int end)
	{
		do
		{
			jjstateSet[jjnewStateCnt++] = jjnextStates[start];
		}
		while (start++ != end);
	}

	private void jjCheckNAddTwoStates(int state1, int state2)
	{
		jjCheckNAdd(state1);
		jjCheckNAdd(state2);
	}

	private void jjCheckNAddStates(int start, int end)
	{
		do
		{
			jjCheckNAdd(jjnextStates[start]);
		}
		while (start++ != end);
	}

	private void jjCheckNAddStates(int start)
	{
		jjCheckNAdd(jjnextStates[start]);
		jjCheckNAdd(jjnextStates[start + 1]);
	}

	private int jjMoveNfa_0(int startState, int curPos)
	{
		int num = 0;
		jjnewStateCnt = 248;
		int num2 = 1;
		jjstateSet[0] = startState;
		int num3 = int.MaxValue;
		while (true)
		{
			if (++jjround == int.MaxValue)
			{
				ReInitRounds();
			}
			if (curChar < '@')
			{
				ulong num4 = (ulong)(1L << (int)curChar);
				do
				{
					switch (jjstateSet[--num2])
					{
					case 66:
						if (curChar == '/')
						{
							jjstateSet[jjnewStateCnt++] = 69;
						}
						else if (curChar == '&')
						{
							jjstateSet[jjnewStateCnt++] = 67;
						}
						else if (curChar == '=' && num3 > 61)
						{
							num3 = 61;
						}
						if (curChar == '&' && num3 > 74)
						{
							num3 = 74;
						}
						break;
					case 0:
						if ((0x3FF000000000000L & num4) != 0L)
						{
							if (num3 > 82)
							{
								num3 = 82;
							}
							jjCheckNAddStates(0, 7);
						}
						else if ((0x8C00C09800000000uL & num4) != 0L)
						{
							if (num3 > 79)
							{
								num3 = 79;
							}
						}
						else if (curChar == '-')
						{
							jjCheckNAddStates(8, 11);
						}
						else if (curChar == '+')
						{
							jjCheckNAddStates(12, 15);
						}
						else if (curChar == '&')
						{
							jjstateSet[jjnewStateCnt++] = 14;
						}
						else if (curChar == '!')
						{
							jjstateSet[jjnewStateCnt++] = 5;
						}
						else if (curChar == '<')
						{
							jjstateSet[jjnewStateCnt++] = 3;
						}
						else if (curChar == '=')
						{
							jjstateSet[jjnewStateCnt++] = 1;
						}
						if (curChar == '.')
						{
							jjCheckNAdd(20);
						}
						else if (curChar == '/')
						{
							jjstateSet[jjnewStateCnt++] = 16;
						}
						else if (curChar == '&')
						{
							if (num3 > 67)
							{
								num3 = 67;
							}
						}
						else if (curChar == '=' && num3 > 59)
						{
							num3 = 59;
						}
						break;
					case 53:
						if (curChar == '>')
						{
							jjstateSet[jjnewStateCnt++] = 58;
						}
						else if (curChar == '<')
						{
							jjstateSet[jjnewStateCnt++] = 56;
						}
						else if (curChar == '&' && num3 > 77)
						{
							num3 = 77;
						}
						break;
					case 62:
						if (curChar == '%')
						{
							jjstateSet[jjnewStateCnt++] = 63;
						}
						if (curChar == '%')
						{
							jjCheckNAdd(61);
						}
						break;
					case 248:
						if ((0x100002600L & num4) != 0L)
						{
							jjCheckNAddTwoStates(40, 41);
						}
						else if (curChar == '-')
						{
							if (num3 > 127)
							{
								num3 = 127;
							}
						}
						else if (curChar == '+' && num3 > 127)
						{
							num3 = 127;
						}
						if ((0x100002600L & num4) != 0L)
						{
							jjCheckNAddTwoStates(38, 39);
						}
						break;
					case 249:
						if ((0x100002600L & num4) != 0L)
						{
							jjCheckNAddTwoStates(44, 39);
						}
						else if (curChar == '+')
						{
							if (num3 > 127)
							{
								num3 = 127;
							}
						}
						else if (curChar == '-' && num3 > 127)
						{
							num3 = 127;
						}
						if ((0x100002600L & num4) != 0L)
						{
							jjCheckNAddTwoStates(43, 41);
						}
						break;
					case 1:
						if (curChar == '=' && num3 > 59)
						{
							num3 = 59;
						}
						break;
					case 2:
						if (curChar == '=')
						{
							jjstateSet[jjnewStateCnt++] = 1;
						}
						break;
					case 3:
						if (curChar == '>' && num3 > 61)
						{
							num3 = 61;
						}
						break;
					case 4:
						if (curChar == '<')
						{
							jjstateSet[jjnewStateCnt++] = 3;
						}
						break;
					case 5:
						if (curChar == '=' && num3 > 61)
						{
							num3 = 61;
						}
						break;
					case 6:
						if (curChar == '!')
						{
							jjstateSet[jjnewStateCnt++] = 5;
						}
						break;
					case 11:
						if (curChar == '/' && num3 > 66)
						{
							num3 = 66;
						}
						break;
					case 13:
					case 14:
						if (curChar == '&' && num3 > 67)
						{
							num3 = 67;
						}
						break;
					case 15:
						if (curChar == '&')
						{
							jjstateSet[jjnewStateCnt++] = 14;
						}
						break;
					case 17:
						if (curChar == '/')
						{
							jjstateSet[jjnewStateCnt++] = 16;
						}
						break;
					case 18:
						if ((0x8C00C09800000000uL & num4) != 0L && num3 > 79)
						{
							num3 = 79;
						}
						break;
					case 19:
						if (curChar == '.')
						{
							jjCheckNAdd(20);
						}
						break;
					case 20:
						if ((0x3FF000000000000L & num4) != 0L)
						{
							if (num3 > 82)
							{
								num3 = 82;
							}
							jjCheckNAddTwoStates(20, 21);
						}
						break;
					case 22:
						if ((0x280000000000L & num4) != 0L)
						{
							jjCheckNAdd(23);
						}
						break;
					case 23:
						if ((0x3FF000000000000L & num4) != 0L)
						{
							if (num3 > 82)
							{
								num3 = 82;
							}
							jjCheckNAdd(23);
						}
						break;
					case 25:
						if (curChar == '.')
						{
							jjCheckNAdd(26);
						}
						break;
					case 26:
						if ((0x3000000000000L & num4) != 0L)
						{
							if (num3 > 119)
							{
								num3 = 119;
							}
							jjCheckNAdd(26);
						}
						break;
					case 28:
						if (curChar == '.')
						{
							jjCheckNAdd(29);
						}
						break;
					case 29:
						if ((0xFF000000000000L & num4) != 0L)
						{
							if (num3 > 120)
							{
								num3 = 120;
							}
							jjCheckNAdd(29);
						}
						break;
					case 31:
						if (curChar == '.')
						{
							jjCheckNAdd(32);
						}
						break;
					case 32:
						if ((0x3FF000000000000L & num4) != 0L)
						{
							if (num3 > 121)
							{
								num3 = 121;
							}
							jjCheckNAdd(32);
						}
						break;
					case 34:
						if ((0x3FF000000000000L & num4) != 0L)
						{
							if (num3 > 123)
							{
								num3 = 123;
							}
							jjAddStates(16, 17);
						}
						break;
					case 37:
						if (curChar == '+')
						{
							jjCheckNAddStates(12, 15);
						}
						break;
					case 38:
						if ((0x100002600L & num4) != 0L)
						{
							jjCheckNAddTwoStates(38, 39);
						}
						break;
					case 39:
						if (curChar == '+' && num3 > 127)
						{
							num3 = 127;
						}
						break;
					case 40:
						if ((0x100002600L & num4) != 0L)
						{
							jjCheckNAddTwoStates(40, 41);
						}
						break;
					case 41:
						if (curChar == '-' && num3 > 127)
						{
							num3 = 127;
						}
						break;
					case 42:
						if (curChar == '-')
						{
							jjCheckNAddStates(8, 11);
						}
						break;
					case 43:
						if ((0x100002600L & num4) != 0L)
						{
							jjCheckNAddTwoStates(43, 41);
						}
						break;
					case 44:
						if ((0x100002600L & num4) != 0L)
						{
							jjCheckNAddTwoStates(44, 39);
						}
						break;
					case 46:
						if (curChar == '+' && num3 > 124)
						{
							num3 = 124;
						}
						break;
					case 49:
						if (curChar == '-' && num3 > 124)
						{
							num3 = 124;
						}
						break;
					case 56:
						if (curChar == '<' && num3 > 77)
						{
							num3 = 77;
						}
						break;
					case 57:
						if (curChar == '<')
						{
							jjstateSet[jjnewStateCnt++] = 56;
						}
						break;
					case 58:
						if (curChar == '>' && num3 > 77)
						{
							num3 = 77;
						}
						break;
					case 59:
						if (curChar == '>')
						{
							jjstateSet[jjnewStateCnt++] = 58;
						}
						break;
					case 63:
						if (curChar == '%')
						{
							jjCheckNAdd(61);
						}
						break;
					case 64:
						if (curChar == '%')
						{
							jjstateSet[jjnewStateCnt++] = 63;
						}
						break;
					case 67:
						if (curChar == '&' && num3 > 74)
						{
							num3 = 74;
						}
						break;
					case 68:
						if (curChar == '&')
						{
							jjstateSet[jjnewStateCnt++] = 67;
						}
						break;
					case 70:
						if (curChar == '/')
						{
							jjstateSet[jjnewStateCnt++] = 69;
						}
						break;
					case 74:
						if (curChar == '/' && num3 > 76)
						{
							num3 = 76;
						}
						break;
					case 77:
						if (curChar == '1')
						{
							jjstateSet[jjnewStateCnt++] = 78;
						}
						break;
					case 78:
						if (curChar == '.')
						{
							if (num3 > 83)
							{
								num3 = 83;
							}
							jjCheckNAdd(79);
						}
						break;
					case 79:
						if (curChar == '1')
						{
							if (num3 > 83)
							{
								num3 = 83;
							}
							jjCheckNAdd(79);
						}
						break;
					case 80:
						if (curChar == '2')
						{
							jjstateSet[jjnewStateCnt++] = 81;
						}
						break;
					case 81:
						if (curChar == '.')
						{
							jjCheckNAdd(82);
						}
						break;
					case 82:
						if ((0x3000000000000L & num4) != 0L)
						{
							if (num3 > 84)
							{
								num3 = 84;
							}
							jjCheckNAdd(82);
						}
						break;
					case 83:
						if (curChar == '3')
						{
							jjstateSet[jjnewStateCnt++] = 84;
						}
						break;
					case 84:
						if (curChar == '.')
						{
							jjCheckNAdd(85);
						}
						break;
					case 85:
						if ((0x7000000000000L & num4) != 0L)
						{
							if (num3 > 85)
							{
								num3 = 85;
							}
							jjCheckNAdd(85);
						}
						break;
					case 86:
						if (curChar == '4')
						{
							jjstateSet[jjnewStateCnt++] = 87;
						}
						break;
					case 87:
						if (curChar == '.')
						{
							jjCheckNAdd(88);
						}
						break;
					case 88:
						if ((0xF000000000000L & num4) != 0L)
						{
							if (num3 > 86)
							{
								num3 = 86;
							}
							jjCheckNAdd(88);
						}
						break;
					case 89:
						if (curChar == '5')
						{
							jjstateSet[jjnewStateCnt++] = 90;
						}
						break;
					case 90:
						if (curChar == '.')
						{
							jjCheckNAdd(91);
						}
						break;
					case 91:
						if ((0x1F000000000000L & num4) != 0L)
						{
							if (num3 > 87)
							{
								num3 = 87;
							}
							jjCheckNAdd(91);
						}
						break;
					case 92:
						if (curChar == '6')
						{
							jjstateSet[jjnewStateCnt++] = 93;
						}
						break;
					case 93:
						if (curChar == '.')
						{
							jjCheckNAdd(94);
						}
						break;
					case 94:
						if ((0x3F000000000000L & num4) != 0L)
						{
							if (num3 > 88)
							{
								num3 = 88;
							}
							jjCheckNAdd(94);
						}
						break;
					case 95:
						if (curChar == '7')
						{
							jjstateSet[jjnewStateCnt++] = 96;
						}
						break;
					case 96:
						if (curChar == '.')
						{
							jjCheckNAdd(97);
						}
						break;
					case 97:
						if ((0x7F000000000000L & num4) != 0L)
						{
							if (num3 > 89)
							{
								num3 = 89;
							}
							jjCheckNAdd(97);
						}
						break;
					case 98:
						if (curChar == '8')
						{
							jjstateSet[jjnewStateCnt++] = 99;
						}
						break;
					case 99:
						if (curChar == '.')
						{
							jjCheckNAdd(100);
						}
						break;
					case 100:
						if ((0xFF000000000000L & num4) != 0L)
						{
							if (num3 > 90)
							{
								num3 = 90;
							}
							jjCheckNAdd(100);
						}
						break;
					case 101:
						if (curChar == '9')
						{
							jjstateSet[jjnewStateCnt++] = 102;
						}
						break;
					case 102:
						if (curChar == '.')
						{
							jjCheckNAdd(103);
						}
						break;
					case 103:
						if ((0x1FF000000000000L & num4) != 0L)
						{
							if (num3 > 91)
							{
								num3 = 91;
							}
							jjCheckNAdd(103);
						}
						break;
					case 104:
						if (curChar == '0')
						{
							jjstateSet[jjnewStateCnt++] = 105;
						}
						break;
					case 105:
						if (curChar == '.')
						{
							jjCheckNAdd(106);
						}
						break;
					case 106:
						if ((0x3FF000000000000L & num4) != 0L)
						{
							if (num3 > 92)
							{
								num3 = 92;
							}
							jjCheckNAdd(106);
						}
						break;
					case 107:
					case 213:
						if (curChar == '1')
						{
							jjCheckNAdd(104);
						}
						break;
					case 108:
						if (curChar == '1')
						{
							jjstateSet[jjnewStateCnt++] = 109;
						}
						break;
					case 109:
						if (curChar == '.')
						{
							jjCheckNAdd(110);
						}
						break;
					case 110:
						if ((0x3FF000000000000L & num4) != 0L)
						{
							if (num3 > 93)
							{
								num3 = 93;
							}
							jjCheckNAdd(110);
						}
						break;
					case 111:
					case 214:
						if (curChar == '1')
						{
							jjCheckNAdd(108);
						}
						break;
					case 112:
						if (curChar == '2')
						{
							jjstateSet[jjnewStateCnt++] = 113;
						}
						break;
					case 113:
						if (curChar == '.')
						{
							jjCheckNAdd(114);
						}
						break;
					case 114:
						if ((0x3FF000000000000L & num4) != 0L)
						{
							if (num3 > 94)
							{
								num3 = 94;
							}
							jjCheckNAdd(114);
						}
						break;
					case 115:
					case 215:
						if (curChar == '1')
						{
							jjCheckNAdd(112);
						}
						break;
					case 116:
						if (curChar == '3')
						{
							jjstateSet[jjnewStateCnt++] = 117;
						}
						break;
					case 117:
						if (curChar == '.')
						{
							jjCheckNAdd(118);
						}
						break;
					case 118:
						if ((0x3FF000000000000L & num4) != 0L)
						{
							if (num3 > 95)
							{
								num3 = 95;
							}
							jjCheckNAdd(118);
						}
						break;
					case 119:
					case 216:
						if (curChar == '1')
						{
							jjCheckNAdd(116);
						}
						break;
					case 120:
						if (curChar == '4')
						{
							jjstateSet[jjnewStateCnt++] = 121;
						}
						break;
					case 121:
						if (curChar == '.')
						{
							jjCheckNAdd(122);
						}
						break;
					case 122:
						if ((0x3FF000000000000L & num4) != 0L)
						{
							if (num3 > 96)
							{
								num3 = 96;
							}
							jjCheckNAdd(122);
						}
						break;
					case 123:
					case 217:
						if (curChar == '1')
						{
							jjCheckNAdd(120);
						}
						break;
					case 124:
						if (curChar == '5')
						{
							jjstateSet[jjnewStateCnt++] = 125;
						}
						break;
					case 125:
						if (curChar == '.')
						{
							jjCheckNAdd(126);
						}
						break;
					case 126:
						if ((0x3FF000000000000L & num4) != 0L)
						{
							if (num3 > 97)
							{
								num3 = 97;
							}
							jjCheckNAdd(126);
						}
						break;
					case 127:
					case 218:
						if (curChar == '1')
						{
							jjCheckNAdd(124);
						}
						break;
					case 128:
						if (curChar == '6')
						{
							jjstateSet[jjnewStateCnt++] = 129;
						}
						break;
					case 129:
						if (curChar == '.')
						{
							jjCheckNAdd(130);
						}
						break;
					case 130:
						if ((0x3FF000000000000L & num4) != 0L)
						{
							if (num3 > 98)
							{
								num3 = 98;
							}
							jjCheckNAdd(130);
						}
						break;
					case 131:
					case 219:
						if (curChar == '1')
						{
							jjCheckNAdd(128);
						}
						break;
					case 132:
						if (curChar == '7')
						{
							jjstateSet[jjnewStateCnt++] = 133;
						}
						break;
					case 133:
						if (curChar == '.')
						{
							jjCheckNAdd(134);
						}
						break;
					case 134:
						if ((0x3FF000000000000L & num4) != 0L)
						{
							if (num3 > 99)
							{
								num3 = 99;
							}
							jjCheckNAdd(134);
						}
						break;
					case 135:
					case 220:
						if (curChar == '1')
						{
							jjCheckNAdd(132);
						}
						break;
					case 136:
						if (curChar == '8')
						{
							jjstateSet[jjnewStateCnt++] = 137;
						}
						break;
					case 137:
						if (curChar == '.')
						{
							jjCheckNAdd(138);
						}
						break;
					case 138:
						if ((0x3FF000000000000L & num4) != 0L)
						{
							if (num3 > 100)
							{
								num3 = 100;
							}
							jjCheckNAdd(138);
						}
						break;
					case 139:
					case 221:
						if (curChar == '1')
						{
							jjCheckNAdd(136);
						}
						break;
					case 140:
						if (curChar == '9')
						{
							jjstateSet[jjnewStateCnt++] = 141;
						}
						break;
					case 141:
						if (curChar == '.')
						{
							jjCheckNAdd(142);
						}
						break;
					case 142:
						if ((0x3FF000000000000L & num4) != 0L)
						{
							if (num3 > 101)
							{
								num3 = 101;
							}
							jjCheckNAdd(142);
						}
						break;
					case 143:
					case 222:
						if (curChar == '1')
						{
							jjCheckNAdd(140);
						}
						break;
					case 144:
						if (curChar == '0')
						{
							jjstateSet[jjnewStateCnt++] = 145;
						}
						break;
					case 145:
						if (curChar == '.')
						{
							jjCheckNAdd(146);
						}
						break;
					case 146:
						if ((0x3FF000000000000L & num4) != 0L)
						{
							if (num3 > 102)
							{
								num3 = 102;
							}
							jjCheckNAdd(146);
						}
						break;
					case 147:
					case 223:
						if (curChar == '2')
						{
							jjCheckNAdd(144);
						}
						break;
					case 148:
						if (curChar == '1')
						{
							jjstateSet[jjnewStateCnt++] = 149;
						}
						break;
					case 149:
						if (curChar == '.')
						{
							jjCheckNAdd(150);
						}
						break;
					case 150:
						if ((0x3FF000000000000L & num4) != 0L)
						{
							if (num3 > 103)
							{
								num3 = 103;
							}
							jjCheckNAdd(150);
						}
						break;
					case 151:
					case 224:
						if (curChar == '2')
						{
							jjCheckNAdd(148);
						}
						break;
					case 152:
						if (curChar == '2')
						{
							jjstateSet[jjnewStateCnt++] = 153;
						}
						break;
					case 153:
						if (curChar == '.')
						{
							jjCheckNAdd(154);
						}
						break;
					case 154:
						if ((0x3FF000000000000L & num4) != 0L)
						{
							if (num3 > 104)
							{
								num3 = 104;
							}
							jjCheckNAdd(154);
						}
						break;
					case 155:
					case 225:
						if (curChar == '2')
						{
							jjCheckNAdd(152);
						}
						break;
					case 156:
						if (curChar == '3')
						{
							jjstateSet[jjnewStateCnt++] = 157;
						}
						break;
					case 157:
						if (curChar == '.')
						{
							jjCheckNAdd(158);
						}
						break;
					case 158:
						if ((0x3FF000000000000L & num4) != 0L)
						{
							if (num3 > 105)
							{
								num3 = 105;
							}
							jjCheckNAdd(158);
						}
						break;
					case 159:
					case 226:
						if (curChar == '2')
						{
							jjCheckNAdd(156);
						}
						break;
					case 160:
						if (curChar == '4')
						{
							jjstateSet[jjnewStateCnt++] = 161;
						}
						break;
					case 161:
						if (curChar == '.')
						{
							jjCheckNAdd(162);
						}
						break;
					case 162:
						if ((0x3FF000000000000L & num4) != 0L)
						{
							if (num3 > 106)
							{
								num3 = 106;
							}
							jjCheckNAdd(162);
						}
						break;
					case 163:
					case 227:
						if (curChar == '2')
						{
							jjCheckNAdd(160);
						}
						break;
					case 164:
						if (curChar == '5')
						{
							jjstateSet[jjnewStateCnt++] = 165;
						}
						break;
					case 165:
						if (curChar == '.')
						{
							jjCheckNAdd(166);
						}
						break;
					case 166:
						if ((0x3FF000000000000L & num4) != 0L)
						{
							if (num3 > 107)
							{
								num3 = 107;
							}
							jjCheckNAdd(166);
						}
						break;
					case 167:
					case 228:
						if (curChar == '2')
						{
							jjCheckNAdd(164);
						}
						break;
					case 168:
						if (curChar == '6')
						{
							jjstateSet[jjnewStateCnt++] = 169;
						}
						break;
					case 169:
						if (curChar == '.')
						{
							jjCheckNAdd(170);
						}
						break;
					case 170:
						if ((0x3FF000000000000L & num4) != 0L)
						{
							if (num3 > 108)
							{
								num3 = 108;
							}
							jjCheckNAdd(170);
						}
						break;
					case 171:
					case 229:
						if (curChar == '2')
						{
							jjCheckNAdd(168);
						}
						break;
					case 172:
						if (curChar == '7')
						{
							jjstateSet[jjnewStateCnt++] = 173;
						}
						break;
					case 173:
						if (curChar == '.')
						{
							jjCheckNAdd(174);
						}
						break;
					case 174:
						if ((0x3FF000000000000L & num4) != 0L)
						{
							if (num3 > 109)
							{
								num3 = 109;
							}
							jjCheckNAdd(174);
						}
						break;
					case 175:
					case 230:
						if (curChar == '2')
						{
							jjCheckNAdd(172);
						}
						break;
					case 176:
						if (curChar == '8')
						{
							jjstateSet[jjnewStateCnt++] = 177;
						}
						break;
					case 177:
						if (curChar == '.')
						{
							jjCheckNAdd(178);
						}
						break;
					case 178:
						if ((0x3FF000000000000L & num4) != 0L)
						{
							if (num3 > 110)
							{
								num3 = 110;
							}
							jjCheckNAdd(178);
						}
						break;
					case 179:
					case 231:
						if (curChar == '2')
						{
							jjCheckNAdd(176);
						}
						break;
					case 180:
						if (curChar == '9')
						{
							jjstateSet[jjnewStateCnt++] = 181;
						}
						break;
					case 181:
						if (curChar == '.')
						{
							jjCheckNAdd(182);
						}
						break;
					case 182:
						if ((0x3FF000000000000L & num4) != 0L)
						{
							if (num3 > 111)
							{
								num3 = 111;
							}
							jjCheckNAdd(182);
						}
						break;
					case 183:
					case 232:
						if (curChar == '2')
						{
							jjCheckNAdd(180);
						}
						break;
					case 184:
						if (curChar == '0')
						{
							jjstateSet[jjnewStateCnt++] = 185;
						}
						break;
					case 185:
						if (curChar == '.')
						{
							jjCheckNAdd(186);
						}
						break;
					case 186:
						if ((0x3FF000000000000L & num4) != 0L)
						{
							if (num3 > 112)
							{
								num3 = 112;
							}
							jjCheckNAdd(186);
						}
						break;
					case 187:
					case 233:
						if (curChar == '3')
						{
							jjCheckNAdd(184);
						}
						break;
					case 188:
						if (curChar == '1')
						{
							jjstateSet[jjnewStateCnt++] = 189;
						}
						break;
					case 189:
						if (curChar == '.')
						{
							jjCheckNAdd(190);
						}
						break;
					case 190:
						if ((0x3FF000000000000L & num4) != 0L)
						{
							if (num3 > 113)
							{
								num3 = 113;
							}
							jjCheckNAdd(190);
						}
						break;
					case 191:
					case 234:
						if (curChar == '3')
						{
							jjCheckNAdd(188);
						}
						break;
					case 192:
						if (curChar == '2')
						{
							jjstateSet[jjnewStateCnt++] = 193;
						}
						break;
					case 193:
						if (curChar == '.')
						{
							jjCheckNAdd(194);
						}
						break;
					case 194:
						if ((0x3FF000000000000L & num4) != 0L)
						{
							if (num3 > 114)
							{
								num3 = 114;
							}
							jjCheckNAdd(194);
						}
						break;
					case 195:
					case 235:
						if (curChar == '3')
						{
							jjCheckNAdd(192);
						}
						break;
					case 196:
						if (curChar == '3')
						{
							jjstateSet[jjnewStateCnt++] = 197;
						}
						break;
					case 197:
						if (curChar == '.')
						{
							jjCheckNAdd(198);
						}
						break;
					case 198:
						if ((0x3FF000000000000L & num4) != 0L)
						{
							if (num3 > 115)
							{
								num3 = 115;
							}
							jjCheckNAdd(198);
						}
						break;
					case 199:
					case 236:
						if (curChar == '3')
						{
							jjCheckNAdd(196);
						}
						break;
					case 200:
						if (curChar == '4')
						{
							jjstateSet[jjnewStateCnt++] = 201;
						}
						break;
					case 201:
						if (curChar == '.')
						{
							jjCheckNAdd(202);
						}
						break;
					case 202:
						if ((0x3FF000000000000L & num4) != 0L)
						{
							if (num3 > 116)
							{
								num3 = 116;
							}
							jjCheckNAdd(202);
						}
						break;
					case 203:
					case 237:
						if (curChar == '3')
						{
							jjCheckNAdd(200);
						}
						break;
					case 204:
						if (curChar == '5')
						{
							jjstateSet[jjnewStateCnt++] = 205;
						}
						break;
					case 205:
						if (curChar == '.')
						{
							jjCheckNAdd(206);
						}
						break;
					case 206:
						if ((0x3FF000000000000L & num4) != 0L)
						{
							if (num3 > 117)
							{
								num3 = 117;
							}
							jjCheckNAdd(206);
						}
						break;
					case 207:
					case 238:
						if (curChar == '3')
						{
							jjCheckNAdd(204);
						}
						break;
					case 208:
						if (curChar == '6')
						{
							jjstateSet[jjnewStateCnt++] = 209;
						}
						break;
					case 209:
						if (curChar == '.')
						{
							jjCheckNAdd(210);
						}
						break;
					case 210:
						if ((0x3FF000000000000L & num4) != 0L)
						{
							if (num3 > 118)
							{
								num3 = 118;
							}
							jjCheckNAdd(210);
						}
						break;
					case 211:
					case 239:
						if (curChar == '3')
						{
							jjCheckNAdd(208);
						}
						break;
					case 240:
						if ((0x3FF000000000000L & num4) != 0L)
						{
							if (num3 > 82)
							{
								num3 = 82;
							}
							jjCheckNAddStates(0, 7);
						}
						break;
					case 241:
						if ((0x3FF000000000000L & num4) != 0L)
						{
							jjCheckNAddTwoStates(241, 19);
						}
						break;
					case 242:
						if ((0x3FF000000000000L & num4) != 0L)
						{
							if (num3 > 82)
							{
								num3 = 82;
							}
							jjCheckNAddTwoStates(242, 21);
						}
						break;
					case 243:
						if ((0x3FF000000000000L & num4) != 0L)
						{
							jjCheckNAddTwoStates(243, 244);
						}
						break;
					case 245:
						if ((0x3FF000000000000L & num4) != 0L)
						{
							jjCheckNAddTwoStates(245, 246);
						}
						break;
					case 247:
						if ((0x3FF000000000000L & num4) != 0L)
						{
							if (num3 > 122)
							{
								num3 = 122;
							}
							jjstateSet[jjnewStateCnt++] = 247;
						}
						break;
					}
				}
				while (num2 != num);
			}
			else if (curChar < '\u0080')
			{
				ulong num5 = (ulong)(1L << (curChar & 0x3F));
				do
				{
					switch (jjstateSet[--num2])
					{
					case 66:
						if (curChar == '\\')
						{
							jjstateSet[jjnewStateCnt++] = 74;
						}
						else if (curChar == '|')
						{
							jjstateSet[jjnewStateCnt++] = 72;
						}
						if (curChar == '|' && num3 > 76)
						{
							num3 = 76;
						}
						break;
					case 0:
						if ((0x7FFFFFE87FFFFFEL & num5) != 0L)
						{
							if (num3 > 123)
							{
								num3 = 123;
							}
							jjCheckNAddTwoStates(34, 36);
						}
						else if ((0x110000001L & num5) != 0L)
						{
							if (num3 > 79)
							{
								num3 = 79;
							}
						}
						else if (curChar == '~')
						{
							jjAddStates(18, 23);
						}
						else if (curChar == '[')
						{
							jjAddStates(24, 25);
						}
						else if (curChar == '|')
						{
							jjstateSet[jjnewStateCnt++] = 9;
						}
						if ((0x10000000100L & num5) != 0L)
						{
							jjstateSet[jjnewStateCnt++] = 31;
						}
						else if ((0x800000008000L & num5) != 0L)
						{
							jjstateSet[jjnewStateCnt++] = 28;
						}
						else if ((0x400000004L & num5) != 0L)
						{
							jjstateSet[jjnewStateCnt++] = 25;
						}
						else if (curChar == '@')
						{
							jjAddStates(26, 30);
						}
						else if (curChar == 'd')
						{
							jjAddStates(31, 32);
						}
						else if (curChar == '\\')
						{
							jjstateSet[jjnewStateCnt++] = 11;
						}
						else if (curChar == '|')
						{
							if (num3 > 66)
							{
								num3 = 66;
							}
						}
						else if (curChar == '~')
						{
							jjstateSet[jjnewStateCnt++] = 5;
						}
						if (curChar == 'B')
						{
							jjCheckNAddStates(33, 68);
						}
						else if (curChar == 'b')
						{
							jjCheckNAddStates(69, 104);
						}
						break;
					case 53:
						if (curChar == '|')
						{
							if (num3 > 77)
							{
								num3 = 77;
							}
						}
						else if (curChar == '^' && num3 > 77)
						{
							num3 = 77;
						}
						break;
					case 7:
						if (curChar == '~')
						{
							jjstateSet[jjnewStateCnt++] = 5;
						}
						break;
					case 8:
					case 9:
						if (curChar == '|' && num3 > 66)
						{
							num3 = 66;
						}
						break;
					case 10:
						if (curChar == '|')
						{
							jjstateSet[jjnewStateCnt++] = 9;
						}
						break;
					case 12:
						if (curChar == '\\')
						{
							jjstateSet[jjnewStateCnt++] = 11;
						}
						break;
					case 16:
						if (curChar == '\\' && num3 > 67)
						{
							num3 = 67;
						}
						break;
					case 18:
						if ((0x110000001L & num5) != 0L && num3 > 79)
						{
							num3 = 79;
						}
						break;
					case 21:
						if ((0x2000000020L & num5) != 0L)
						{
							jjAddStates(105, 106);
						}
						break;
					case 24:
						if ((0x400000004L & num5) != 0L)
						{
							jjstateSet[jjnewStateCnt++] = 25;
						}
						break;
					case 27:
						if ((0x800000008000L & num5) != 0L)
						{
							jjstateSet[jjnewStateCnt++] = 28;
						}
						break;
					case 30:
						if ((0x10000000100L & num5) != 0L)
						{
							jjstateSet[jjnewStateCnt++] = 31;
						}
						break;
					case 32:
						if ((0x7E0000007EL & num5) != 0L)
						{
							if (num3 > 121)
							{
								num3 = 121;
							}
							jjstateSet[jjnewStateCnt++] = 32;
						}
						break;
					case 33:
						if ((0x7FFFFFE87FFFFFEL & num5) != 0L)
						{
							if (num3 > 123)
							{
								num3 = 123;
							}
							jjCheckNAddTwoStates(34, 36);
						}
						break;
					case 35:
						if ((0x7FFFFFE87FFFFFEL & num5) != 0L)
						{
							if (num3 > 123)
							{
								num3 = 123;
							}
							jjCheckNAddTwoStates(34, 35);
						}
						break;
					case 36:
						if ((0x7FFFFFE87FFFFFEL & num5) != 0L)
						{
							if (num3 > 123)
							{
								num3 = 123;
							}
							jjCheckNAddStates(107, 109);
						}
						break;
					case 45:
						if (curChar == 'd')
						{
							jjAddStates(31, 32);
						}
						break;
					case 47:
						if (curChar == 'r')
						{
							jjstateSet[jjnewStateCnt++] = 46;
						}
						break;
					case 48:
						if (curChar == 'e')
						{
							jjstateSet[jjnewStateCnt++] = 47;
						}
						break;
					case 50:
						if (curChar == 'r')
						{
							jjstateSet[jjnewStateCnt++] = 49;
						}
						break;
					case 51:
						if (curChar == 'e')
						{
							jjstateSet[jjnewStateCnt++] = 50;
						}
						break;
					case 52:
						if (curChar == '@')
						{
							jjAddStates(26, 30);
						}
						break;
					case 54:
						if (curChar == '^')
						{
							num3 = 77;
						}
						break;
					case 55:
						if (curChar == '|' && num3 > 77)
						{
							num3 = 77;
						}
						break;
					case 60:
						if (curChar == '[')
						{
							jjAddStates(24, 25);
						}
						break;
					case 61:
						if (curChar == ']')
						{
							num3 = 60;
						}
						break;
					case 65:
						if (curChar == '~')
						{
							jjAddStates(18, 23);
						}
						break;
					case 69:
						if (curChar == '\\' && num3 > 74)
						{
							num3 = 74;
						}
						break;
					case 71:
					case 72:
						if (curChar == '|' && num3 > 76)
						{
							num3 = 76;
						}
						break;
					case 73:
						if (curChar == '|')
						{
							jjstateSet[jjnewStateCnt++] = 72;
						}
						break;
					case 75:
						if (curChar == '\\')
						{
							jjstateSet[jjnewStateCnt++] = 74;
						}
						break;
					case 76:
						if (curChar == 'b')
						{
							jjCheckNAddStates(69, 104);
						}
						break;
					case 110:
						if ((0x200000002L & num5) != 0L)
						{
							if (num3 > 93)
							{
								num3 = 93;
							}
							jjstateSet[jjnewStateCnt++] = 110;
						}
						break;
					case 114:
						if ((0x600000006L & num5) != 0L)
						{
							if (num3 > 94)
							{
								num3 = 94;
							}
							jjstateSet[jjnewStateCnt++] = 114;
						}
						break;
					case 118:
						if ((0xE0000000EL & num5) != 0L)
						{
							if (num3 > 95)
							{
								num3 = 95;
							}
							jjstateSet[jjnewStateCnt++] = 118;
						}
						break;
					case 122:
						if ((0x1E0000001EL & num5) != 0L)
						{
							if (num3 > 96)
							{
								num3 = 96;
							}
							jjstateSet[jjnewStateCnt++] = 122;
						}
						break;
					case 126:
						if ((0x3E0000003EL & num5) != 0L)
						{
							if (num3 > 97)
							{
								num3 = 97;
							}
							jjstateSet[jjnewStateCnt++] = 126;
						}
						break;
					case 130:
						if ((0x7E0000007EL & num5) != 0L)
						{
							if (num3 > 98)
							{
								num3 = 98;
							}
							jjstateSet[jjnewStateCnt++] = 130;
						}
						break;
					case 134:
						if ((0xFE000000FEL & num5) != 0L)
						{
							if (num3 > 99)
							{
								num3 = 99;
							}
							jjstateSet[jjnewStateCnt++] = 134;
						}
						break;
					case 138:
						if ((0x1FE000001FEL & num5) != 0L)
						{
							if (num3 > 100)
							{
								num3 = 100;
							}
							jjstateSet[jjnewStateCnt++] = 138;
						}
						break;
					case 142:
						if ((0x3FE000003FEL & num5) != 0L)
						{
							if (num3 > 101)
							{
								num3 = 101;
							}
							jjstateSet[jjnewStateCnt++] = 142;
						}
						break;
					case 146:
						if ((0x7FE000007FEL & num5) != 0L)
						{
							if (num3 > 102)
							{
								num3 = 102;
							}
							jjstateSet[jjnewStateCnt++] = 146;
						}
						break;
					case 150:
						if ((0xFFE00000FFEL & num5) != 0L)
						{
							if (num3 > 103)
							{
								num3 = 103;
							}
							jjstateSet[jjnewStateCnt++] = 150;
						}
						break;
					case 154:
						if ((0x1FFE00001FFEL & num5) != 0L)
						{
							if (num3 > 104)
							{
								num3 = 104;
							}
							jjstateSet[jjnewStateCnt++] = 154;
						}
						break;
					case 158:
						if ((0x3FFE00003FFEL & num5) != 0L)
						{
							if (num3 > 105)
							{
								num3 = 105;
							}
							jjstateSet[jjnewStateCnt++] = 158;
						}
						break;
					case 162:
						if ((0x7FFE00007FFEL & num5) != 0L)
						{
							if (num3 > 106)
							{
								num3 = 106;
							}
							jjstateSet[jjnewStateCnt++] = 162;
						}
						break;
					case 166:
						if ((0xFFFE0000FFFEL & num5) != 0L)
						{
							if (num3 > 107)
							{
								num3 = 107;
							}
							jjstateSet[jjnewStateCnt++] = 166;
						}
						break;
					case 170:
						if ((0x1FFFE0001FFFEL & num5) != 0L)
						{
							if (num3 > 108)
							{
								num3 = 108;
							}
							jjstateSet[jjnewStateCnt++] = 170;
						}
						break;
					case 174:
						if ((0x3FFFE0003FFFEL & num5) != 0L)
						{
							if (num3 > 109)
							{
								num3 = 109;
							}
							jjstateSet[jjnewStateCnt++] = 174;
						}
						break;
					case 178:
						if ((0x7FFFE0007FFFEL & num5) != 0L)
						{
							if (num3 > 110)
							{
								num3 = 110;
							}
							jjstateSet[jjnewStateCnt++] = 178;
						}
						break;
					case 182:
						if ((0xFFFFE000FFFFEL & num5) != 0L)
						{
							if (num3 > 111)
							{
								num3 = 111;
							}
							jjstateSet[jjnewStateCnt++] = 182;
						}
						break;
					case 186:
						if ((0x1FFFFE001FFFFEL & num5) != 0L)
						{
							if (num3 > 112)
							{
								num3 = 112;
							}
							jjstateSet[jjnewStateCnt++] = 186;
						}
						break;
					case 190:
						if ((0x3FFFFE003FFFFEL & num5) != 0L)
						{
							if (num3 > 113)
							{
								num3 = 113;
							}
							jjstateSet[jjnewStateCnt++] = 190;
						}
						break;
					case 194:
						if ((0x7FFFFE007FFFFEL & num5) != 0L)
						{
							if (num3 > 114)
							{
								num3 = 114;
							}
							jjstateSet[jjnewStateCnt++] = 194;
						}
						break;
					case 198:
						if ((0xFFFFFE00FFFFFEL & num5) != 0L)
						{
							if (num3 > 115)
							{
								num3 = 115;
							}
							jjstateSet[jjnewStateCnt++] = 198;
						}
						break;
					case 202:
						if ((0x1FFFFFE01FFFFFEL & num5) != 0L)
						{
							if (num3 > 116)
							{
								num3 = 116;
							}
							jjstateSet[jjnewStateCnt++] = 202;
						}
						break;
					case 206:
						if ((0x3FFFFFE03FFFFFEL & num5) != 0L)
						{
							if (num3 > 117)
							{
								num3 = 117;
							}
							jjstateSet[jjnewStateCnt++] = 206;
						}
						break;
					case 210:
						if ((0x7FFFFFE07FFFFFEL & num5) != 0L)
						{
							if (num3 > 118)
							{
								num3 = 118;
							}
							jjstateSet[jjnewStateCnt++] = 210;
						}
						break;
					case 212:
						if (curChar == 'B')
						{
							jjCheckNAddStates(33, 68);
						}
						break;
					case 244:
						if (curChar == '_')
						{
							jjstateSet[jjnewStateCnt++] = 245;
						}
						break;
					case 246:
						if (curChar == '_')
						{
							jjstateSet[jjnewStateCnt++] = 247;
						}
						break;
					}
				}
				while (num2 != num);
			}
			else
			{
				_ = curChar;
				_ = curChar;
				do
				{
					_ = jjstateSet[--num2];
				}
				while (num2 != num);
			}
			if (num3 != int.MaxValue)
			{
				jjmatchedKind = num3;
				jjmatchedPos = curPos;
				num3 = int.MaxValue;
			}
			curPos++;
			if ((num2 = jjnewStateCnt) == (num = 248 - (jjnewStateCnt = num)))
			{
				break;
			}
			try
			{
				curChar = input_stream.readChar();
			}
			catch (IOException)
			{
				return curPos;
			}
		}
		return curPos;
	}

	public SyntaxCheckerTokenManager(SimpleCharStream stream)
	{
		if (SimpleCharStream.staticFlag)
		{
			throw new Exception("ERROR: Cannot use a static CharStream class with a non-static lexical analyzer.");
		}
		input_stream = stream;
	}

	public SyntaxCheckerTokenManager(SimpleCharStream stream, int lexState)
		: this(stream)
	{
		SwitchTo(lexState);
	}

	public void ReInit(SimpleCharStream stream)
	{
		jjmatchedPos = (jjnewStateCnt = 0);
		curLexState = defaultLexState;
		input_stream = stream;
		ReInitRounds();
	}

	private void ReInitRounds()
	{
		jjround = 2147483649L;
		int num = 248;
		while (num-- > 0)
		{
			jjrounds[num] = 2147483648L;
		}
	}

	public void ReInit(SimpleCharStream stream, int lexState)
	{
		ReInit(stream);
		SwitchTo(lexState);
	}

	public void SwitchTo(int lexState)
	{
		if (lexState >= 1 || lexState < 0)
		{
			throw new TokenMgrError("Error: Ignoring invalid lexical state : " + lexState + ". State unchanged.", TokenMgrError.INVALID_LEXICAL_STATE);
		}
		curLexState = lexState;
	}

	protected Token jjFillToken()
	{
		string text = jjstrLiteralImages[jjmatchedKind];
		string img = ((text == null) ? input_stream.GetImage() : text);
		int beginLine = input_stream.getBeginLine();
		int beginColumn = input_stream.getBeginColumn();
		int endLine = input_stream.getEndLine();
		int endColumn = input_stream.getEndColumn();
		Token token = Token.newToken(jjmatchedKind, img);
		token.beginLine = beginLine;
		token.beginColumn = beginColumn;
		token.endLine = endLine;
		token.endColumn = endColumn;
		return token;
	}

	public Token getNextToken()
	{
		int num = 0;
		while (true)
		{
			try
			{
				curChar = input_stream.BeginToken();
			}
			catch (IOException)
			{
				jjmatchedKind = 0;
				return jjFillToken();
			}
			try
			{
				input_stream.backup(0);
				while (curChar <= ' ' && (0x100002600L & (1L << (int)curChar)) != 0L)
				{
					curChar = input_stream.BeginToken();
				}
			}
			catch (IOException)
			{
				continue;
			}
			jjmatchedKind = int.MaxValue;
			jjmatchedPos = 0;
			num = jjMoveStringLiteralDfa0_0();
			if (jjmatchedPos == 0 && jjmatchedKind > 128)
			{
				jjmatchedKind = 128;
			}
			if (jjmatchedKind == int.MaxValue)
			{
				break;
			}
			if (jjmatchedPos + 1 < num)
			{
				input_stream.backup(num - jjmatchedPos - 1);
			}
			if ((jjtoToken[jjmatchedKind >> 6] & (ulong)(1L << jjmatchedKind)) != 0L)
			{
				return jjFillToken();
			}
		}
		int num2 = input_stream.getEndLine();
		int num3 = input_stream.getEndColumn();
		string errorAfter = null;
		bool flag = false;
		try
		{
			input_stream.readChar();
			input_stream.backup(1);
		}
		catch (IOException)
		{
			flag = true;
			errorAfter = ((num <= 1) ? "" : input_stream.GetImage());
			if (curChar == '\n' || curChar == '\r')
			{
				num2++;
				num3 = 0;
			}
			else
			{
				num3++;
			}
		}
		if (!flag)
		{
			input_stream.backup(1);
			errorAfter = ((num <= 1) ? "" : input_stream.GetImage());
		}
		throw new TokenMgrError(flag, curLexState, num2, num3, errorAfter, curChar, TokenMgrError.LEXICAL_ERROR);
	}

	static SyntaxCheckerTokenManager()
	{
		string[] array = new string[129];
		array[0] = "";
		array[46] = "(";
		array[47] = ")";
		array[48] = "+";
		array[49] = "-";
		array[50] = "*";
		array[51] = "/";
		array[52] = "^";
		array[53] = "^^";
		array[54] = "#";
		array[55] = "!";
		array[56] = "%";
		array[57] = ",";
		array[58] = ";";
		array[62] = "<";
		array[63] = "<=";
		array[64] = ">";
		array[65] = ">=";
		array[68] = "~";
		array[69] = "@~";
		array[70] = "-->";
		array[71] = "<--";
		array[72] = "-/>";
		array[73] = "</-";
		array[75] = "<->";
		array[78] = "(+)";
		array[125] = "[";
		array[126] = "]";
		jjstrLiteralImages = array;
		lexStateNames = new string[1] { "DEFAULT" };
		jjtoToken = new ulong[3] { 18446673704965373953uL, 18446744073709355007uL, 1uL };
		jjtoSkip = new long[3] { 30L, 0L, 0L };
	}
}
