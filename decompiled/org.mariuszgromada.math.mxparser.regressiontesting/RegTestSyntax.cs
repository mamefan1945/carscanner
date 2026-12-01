using System;

namespace org.mariuszgromada.math.mxparser.regressiontesting;

[CLSCompliant(true)]
public class RegTestSyntax
{
	private static Expression[] exp;

	private static bool runTest(int testId)
	{
		mXparser.consolePrint("[" + testId + "] ");
		bool flag = false;
		string text = "";
		Argument argument = new Argument("x");
		switch (testId)
		{
		case 0:
		{
			mXparser.consolePrint("" + " ...... ");
			Expression expression = new Expression("", argument);
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " --> ");
			break;
		}
		case 1:
		{
			mXparser.consolePrint("1++" + " ...... ");
			Expression expression = new Expression("1++");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " --> ");
			break;
		}
		case 2:
		{
			mXparser.consolePrint("1+1-" + " ...... ");
			Expression expression = new Expression("1+1-");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " --> ");
			break;
		}
		case 3:
		{
			mXparser.consolePrint("+-1" + " ...... ");
			Expression expression = new Expression("+-1");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " --> ");
			break;
		}
		case 4:
		{
			mXparser.consolePrint("1-(2))" + " ...... ");
			Expression expression = new Expression("1-(2))");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " --> ");
			break;
		}
		case 5:
		{
			mXparser.consolePrint("1id" + " ...... ");
			Expression expression = new Expression("1id");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " --> ");
			break;
		}
		case 6:
		{
			mXparser.consolePrint("(1,2,3)" + " ...... ");
			Expression expression = new Expression("(1,2,3)");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " --> ");
			break;
		}
		case 7:
		{
			mXparser.consolePrint("f(1,2,3)" + " ...... ");
			Expression expression = new Expression("f(1,2,3)");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " --> ");
			break;
		}
		case 8:
		{
			mXparser.consolePrint("sin" + " ...... ");
			Expression expression = new Expression("sin");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " --> ");
			break;
		}
		case 9:
		{
			mXparser.consolePrint("sin()" + " ...... ");
			Expression expression = new Expression("sin()");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " --> ");
			break;
		}
		case 10:
		{
			mXparser.consolePrint("cos(1,2)" + " ...... ");
			Expression expression = new Expression("cos(1,2)");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " --> ");
			break;
		}
		case 11:
		{
			mXparser.consolePrint("log" + " ...... ");
			Expression expression = new Expression("log");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " --> ");
			break;
		}
		case 12:
		{
			mXparser.consolePrint("log()" + " ...... ");
			Expression expression = new Expression("log()");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " --> ");
			break;
		}
		case 13:
		{
			mXparser.consolePrint("log(1)" + " ...... ");
			Expression expression = new Expression("log(1)");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " --> ");
			break;
		}
		case 14:
		{
			mXparser.consolePrint("log(1,2,3)" + " ...... ");
			Expression expression = new Expression("log(1,2,3)");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " --> ");
			break;
		}
		case 15:
		{
			mXparser.consolePrint("if" + " ...... ");
			Expression expression = new Expression("if");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " --> ");
			break;
		}
		case 16:
		{
			mXparser.consolePrint("if()" + " ...... ");
			Expression expression = new Expression("if()");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " --> ");
			break;
		}
		case 17:
		{
			mXparser.consolePrint("if(1)" + " ...... ");
			Expression expression = new Expression("if(1)");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " --> ");
			break;
		}
		case 18:
		{
			mXparser.consolePrint("if(1,2)" + " ...... ");
			Expression expression = new Expression("if(1,2)");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " --> ");
			break;
		}
		case 19:
		{
			mXparser.consolePrint("if(1,2,3,4)" + " ...... ");
			Expression expression = new Expression("if(1,2,3,4)");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " --> ");
			break;
		}
		case 20:
		{
			mXparser.consolePrint("pi()" + " ...... ");
			Expression expression = new Expression("pi()");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " --> ");
			break;
		}
		case 21:
		{
			mXparser.consolePrint("pi(1)" + " ...... ");
			Expression expression = new Expression("pi(1)");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " --> ");
			break;
		}
		case 22:
		{
			mXparser.consolePrint("[K*]()" + " ...... ");
			Expression expression = new Expression("[K*]()");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " --> ");
			break;
		}
		case 23:
		{
			mXparser.consolePrint("[K*](12)" + " ...... ");
			Expression expression = new Expression("[K*](12)");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " --> ");
			break;
		}
		case 24:
		{
			mXparser.consolePrint("min" + " ...... ");
			Expression expression = new Expression("min");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " --> ");
			break;
		}
		case 25:
		{
			mXparser.consolePrint("min()" + " ...... ");
			Expression expression = new Expression("min()");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " --> ");
			break;
		}
		case 26:
		{
			mXparser.consolePrint("max" + " ...... ");
			Expression expression = new Expression("max");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " --> ");
			break;
		}
		case 27:
		{
			mXparser.consolePrint("max()" + " ...... ");
			Expression expression = new Expression("max()");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " --> ");
			break;
		}
		case 28:
		{
			mXparser.consolePrint("iff" + " ...... ");
			Expression expression = new Expression("iff");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " --> ");
			break;
		}
		case 29:
		{
			mXparser.consolePrint("iff()" + " ...... ");
			Expression expression = new Expression("iff()");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " --> ");
			break;
		}
		case 30:
		{
			mXparser.consolePrint("iff(1)" + " ...... ");
			Expression expression = new Expression("iff(1)");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " --> ");
			break;
		}
		case 31:
		{
			mXparser.consolePrint("iff(1,2,3)" + " ...... ");
			Expression expression = new Expression("iff(1,2,3)");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " --> ");
			break;
		}
		case 32:
		{
			mXparser.consolePrint("iff(1,2,3,4,5)" + " ...... ");
			Expression expression = new Expression("iff(1,2,3,4,5)");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " --> ");
			break;
		}
		case 33:
		{
			mXparser.consolePrint("sum" + " ...... ");
			Expression expression = new Expression("sum");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " --> ");
			break;
		}
		case 34:
		{
			mXparser.consolePrint("sum()" + " ...... ");
			Expression expression = new Expression("sum()");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " --> ");
			break;
		}
		case 35:
		{
			mXparser.consolePrint("sum(1)" + " ...... ");
			Expression expression = new Expression("sum(1)");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " --> ");
			break;
		}
		case 36:
		{
			mXparser.consolePrint("sum(1,2)" + " ...... ");
			Expression expression = new Expression("sum(1,2)");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " --> ");
			break;
		}
		case 37:
		{
			mXparser.consolePrint("sum(1,2,3)" + " ...... ");
			Expression expression = new Expression("sum(1,2,3)");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " --> ");
			break;
		}
		case 38:
		{
			mXparser.consolePrint("sum(1,2,3,4,5,6)" + " ...... ");
			Expression expression = new Expression("sum(1,2,3,4,5,6)");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " --> ");
			break;
		}
		case 39:
		{
			mXparser.consolePrint("prod()" + " ...... ");
			Expression expression = new Expression("prod()");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " --> ");
			break;
		}
		case 40:
		{
			mXparser.consolePrint("prod(1)" + " ...... ");
			Expression expression = new Expression("prod(1)");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " --> ");
			break;
		}
		case 41:
		{
			mXparser.consolePrint("prod(1,2)" + " ...... ");
			Expression expression = new Expression("prod(1,2)");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " --> ");
			break;
		}
		case 42:
		{
			mXparser.consolePrint("prod(1,2,3)" + " ...... ");
			Expression expression = new Expression("prod(1,2,3)");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " --> ");
			break;
		}
		case 43:
		{
			mXparser.consolePrint("prod(1,2,3,4,5,6)" + " ...... ");
			Expression expression = new Expression("prod(1,2,3,4,5,6)");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " --> ");
			break;
		}
		case 44:
		{
			mXparser.consolePrint("sum(1,2,3,4)" + " ...... ");
			Expression expression = new Expression("sum(1,2,3,4)");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " --> ");
			break;
		}
		case 45:
		{
			mXparser.consolePrint("sum(a*b,2,3,4)" + " ...... ");
			Expression expression = new Expression("sum(a*b,2,3,4)");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " --> ");
			break;
		}
		case 46:
		{
			mXparser.consolePrint("sum(i,1,a,4)" + " ...... ");
			Expression expression = new Expression("sum(i,1,a,4)");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " --> ");
			break;
		}
		case 47:
		{
			mXparser.consolePrint("prod(1,2,3,4)" + " ...... ");
			Expression expression = new Expression("prod(1,2,3,4)");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " --> ");
			break;
		}
		case 48:
		{
			mXparser.consolePrint("prod(a*b,2,3,4)" + " ...... ");
			Expression expression = new Expression("prod(a*b,2,3,4)");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " --> ");
			break;
		}
		case 49:
		{
			mXparser.consolePrint("prod(i,1,a,4)" + " ...... ");
			Expression expression = new Expression("prod(i,1,a,4)");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " --> ");
			break;
		}
		case 50:
		{
			mXparser.consolePrint("int" + " ...... ");
			Expression expression = new Expression("int");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " --> ");
			break;
		}
		case 51:
		{
			mXparser.consolePrint("int()" + " ...... ");
			Expression expression = new Expression("int()");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " --> ");
			break;
		}
		case 52:
		{
			mXparser.consolePrint("int(1)" + " ...... ");
			Expression expression = new Expression("int(1)");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " --> ");
			break;
		}
		case 53:
		{
			mXparser.consolePrint("int(1,2)" + " ...... ");
			Expression expression = new Expression("int(1,2)");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " --> ");
			break;
		}
		case 54:
		{
			mXparser.consolePrint("int(1,2,3)" + " ...... ");
			Expression expression = new Expression("int(1,2,3)");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " --> ");
			break;
		}
		case 55:
		{
			mXparser.consolePrint("int(1,2,3,4,5)" + " ...... ");
			Expression expression = new Expression("int(1,2,3,4,5)");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " --> ");
			break;
		}
		case 56:
		{
			argument = new Argument("x", 5.0);
			mXparser.consolePrint("int(,2,3,4)" + " ...... ");
			Expression expression = new Expression("int(,2,3,4)");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " --> ");
			break;
		}
		case 57:
		{
			mXparser.consolePrint("int(1,2,0,1)" + " ...... ");
			Expression expression = new Expression("int(1,2,0,1)");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " --> ");
			break;
		}
		case 58:
		{
			mXparser.consolePrint("der" + " ...... ");
			Expression expression = new Expression("der");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " --> ");
			break;
		}
		case 59:
		{
			mXparser.consolePrint("der()" + " ...... ");
			Expression expression = new Expression("der()");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " --> ");
			break;
		}
		case 60:
		{
			mXparser.consolePrint("der(1)" + " ...... ");
			Expression expression = new Expression("der(1)");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " --> ");
			break;
		}
		case 61:
		{
			mXparser.consolePrint("der(1,2,3)" + " ...... ");
			Expression expression = new Expression("der(1,2,3)");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " --> ");
			break;
		}
		case 62:
		{
			mXparser.consolePrint("der(1,2,3,4,5)" + " ...... ");
			Expression expression = new Expression("der(1,2,3,4,5)");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " --> ");
			break;
		}
		case 63:
		{
			mXparser.consolePrint("der(1,2)" + " ...... ");
			Expression expression = new Expression("der(1,2)");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " --> ");
			break;
		}
		case 64:
		{
			mXparser.consolePrint("der+" + " ...... ");
			Expression expression = new Expression("der+");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " --> ");
			break;
		}
		case 65:
		{
			mXparser.consolePrint("der+()" + " ...... ");
			Expression expression = new Expression("der+()");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " --> ");
			break;
		}
		case 66:
		{
			mXparser.consolePrint("der+(1)" + " ...... ");
			Expression expression = new Expression("der+(1)");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " --> ");
			break;
		}
		case 67:
		{
			mXparser.consolePrint("der+(1,2,3)" + " ...... ");
			Expression expression = new Expression("der+(1,2,3)");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " --> ");
			break;
		}
		case 68:
		{
			mXparser.consolePrint("der+(1,2,3,4,5)" + " ...... ");
			Expression expression = new Expression("der+(1,2,3,4,5)");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " --> ");
			break;
		}
		case 69:
		{
			mXparser.consolePrint("der+(1,2)" + " ...... ");
			Expression expression = new Expression("der+(1,2)");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " --> ");
			break;
		}
		case 70:
		{
			mXparser.consolePrint("der-" + " ...... ");
			Expression expression = new Expression("der-");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " --> ");
			break;
		}
		case 71:
		{
			mXparser.consolePrint("der-()" + " ...... ");
			Expression expression = new Expression("der-()");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " --> ");
			break;
		}
		case 72:
		{
			mXparser.consolePrint("der-(1)" + " ...... ");
			Expression expression = new Expression("der-(1)");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " --> ");
			break;
		}
		case 73:
		{
			mXparser.consolePrint("der-(1,2,3)" + " ...... ");
			Expression expression = new Expression("der-(1,2,3)");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " --> ");
			break;
		}
		case 74:
		{
			mXparser.consolePrint("der-(1,2,3,4,5)" + " ...... ");
			Expression expression = new Expression("der-(1,2,3,4,5)");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " --> ");
			break;
		}
		case 75:
		{
			mXparser.consolePrint("der-(1,2)" + " ...... ");
			Expression expression = new Expression("der-(1,2)");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " --> ");
			break;
		}
		case 76:
		{
			mXparser.consolePrint("diff" + " ...... ");
			Expression expression = new Expression("diff");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " --> ");
			break;
		}
		case 77:
		{
			mXparser.consolePrint("diff()" + " ...... ");
			Expression expression = new Expression("diff()");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " --> ");
			break;
		}
		case 78:
		{
			mXparser.consolePrint("diff(1)" + " ...... ");
			Expression expression = new Expression("diff(1)");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " --> ");
			break;
		}
		case 79:
		{
			mXparser.consolePrint("diff(1,2,3,4)" + " ...... ");
			Expression expression = new Expression("diff(1,2,3,4)");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " --> ");
			break;
		}
		case 80:
		{
			mXparser.consolePrint("diff(1,2)" + " ...... ");
			Expression expression = new Expression("diff(1,2)");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " --> ");
			break;
		}
		case 81:
		{
			mXparser.consolePrint("difb" + " ...... ");
			Expression expression = new Expression("difb");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " --> ");
			break;
		}
		case 82:
		{
			mXparser.consolePrint("difb()" + " ...... ");
			Expression expression = new Expression("difb()");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " --> ");
			break;
		}
		case 83:
		{
			mXparser.consolePrint("difb(1)" + " ...... ");
			Expression expression = new Expression("difb(1)");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " --> ");
			break;
		}
		case 84:
		{
			mXparser.consolePrint("difb(1,2,3,4)" + " ...... ");
			Expression expression = new Expression("difb(1,2,3,4)");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " --> ");
			break;
		}
		case 85:
		{
			mXparser.consolePrint("difb(1,2)" + " ...... ");
			Expression expression = new Expression("difb(1,2)");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " --> ");
			break;
		}
		case 86:
		{
			mXparser.consolePrint("f()=x+y" + " ...... ");
			Function function = new Function("f()=x+y");
			text = function.getErrorMessage();
			Expression expression = new Expression("f", function);
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (text.IndexOf("pattern not mathes") >= 0)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 87:
		{
			mXparser.consolePrint("f(1,x,y)=x+y" + " ...... ");
			Function function = new Function("f(1,x,y)=x+y");
			text = function.getErrorMessage();
			Expression expression = new Expression("f", function);
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (text.IndexOf("pattern not mathes") >= 0)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 88:
		{
			mXparser.consolePrint("f(1)=x+y" + " ...... ");
			Function function = new Function("f(1)=x+y");
			text = function.getErrorMessage();
			Expression expression = new Expression("f", function);
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (text.IndexOf("pattern not mathes") >= 0)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 89:
		{
			mXparser.consolePrint("f(x,)=x+y" + " ...... ");
			Function function = new Function("f(x,)=x+y");
			text = function.getErrorMessage();
			Expression expression = new Expression("f", function);
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (text.IndexOf("pattern not mathes") >= 0)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 90:
		{
			mXparser.consolePrint("f(x,  a, x, )=x+y" + " ...... ");
			Function function = new Function("f(x,  a, x, )=x+y");
			text = function.getErrorMessage();
			Expression expression = new Expression("f", function);
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (text.IndexOf("pattern not mathes") >= 0)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 91:
		{
			mXparser.consolePrint("  f   (x ,   y,    z   )  = x +  y  +z  " + " ...... ");
			Function function = new Function("  f   (x ,   y,    z   )  = x +  y  +z  ");
			text = function.getErrorMessage();
			Expression expression = new Expression("f(1,2,3)", function);
			exp[testId] = expression;
			bool flag4 = true;
			bool flag3 = expression.checkSyntax();
			if (text.IndexOf("pattern not mathes") == -1 && flag4 == flag3)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 92:
		{
			mXparser.consolePrint("x()=y+z" + " ...... ");
			argument = new Argument("x()=y+z");
			text = argument.getErrorMessage();
			Expression expression = new Expression("x", argument);
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (text.IndexOf("Invalid argument definition") >= 0)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 93:
		{
			mXparser.consolePrint("x(1,a,b)=a+b" + " ...... ");
			argument = new Argument("x(1,a,b)=a+b");
			text = argument.getErrorMessage();
			Expression expression = new Expression("x", argument);
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (text.IndexOf("Invalid argument definition") >= 0)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 94:
		{
			mXparser.consolePrint("x(1)=a+b" + " ...... ");
			argument = new Argument("x(1)=a+b");
			text = argument.getErrorMessage();
			Expression expression = new Expression("x", argument);
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (text.IndexOf("Invalid argument definition") >= 0)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 95:
		{
			mXparser.consolePrint("x(a,)=a+b" + " ...... ");
			argument = new Argument("x(a,)=a+b");
			text = argument.getErrorMessage();
			Expression expression = new Expression("x", argument);
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (text.IndexOf("Invalid argument definition") >= 0)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 96:
		{
			mXparser.consolePrint("x(a, b, c,)=a+c" + " ...... ");
			argument = new Argument("x(a, b, c,)=a+c");
			text = argument.getErrorMessage();
			Expression expression = new Expression("x", argument);
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (text.IndexOf("Invalid argument definition") >= 0)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 97:
		{
			mXparser.consolePrint("  x (  a, b   , c  ) = a+b+c" + " ...... ");
			argument = new Argument("  x (  a, b   , c  ) = a+b+c", new Argument("a = 1"), new Argument("b = 2"), new Argument("   c = 3"));
			text = argument.getErrorMessage();
			Expression expression = new Expression("x", argument);
			exp[testId] = expression;
			bool flag4 = true;
			bool flag3 = expression.checkSyntax();
			if (text.IndexOf("Invalid argument definition") == -1 && flag4 == flag3 && expression.calculate() == 6.0)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + expression.calculate() + " " + text);
			break;
		}
		case 98:
		{
			mXparser.consolePrint("x 5" + " ...... ");
			argument = new Argument("x 5");
			text = argument.getErrorMessage();
			Expression expression = new Expression("x", argument);
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (text.IndexOf("Invalid argument definition") >= 0)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 99:
		{
			mXparser.consolePrint("  x = 5 + 1 + 2" + " ...... ");
			argument = new Argument("  x = 5 + 1 + 2", new Argument("a = 1"), new Argument("b = 2"), new Argument("   c = 3"));
			text = argument.getErrorMessage();
			Expression expression = new Expression("x", argument);
			exp[testId] = expression;
			bool flag4 = true;
			bool flag3 = expression.checkSyntax();
			if (text.IndexOf("Invalid argument definition") == -1 && flag4 == flag3 && expression.calculate() == 8.0)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + expression.calculate() + " " + text);
			break;
		}
		case 100:
		{
			mXparser.consolePrint("f(n,m)=n*f(n-1)" + " ...... ");
			argument = new RecursiveArgument("f(n,m)=n*f(n-1)");
			text = argument.getErrorMessage();
			Expression expression = new Expression("x", argument);
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (text.IndexOf("Invalid argument definition") >= 0)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 101:
		{
			mXparser.consolePrint("RecursiveArgument name    1fa" + " ...... ");
			argument = new RecursiveArgument("1fa", "f(n-1)", "n");
			text = argument.getErrorMessage();
			Expression expression = new Expression("x(1)", argument);
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (text.IndexOf("Invalid argument name") >= 0)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 102:
		{
			mXparser.consolePrint("x()=y+z" + " ...... ");
			Constant constant = new Constant("x()=y+z");
			text = constant.getErrorMessage();
			Expression expression = new Expression("x", constant);
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (text.IndexOf("pattern not mathes") >= 0)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 103:
		{
			mXparser.consolePrint("x(1,a,b)=a+b" + " ...... ");
			Constant constant = new Constant("x(1,a,b)=a+b");
			text = constant.getErrorMessage();
			Expression expression = new Expression("x", constant);
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (text.IndexOf("pattern not mathes") >= 0)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 104:
		{
			mXparser.consolePrint("x(1)=a+b" + " ...... ");
			Constant constant = new Constant("x(1)=a+b");
			text = constant.getErrorMessage();
			Expression expression = new Expression("x", constant);
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (text.IndexOf("pattern not mathes") >= 0)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 105:
		{
			mXparser.consolePrint("x(a,)=a+b" + " ...... ");
			Constant constant = new Constant("x(a,)=a+b");
			text = constant.getErrorMessage();
			Expression expression = new Expression("x", constant);
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (text.IndexOf("pattern not mathes") >= 0)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 106:
		{
			mXparser.consolePrint("x(a, b, c,)=a+c" + " ...... ");
			Constant constant = new Constant("x(a, b, c,)=a+c");
			text = constant.getErrorMessage();
			Expression expression = new Expression("x", constant);
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (text.IndexOf("pattern not mathes") >= 0)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 107:
		{
			mXparser.consolePrint("  x = a+b+c" + " ...... ");
			Constant constant = new Constant("  x = a+b+c", new Argument("a = 1"), new Argument("b = 2"), new Argument("   c = 3"));
			text = constant.getErrorMessage();
			Expression expression = new Expression("x", constant);
			exp[testId] = expression;
			bool flag4 = true;
			bool flag3 = expression.checkSyntax();
			if (text.IndexOf("pattern not mathes") == -1 && flag4 == flag3 && expression.calculate() == 6.0)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + expression.calculate() + " " + text);
			break;
		}
		case 108:
		{
			mXparser.consolePrint("x 5" + " ...... ");
			Constant constant = new Constant("x 5");
			text = constant.getErrorMessage();
			Expression expression = new Expression("x", constant);
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (text.IndexOf("pattern not mathes") >= 0)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 109:
		{
			mXparser.consolePrint("  x = 5 + 1 + 2" + " ...... ");
			Constant constant = new Constant("  x = 5 + 1 + 2");
			text = constant.getErrorMessage();
			Expression expression = new Expression("x", constant);
			exp[testId] = expression;
			bool flag4 = true;
			bool flag3 = expression.checkSyntax();
			if (text.IndexOf("pattern not mathes") == -1 && flag4 == flag3 && expression.calculate() == 8.0)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + expression.calculate() + " " + text);
			break;
		}
		case 110:
		{
			mXparser.consolePrint("Constant name    1fa" + " ...... ");
			Constant constant = new Constant("1fa", 1.0);
			text = constant.getErrorMessage();
			Expression expression = new Expression("1fa", constant);
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (text.IndexOf("invalid constant name") >= 0)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 111:
		{
			Function function4 = new Function("ff", new FunExt());
			mXparser.consolePrint("ff(4,5)" + " ...... ");
			Expression expression = new Expression("ff(4,5)", function4);
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 112:
		{
			Function function4 = new Function("ff", new FunExt());
			mXparser.consolePrint("ff(4,5,6)" + " ...... ");
			Expression expression = new Expression("ff(4,5,6)", function4);
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (!flag3)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 113:
		{
			mXparser.consolePrint("solve(2*x - 4, x+y, -10, 10)" + " ...... ");
			Expression expression = new Expression("solve(2*x - 4, x+y, -10, 10)");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (!flag3)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 114:
		{
			mXparser.unremoveAllBuiltinTokens();
			mXparser.removeBuiltinTokens("sin");
			mXparser.consolePrint("sin(2)" + " ...... ");
			Expression expression = new Expression("sin(2)");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			mXparser.unremoveAllBuiltinTokens();
			if (!flag3)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 115:
		{
			mXparser.unmodifyAllBuiltinTokens();
			mXparser.modifyBuiltinToken("sin", "sinos");
			mXparser.consolePrint("sin(2)" + " ...... ");
			Expression expression = new Expression("sin(2)");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			mXparser.unmodifyAllBuiltinTokens();
			if (!flag3)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 116:
		{
			mXparser.unmodifyAllBuiltinTokens();
			mXparser.modifyBuiltinToken("sin", "sinos");
			mXparser.consolePrint("sinos(2)" + " ...... ");
			Expression expression = new Expression("sinos(2)");
			exp[testId] = expression;
			bool flag4 = true;
			bool flag3 = expression.checkSyntax();
			mXparser.unmodifyAllBuiltinTokens();
			if (flag3)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 117:
		{
			mXparser.setNotToOverrideBuiltinTokens();
			Function function3 = new Function("sin(x,y) = 2*x + y");
			Argument argument3 = new Argument("e = 5");
			Constant constant2 = new Constant("pi = 2");
			mXparser.consolePrint("sin(e,pi)" + " ...... ");
			Expression expression = new Expression("sin(e,pi)", function3, argument3, constant2);
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 118:
		{
			mXparser.setToOverrideBuiltinTokens();
			Function function3 = new Function("sin(x,y) = 2*x + y");
			Argument argument3 = new Argument("e = 5");
			Constant constant2 = new Constant("pi = 2");
			mXparser.consolePrint("sin(e,pi)" + " ...... ");
			Expression expression = new Expression("sin(e,pi)", function3, argument3, constant2);
			exp[testId] = expression;
			bool flag4 = true;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 119:
		{
			mXparser.consolePrint("h.1234567890aBcDeF + H.001234567890aBcDeF" + " ...... ");
			Expression expression = new Expression("h.1234567890aBcDeF + H.001234567890aBcDeF");
			exp[testId] = expression;
			bool flag4 = true;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 120:
		{
			mXparser.consolePrint("o.12345670 + O.0012345670" + " ...... ");
			Expression expression = new Expression("o.12345670 + O.0012345670");
			exp[testId] = expression;
			bool flag4 = true;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 121:
		{
			mXparser.consolePrint("b.101010 + B.000101010" + " ...... ");
			Expression expression = new Expression("b.101010 + B.000101010");
			exp[testId] = expression;
			bool flag4 = true;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 122:
		{
			mXparser.consolePrint("h.1234567890aBcDeFu + y.001234567890aBcDeF" + " ...... ");
			Expression expression = new Expression("h.1234567890aBcDeFu + y.001234567890aBcDeF");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 123:
		{
			mXparser.consolePrint("o.123456708 + O.00123456709" + " ...... ");
			Expression expression = new Expression("o.123456708 + O.00123456709");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 124:
		{
			mXparser.consolePrint("b.2101010 + B.0001010103" + " ...... ");
			Expression expression = new Expression("b.2101010 + B.0001010103");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 125:
		{
			mXparser.consolePrint("b1. + B1.111" + " ...... ");
			Expression expression = new Expression("b1. + B1.111");
			exp[testId] = expression;
			bool flag4 = true;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 126:
		{
			mXparser.consolePrint("b1.111 + B1.1101" + " ...... ");
			Expression expression = new Expression("b1.111 + B1.1101");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 127:
		{
			mXparser.consolePrint("b2.01 + B2.0101" + " ...... ");
			Expression expression = new Expression("b2.01 + B2.0101");
			exp[testId] = expression;
			bool flag4 = true;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 128:
		{
			mXparser.consolePrint("b2.012 + B2.0101" + " ...... ");
			Expression expression = new Expression("b2.012 + B2.0101");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 129:
		{
			mXparser.consolePrint("b3.012 + B3.0012" + " ...... ");
			Expression expression = new Expression("b3.012 + B3.0012");
			exp[testId] = expression;
			bool flag4 = true;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 130:
		{
			mXparser.consolePrint("b3.012 + B3.00123" + " ...... ");
			Expression expression = new Expression("b3.012 + B3.00123");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 131:
		{
			mXparser.consolePrint("b4.0123 + B4.00123" + " ...... ");
			Expression expression = new Expression("b4.0123 + B4.00123");
			exp[testId] = expression;
			bool flag4 = true;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 132:
		{
			mXparser.consolePrint("b4.01234 + B4.00123" + " ...... ");
			Expression expression = new Expression("b4.01234 + B4.00123");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 133:
		{
			mXparser.consolePrint("b5.01234 + B5.001234" + " ...... ");
			Expression expression = new Expression("b5.01234 + B5.001234");
			exp[testId] = expression;
			bool flag4 = true;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 134:
		{
			mXparser.consolePrint("b5.012345 + B5.001234" + " ...... ");
			Expression expression = new Expression("b5.012345 + B5.001234");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 135:
		{
			mXparser.consolePrint("b6.012345 + B6.0012345" + " ...... ");
			Expression expression = new Expression("b6.012345 + B6.0012345");
			exp[testId] = expression;
			bool flag4 = true;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 136:
		{
			mXparser.consolePrint("b6.012345 + B6.00123456" + " ...... ");
			Expression expression = new Expression("b6.012345 + B6.00123456");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 137:
		{
			mXparser.consolePrint("b7.0123456 + B7.00123456" + " ...... ");
			Expression expression = new Expression("b7.0123456 + B7.00123456");
			exp[testId] = expression;
			bool flag4 = true;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 138:
		{
			mXparser.consolePrint("b7.0123456 + B7.001234568" + " ...... ");
			Expression expression = new Expression("b7.0123456 + B7.001234568");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 139:
		{
			mXparser.consolePrint("b8.01234567 + B8.001234567" + " ...... ");
			Expression expression = new Expression("b8.01234567 + B8.001234567");
			exp[testId] = expression;
			bool flag4 = true;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 140:
		{
			mXparser.consolePrint("b8.01234567 + B8.0012345679" + " ...... ");
			Expression expression = new Expression("b8.01234567 + B8.0012345679");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 141:
		{
			mXparser.consolePrint("b9.012345678 + B9.0012345678" + " ...... ");
			Expression expression = new Expression("b9.012345678 + B9.0012345678");
			exp[testId] = expression;
			bool flag4 = true;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 142:
		{
			mXparser.consolePrint("b9.0123456789 + B9.0012345678" + " ...... ");
			Expression expression = new Expression("b9.0123456789 + B9.0012345678");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 143:
		{
			mXparser.consolePrint("b10.0123456789 + B10.00123456789" + " ...... ");
			Expression expression = new Expression("b10.0123456789 + B10.00123456789");
			exp[testId] = expression;
			bool flag4 = true;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 144:
		{
			mXparser.consolePrint("b10.0123456789 + B10.00123456789a" + " ...... ");
			Expression expression = new Expression("b10.0123456789 + B10.00123456789a");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 145:
		{
			mXparser.consolePrint("b11.0123456789a + B11.00123456789A" + " ...... ");
			Expression expression = new Expression("b11.0123456789a + B11.00123456789A");
			exp[testId] = expression;
			bool flag4 = true;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 146:
		{
			mXparser.consolePrint("b11.0123456789a + B11.00123456789Ab" + " ...... ");
			Expression expression = new Expression("b11.0123456789a + B11.00123456789Ab");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 147:
		{
			mXparser.consolePrint("b12.0123456789ab + B12.00123456789AB" + " ...... ");
			Expression expression = new Expression("b12.0123456789ab + B12.00123456789AB");
			exp[testId] = expression;
			bool flag4 = true;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 148:
		{
			mXparser.consolePrint("b12.0123456789abC + B12.00123456789AB" + " ...... ");
			Expression expression = new Expression("b12.0123456789abC + B12.00123456789AB");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 149:
		{
			mXparser.consolePrint("b13.0123456789abc + B13.00123456789ABC" + " ...... ");
			Expression expression = new Expression("b13.0123456789abc + B13.00123456789ABC");
			exp[testId] = expression;
			bool flag4 = true;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 150:
		{
			mXparser.consolePrint("b13.0123456789abc + B13.00123456789ABCd" + " ...... ");
			Expression expression = new Expression("b13.0123456789abc + B13.00123456789ABCd");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 151:
		{
			mXparser.consolePrint("b14.0123456789abcd + B14.00123456789ABCD" + " ...... ");
			Expression expression = new Expression("b14.0123456789abcd + B14.00123456789ABCD");
			exp[testId] = expression;
			bool flag4 = true;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 152:
		{
			mXparser.consolePrint("b14.0123456789abcdE + B14.00123456789ABCD" + " ...... ");
			Expression expression = new Expression("b14.0123456789abcdE + B14.00123456789ABCD");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 153:
		{
			mXparser.consolePrint("b15.0123456789abcde + B15.00123456789ABCDE" + " ...... ");
			Expression expression = new Expression("b15.0123456789abcde + B15.00123456789ABCDE");
			exp[testId] = expression;
			bool flag4 = true;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 154:
		{
			mXparser.consolePrint("b15.0123456789abcde + B15.00123456789ABCDEf" + " ...... ");
			Expression expression = new Expression("b15.0123456789abcde + B15.00123456789ABCDEf");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 155:
		{
			mXparser.consolePrint("b16.0123456789abcdef + B16.00123456789ABCDEF" + " ...... ");
			Expression expression = new Expression("b16.0123456789abcdef + B16.00123456789ABCDEF");
			exp[testId] = expression;
			bool flag4 = true;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 156:
		{
			mXparser.consolePrint("b16.0123456789abcdefg + B16.00123456789ABCDEF" + " ...... ");
			Expression expression = new Expression("b16.0123456789abcdefg + B16.00123456789ABCDEF");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 157:
		{
			mXparser.consolePrint("b16.0123456789abcdef + B16.00123456789ABCDEF" + " ...... ");
			Expression expression = new Expression("b16.0123456789abcdef + B16.00123456789ABCDEF");
			exp[testId] = expression;
			bool flag4 = true;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 158:
		{
			mXparser.consolePrint("b16.0123456789abcdefg + B16.00123456789ABCDEF" + " ...... ");
			Expression expression = new Expression("b16.0123456789abcdefg + B16.00123456789ABCDEF");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 159:
		{
			mXparser.consolePrint("b17.0123456789abcdefg + B17.00123456789ABCDEFG" + " ...... ");
			Expression expression = new Expression("b17.0123456789abcdefg + B17.00123456789ABCDEFG");
			exp[testId] = expression;
			bool flag4 = true;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 160:
		{
			mXparser.consolePrint("b17.0123456789abcdefg + B17.00123456789ABCDEFGh" + " ...... ");
			Expression expression = new Expression("b17.0123456789abcdefg + B17.00123456789ABCDEFGh");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 161:
		{
			mXparser.consolePrint("b18.0123456789abcdefgh + B18.00123456789ABCDEFGH" + " ...... ");
			Expression expression = new Expression("b18.0123456789abcdefgh + B18.00123456789ABCDEFGH");
			exp[testId] = expression;
			bool flag4 = true;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 162:
		{
			mXparser.consolePrint("b18.0123456789abcdefghI + B18.00123456789ABCDEFGH" + " ...... ");
			Expression expression = new Expression("b18.0123456789abcdefghI + B18.00123456789ABCDEFGH");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 163:
		{
			mXparser.consolePrint("b19.0123456789abcdefghi + B19.00123456789ABCDEFGI" + " ...... ");
			Expression expression = new Expression("b19.0123456789abcdefghi + B19.00123456789ABCDEFGI");
			exp[testId] = expression;
			bool flag4 = true;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 164:
		{
			mXparser.consolePrint("b19.0123456789abcdefghi + B19.00123456789ABCDEFGIj" + " ...... ");
			Expression expression = new Expression("b19.0123456789abcdefghi + B19.00123456789ABCDEFGIj");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 165:
		{
			mXparser.consolePrint("b20.0123456789abcdefghij + B20.00123456789ABCDEFGIJ" + " ...... ");
			Expression expression = new Expression("b20.0123456789abcdefghij + B20.00123456789ABCDEFGIJ");
			exp[testId] = expression;
			bool flag4 = true;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 166:
		{
			mXparser.consolePrint("b20.0123456789abcdefghijK + B20.00123456789ABCDEFGIJ" + " ...... ");
			Expression expression = new Expression("b20.0123456789abcdefghijK + B20.00123456789ABCDEFGIJ");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 167:
		{
			mXparser.consolePrint("b21.0123456789abcdefghijk + B21.00123456789ABCDEFGIJK" + " ...... ");
			Expression expression = new Expression("b21.0123456789abcdefghijk + B21.00123456789ABCDEFGIJK");
			exp[testId] = expression;
			bool flag4 = true;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 168:
		{
			mXparser.consolePrint("b21.0123456789abcdefghijk + B21.00123456789ABCDEFGIJKl" + " ...... ");
			Expression expression = new Expression("b21.0123456789abcdefghijk + B21.00123456789ABCDEFGIJKl");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 169:
		{
			mXparser.consolePrint("b22.0123456789abcdefghijkl + B22.00123456789ABCDEFGIJKL" + " ...... ");
			Expression expression = new Expression("b22.0123456789abcdefghijkl + B22.00123456789ABCDEFGIJKL");
			exp[testId] = expression;
			bool flag4 = true;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 170:
		{
			mXparser.consolePrint("b22.0123456789abcdefghijklM + B22.00123456789ABCDEFGIJKL" + " ...... ");
			Expression expression = new Expression("b22.0123456789abcdefghijklM + B22.00123456789ABCDEFGIJKL");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 171:
		{
			mXparser.consolePrint("b23.0123456789abcdefghijklm + B23.00123456789ABCDEFGIJKLM" + " ...... ");
			Expression expression = new Expression("b23.0123456789abcdefghijklm + B23.00123456789ABCDEFGIJKLM");
			exp[testId] = expression;
			bool flag4 = true;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 172:
		{
			mXparser.consolePrint("b23.0123456789abcdefghijklm + B23.00123456789ABCDEFGIJKLMn" + " ...... ");
			Expression expression = new Expression("b23.0123456789abcdefghijklm + B23.00123456789ABCDEFGIJKLMn");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 173:
		{
			mXparser.consolePrint("b24.0123456789abcdefghijklmn + B24.00123456789ABCDEFGIJKLMN" + " ...... ");
			Expression expression = new Expression("b24.0123456789abcdefghijklmn + B24.00123456789ABCDEFGIJKLMN");
			exp[testId] = expression;
			bool flag4 = true;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 174:
		{
			mXparser.consolePrint("b24.0123456789abcdefghijklmnO + B24.00123456789ABCDEFGIJKLMN" + " ...... ");
			Expression expression = new Expression("b24.0123456789abcdefghijklmnO + B24.00123456789ABCDEFGIJKLMN");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 175:
		{
			mXparser.consolePrint("b25.0123456789abcdefghijklmno + B25.00123456789ABCDEFGIJKLMNO" + " ...... ");
			Expression expression = new Expression("b25.0123456789abcdefghijklmno + B25.00123456789ABCDEFGIJKLMNO");
			exp[testId] = expression;
			bool flag4 = true;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 176:
		{
			mXparser.consolePrint("b25.0123456789abcdefghijklmno + B25.00123456789ABCDEFGIJKLMNOp" + " ...... ");
			Expression expression = new Expression("b25.0123456789abcdefghijklmno + B25.00123456789ABCDEFGIJKLMNOp");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 177:
		{
			mXparser.consolePrint("b26.0123456789abcdefghijklmnop + B26.00123456789ABCDEFGIJKLMNOP" + " ...... ");
			Expression expression = new Expression("b26.0123456789abcdefghijklmnop + B26.00123456789ABCDEFGIJKLMNOP");
			exp[testId] = expression;
			bool flag4 = true;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 178:
		{
			mXparser.consolePrint("b26.0123456789abcdefghijklmnop + B26.00123456789ABCDEFGIJKLMNOPq" + " ...... ");
			Expression expression = new Expression("b26.0123456789abcdefghijklmnop + B26.00123456789ABCDEFGIJKLMNOPq");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 179:
		{
			mXparser.consolePrint("b27.0123456789abcdefghijklmnopq + B27.00123456789ABCDEFGIJKLMNOPQ" + " ...... ");
			Expression expression = new Expression("b27.0123456789abcdefghijklmnopq + B27.00123456789ABCDEFGIJKLMNOPQ");
			exp[testId] = expression;
			bool flag4 = true;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 180:
		{
			mXparser.consolePrint("b27.0123456789abcdefghijklmnopqR + B27.00123456789ABCDEFGIJKLMNOPQ" + " ...... ");
			Expression expression = new Expression("b27.0123456789abcdefghijklmnopqR + B27.00123456789ABCDEFGIJKLMNOPQ");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 181:
		{
			mXparser.consolePrint("b28.0123456789abcdefghijklmnopqr + B28.00123456789ABCDEFGIJKLMNOPQR" + " ...... ");
			Expression expression = new Expression("b28.0123456789abcdefghijklmnopqr + B28.00123456789ABCDEFGIJKLMNOPQR");
			exp[testId] = expression;
			bool flag4 = true;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 182:
		{
			mXparser.consolePrint("b28.0123456789abcdefghijklmnopqr + B28.00123456789ABCDEFGIJKLMNOPQRs" + " ...... ");
			Expression expression = new Expression("b28.0123456789abcdefghijklmnopqr + B28.00123456789ABCDEFGIJKLMNOPQRs");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 183:
		{
			mXparser.consolePrint("b29.0123456789abcdefghijklmnopqrs + B29.00123456789ABCDEFGIJKLMNOPQRS" + " ...... ");
			Expression expression = new Expression("b29.0123456789abcdefghijklmnopqrs + B29.00123456789ABCDEFGIJKLMNOPQRS");
			exp[testId] = expression;
			bool flag4 = true;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 184:
		{
			mXparser.consolePrint("b29.0123456789abcdefghijklmnopqrsT + B29.00123456789ABCDEFGIJKLMNOPQRS" + " ...... ");
			Expression expression = new Expression("b29.0123456789abcdefghijklmnopqrsT + B29.00123456789ABCDEFGIJKLMNOPQRS");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 185:
		{
			mXparser.consolePrint("b30.0123456789abcdefghijklmnopqrst + B30.00123456789ABCDEFGIJKLMNOPQRST" + " ...... ");
			Expression expression = new Expression("b30.0123456789abcdefghijklmnopqrst + B30.00123456789ABCDEFGIJKLMNOPQRST");
			exp[testId] = expression;
			bool flag4 = true;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 186:
		{
			mXparser.consolePrint("b30.0123456789abcdefghijklmnopqrst + B30.00123456789ABCDEFGIJKLMNOPQRSTu" + " ...... ");
			Expression expression = new Expression("b30.0123456789abcdefghijklmnopqrst + B30.00123456789ABCDEFGIJKLMNOPQRSTu");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 187:
		{
			mXparser.consolePrint("b31.0123456789abcdefghijklmnopqrstu + B31.00123456789ABCDEFGIJKLMNOPQRSTU" + " ...... ");
			Expression expression = new Expression("b31.0123456789abcdefghijklmnopqrstu + B31.00123456789ABCDEFGIJKLMNOPQRSTU");
			exp[testId] = expression;
			bool flag4 = true;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 188:
		{
			mXparser.consolePrint("b31.0123456789abcdefghijklmnopqrstuV + B31.00123456789ABCDEFGIJKLMNOPQRSTU" + " ...... ");
			Expression expression = new Expression("b31.0123456789abcdefghijklmnopqrstuV + B31.00123456789ABCDEFGIJKLMNOPQRSTU");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 189:
		{
			mXparser.consolePrint("b32.0123456789abcdefghijklmnopqrstuv + B32.00123456789ABCDEFGIJKLMNOPQRSTUV" + " ...... ");
			Expression expression = new Expression("b32.0123456789abcdefghijklmnopqrstuv + B32.00123456789ABCDEFGIJKLMNOPQRSTUV");
			exp[testId] = expression;
			bool flag4 = true;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 190:
		{
			mXparser.consolePrint("b32.0123456789abcdefghijklmnopqrstuv + B32.00123456789ABCDEFGIJKLMNOPQRSTUVw" + " ...... ");
			Expression expression = new Expression("b32.0123456789abcdefghijklmnopqrstuv + B32.00123456789ABCDEFGIJKLMNOPQRSTUVw");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 191:
		{
			mXparser.consolePrint("b33.0123456789abcdefghijklmnopqrstuvw + B33.00123456789ABCDEFGIJKLMNOPQRSTUVW" + " ...... ");
			Expression expression = new Expression("b33.0123456789abcdefghijklmnopqrstuvw + B33.00123456789ABCDEFGIJKLMNOPQRSTUVW");
			exp[testId] = expression;
			bool flag4 = true;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 192:
		{
			mXparser.consolePrint("b33.0123456789abcdefghijklmnopqrstuvwX + B33.00123456789ABCDEFGIJKLMNOPQRSTUVW" + " ...... ");
			Expression expression = new Expression("b33.0123456789abcdefghijklmnopqrstuvwX + B33.00123456789ABCDEFGIJKLMNOPQRSTUVW");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 193:
		{
			mXparser.consolePrint("b34.0123456789abcdefghijklmnopqrstuvwx + B34.00123456789ABCDEFGIJKLMNOPQRSTUVWX" + " ...... ");
			Expression expression = new Expression("b34.0123456789abcdefghijklmnopqrstuvwx + B34.00123456789ABCDEFGIJKLMNOPQRSTUVWX");
			exp[testId] = expression;
			bool flag4 = true;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 194:
		{
			mXparser.consolePrint("b34.0123456789abcdefghijklmnopqrstuvwx + B34.00123456789ABCDEFGIJKLMNOPQRSTUVWXy" + " ...... ");
			Expression expression = new Expression("b34.0123456789abcdefghijklmnopqrstuvwx + B34.00123456789ABCDEFGIJKLMNOPQRSTUVWXy");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 195:
		{
			mXparser.consolePrint("b35.0123456789abcdefghijklmnopqrstuvwxy + B35.00123456789ABCDEFGIJKLMNOPQRSTUVWXY" + " ...... ");
			Expression expression = new Expression("b35.0123456789abcdefghijklmnopqrstuvwxy + B35.00123456789ABCDEFGIJKLMNOPQRSTUVWXY");
			exp[testId] = expression;
			bool flag4 = true;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 196:
		{
			mXparser.consolePrint("b35.0123456789abcdefghijklmnopqrstuvwxyZ + B35.00123456789ABCDEFGIJKLMNOPQRSTUVWXY" + " ...... ");
			Expression expression = new Expression("b35.0123456789abcdefghijklmnopqrstuvwxyZ + B35.00123456789ABCDEFGIJKLMNOPQRSTUVWXY");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 197:
		{
			mXparser.consolePrint("b36.0123456789abcdefghijklmnopqrstuvwxyz + B36.00123456789ABCDEFGIJKLMNOPQRSTUVWXYZ" + " ...... ");
			Expression expression = new Expression("b36.0123456789abcdefghijklmnopqrstuvwxyz + B36.00123456789ABCDEFGIJKLMNOPQRSTUVWXYZ");
			exp[testId] = expression;
			bool flag4 = true;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 198:
		{
			mXparser.consolePrint("b36.0123456789abcdefghijklmnopqrstuvwxyz№ + B36.00123456789ABCDEFGIJKLMNOPQRSTUVWXYZ" + " ...... ");
			Expression expression = new Expression("b36.0123456789abcdefghijklmnopqrstuvwxyz№ + B36.00123456789ABCDEFGIJKLMNOPQRSTUVWXYZ");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 199:
		{
			argument = new Argument("x = pi");
			mXparser.consolePrint("der( sin(x), x )" + " ...... ");
			Expression expression = new Expression("der( sin(x), x )", argument);
			exp[testId] = expression;
			bool flag4 = true;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 200:
		{
			argument = new Argument("x = pi");
			mXparser.consolePrint("der( sin(x), x, 0.01, 100 )" + " ...... ");
			Expression expression = new Expression("der( sin(x), x, 0.01, 100 )", argument);
			exp[testId] = expression;
			bool flag4 = true;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 201:
		{
			mXparser.consolePrint("der( sin(x), x , pi )" + " ...... ");
			Expression expression = new Expression("der( sin(x), x , pi )");
			exp[testId] = expression;
			bool flag4 = true;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 202:
		{
			mXparser.consolePrint("der( sin(x), x , pi )" + " ...... ");
			Expression expression = new Expression("der( sin(x), x , pi )", argument);
			exp[testId] = expression;
			bool flag4 = true;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 203:
		{
			mXparser.consolePrint("der( sin(x), x , pi, 0.01, 100 )" + " ...... ");
			Expression expression = new Expression("der( sin(x), x , pi, 0.01, 100 )");
			exp[testId] = expression;
			bool flag4 = true;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 204:
		{
			mXparser.consolePrint("der( sin(x), x , pi, 0.01, 100 )" + " ...... ");
			Expression expression = new Expression("der( sin(x), x , pi, 0.01, 100 )", argument);
			exp[testId] = expression;
			bool flag4 = true;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 205:
		{
			mXparser.consolePrint("der( sin(x), x )" + " ...... ");
			Expression expression = new Expression("der( sin(x), x )");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 206:
		{
			mXparser.consolePrint("der( sin(x), x, 0.1, 100 )" + " ...... ");
			Expression expression = new Expression("der( sin(x), x, 0.1, 100 )");
			exp[testId] = expression;
			bool flag4 = false;
			bool flag3 = expression.checkSyntax();
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 207:
		{
			mXparser.consolePrint("sin(pi)+cos(pi)" + " ...... ");
			Expression expression = new Expression("sin(pi)+cos(pi)");
			exp[testId] = expression;
			mXparser.unremoveAllBuiltinTokens();
			bool flag3 = expression.checkSyntax();
			bool flag4 = true;
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 208:
		{
			mXparser.consolePrint("sin(pi)+cos(pi)" + " ...... ");
			Expression expression = new Expression("sin(pi)+cos(pi)");
			exp[testId] = expression;
			mXparser.unremoveAllBuiltinTokens();
			bool flag3 = expression.checkSyntax();
			mXparser.removeBuiltinTokens("sin", "cos");
			flag3 = expression.checkSyntax();
			bool flag4 = false;
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			mXparser.unremoveAllBuiltinTokens();
			break;
		}
		case 209:
		{
			mXparser.consolePrint("sin(pi)+cos(pi)" + " ...... ");
			Expression expression = new Expression("sin(pi)+cos(pi)");
			exp[testId] = expression;
			mXparser.unremoveAllBuiltinTokens();
			bool flag3 = expression.checkSyntax();
			mXparser.removeBuiltinTokens("sin", "cos");
			flag3 = expression.checkSyntax();
			mXparser.unremoveBuiltinTokens("cos");
			flag3 = expression.checkSyntax();
			bool flag4 = false;
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			mXparser.unremoveAllBuiltinTokens();
			break;
		}
		case 210:
		{
			mXparser.consolePrint("sin(pi)+cos(pi)" + " ...... ");
			Expression expression = new Expression("sin(pi)+cos(pi)");
			exp[testId] = expression;
			mXparser.unremoveAllBuiltinTokens();
			bool flag3 = expression.checkSyntax();
			mXparser.removeBuiltinTokens("sin", "cos");
			flag3 = expression.checkSyntax();
			mXparser.unremoveBuiltinTokens("cos");
			flag3 = expression.checkSyntax();
			mXparser.unremoveAllBuiltinTokens();
			flag3 = expression.checkSyntax();
			bool flag4 = true;
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 211:
		{
			mXparser.consolePrint("sine(pi)+cosine(pi)" + " ...... ");
			Expression expression = new Expression("sine(pi)+cosine(pi)");
			exp[testId] = expression;
			mXparser.unmodifyAllBuiltinTokens();
			bool flag3 = expression.checkSyntax();
			bool flag4 = false;
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 212:
		{
			mXparser.consolePrint("sine(pi)+cosine(pi)" + " ...... ");
			Expression expression = new Expression("sine(pi)+cosine(pi)");
			exp[testId] = expression;
			mXparser.unmodifyAllBuiltinTokens();
			bool flag3 = expression.checkSyntax();
			mXparser.modifyBuiltinToken("sin", "sine");
			flag3 = expression.checkSyntax();
			bool flag4 = false;
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			mXparser.unmodifyAllBuiltinTokens();
			break;
		}
		case 213:
		{
			mXparser.consolePrint("sine(pi)+cosine(pi)" + " ...... ");
			Expression expression = new Expression("sine(pi)+cosine(pi)");
			exp[testId] = expression;
			mXparser.unmodifyAllBuiltinTokens();
			bool flag3 = expression.checkSyntax();
			mXparser.modifyBuiltinToken("sin", "sine");
			flag3 = expression.checkSyntax();
			mXparser.modifyBuiltinToken("cos", "cosine", "My new cosine token");
			flag3 = expression.checkSyntax();
			bool flag4 = true;
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			mXparser.unmodifyAllBuiltinTokens();
			break;
		}
		case 214:
		{
			mXparser.consolePrint("sine(pi)+cosine(pi)" + " ...... ");
			Expression expression = new Expression("sine(pi)+cosine(pi)");
			exp[testId] = expression;
			mXparser.unmodifyAllBuiltinTokens();
			bool flag3 = expression.checkSyntax();
			mXparser.modifyBuiltinToken("sin", "sine");
			flag3 = expression.checkSyntax();
			mXparser.modifyBuiltinToken("cos", "cosine", "My new cosine token");
			flag3 = expression.checkSyntax();
			mXparser.unmodifyBuiltinTokens("sin");
			flag3 = expression.checkSyntax();
			bool flag4 = false;
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			mXparser.unmodifyAllBuiltinTokens();
			break;
		}
		case 215:
		{
			mXparser.consolePrint("sine(pi)+cosine(pi)" + " ...... ");
			Expression expression = new Expression("sine(pi)+cosine(pi)");
			exp[testId] = expression;
			mXparser.unmodifyAllBuiltinTokens();
			bool flag3 = expression.checkSyntax();
			mXparser.modifyBuiltinToken("sin", "sine");
			flag3 = expression.checkSyntax();
			mXparser.modifyBuiltinToken("cos", "cosine", "My new cosine token");
			flag3 = expression.checkSyntax();
			mXparser.unmodifyAllBuiltinTokens();
			flag3 = expression.checkSyntax();
			bool flag4 = false;
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 216:
		{
			mXparser.consolePrint("sin(pi)" + " ...... ");
			Function function3 = new Function("sin(x) = 2*x");
			Constant constant2 = new Constant("pi = 1");
			Expression expression = new Expression("sin(pi)", function3, constant2);
			exp[testId] = expression;
			mXparser.setNotToOverrideBuiltinTokens();
			bool flag3 = expression.checkSyntax();
			bool flag4 = false;
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 217:
		{
			mXparser.consolePrint("sin(pi)" + " ...... ");
			Function function3 = new Function("sin(x) = 2*x");
			Constant constant2 = new Constant("pi = 1");
			Expression expression = new Expression("sin(pi)", function3, constant2);
			exp[testId] = expression;
			mXparser.setNotToOverrideBuiltinTokens();
			bool flag3 = expression.checkSyntax();
			mXparser.setToOverrideBuiltinTokens();
			flag3 = expression.checkSyntax();
			bool flag4 = true;
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			mXparser.setNotToOverrideBuiltinTokens();
			break;
		}
		case 218:
		{
			mXparser.consolePrint("sin(pi)" + " ...... ");
			Function function3 = new Function("sin(x) = 2*x");
			Constant constant2 = new Constant("pi = 1");
			Expression expression = new Expression("sin(pi)", function3, constant2);
			exp[testId] = expression;
			mXparser.setNotToOverrideBuiltinTokens();
			bool flag3 = expression.checkSyntax();
			mXparser.setToOverrideBuiltinTokens();
			flag3 = expression.checkSyntax();
			mXparser.setNotToOverrideBuiltinTokens();
			flag3 = expression.checkSyntax();
			bool flag4 = false;
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 219:
		{
			mXparser.consolePrint("10*(350.0/5) + 60.0 + + (180/3)*5" + " ...... ");
			Expression expression = new Expression("10*(350.0/5) + 60.0 + + (180/3)*5");
			exp[testId] = expression;
			bool flag3 = expression.checkSyntax();
			bool flag4 = false;
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 220:
		{
			mXparser.consolePrint("10*(350.0/5) + 60.0 + - (180/3)*5" + " ...... ");
			Expression expression = new Expression("10*(350.0/5) + 60.0 + - (180/3)*5");
			exp[testId] = expression;
			bool flag3 = expression.checkSyntax();
			bool flag4 = false;
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 221:
		{
			mXparser.consolePrint("10*(350.0/5) + 60.0 -  + (180/3)*5" + " ...... ");
			Expression expression = new Expression("10*(350.0/5) + 60.0 -  + (180/3)*5");
			exp[testId] = expression;
			bool flag3 = expression.checkSyntax();
			bool flag4 = false;
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 222:
		{
			mXparser.consolePrint("10*(350.0/5) + 60.0 -   - (180/3)*5" + " ...... ");
			Expression expression = new Expression("10*(350.0/5) + 60.0 -   - (180/3)*5");
			exp[testId] = expression;
			bool flag3 = expression.checkSyntax();
			bool flag4 = false;
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 223:
		{
			mXparser.consolePrint("10*2_3_5" + " ...... ");
			Expression expression = new Expression("10*2_3_5");
			exp[testId] = expression;
			bool flag3 = expression.checkSyntax();
			bool flag4 = true;
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 224:
		{
			mXparser.consolePrint("10*(-2_3_5)" + " ...... ");
			Expression expression = new Expression("10*(-2_3_5)");
			exp[testId] = expression;
			bool flag3 = expression.checkSyntax();
			bool flag4 = true;
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 225:
		{
			mXparser.consolePrint("-2_3_5+5_2" + " ...... ");
			Expression expression = new Expression("-2_3_5+5_2");
			exp[testId] = expression;
			bool flag3 = expression.checkSyntax();
			bool flag4 = true;
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 226:
		{
			mXparser.consolePrint("sin(-2_3_5+5_2*b5.12)" + " ...... ");
			Expression expression = new Expression("sin(-2_3_5+5_2*b5.12)");
			exp[testId] = expression;
			bool flag3 = expression.checkSyntax();
			bool flag4 = true;
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 227:
		{
			mXparser.consolePrint("sin(101_102_103+2653_123*b5.12)" + " ...... ");
			Expression expression = new Expression("sin(101_102_103+2653_123*b5.12)");
			exp[testId] = expression;
			bool flag3 = expression.checkSyntax();
			bool flag4 = true;
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 228:
		{
			mXparser.consolePrint("2^^3+2^3+2^2^^2" + " ...... ");
			Expression expression = new Expression("2^^3+2^3+2^2^^2");
			exp[testId] = expression;
			bool flag3 = expression.checkSyntax();
			bool flag4 = true;
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 229:
		{
			mXparser.consolePrint("pi^^sin(pi)" + " ...... ");
			Expression expression = new Expression("pi^^sin(pi)");
			exp[testId] = expression;
			bool flag3 = expression.checkSyntax();
			bool flag4 = true;
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 230:
		{
			mXparser.consolePrint("f(x) = (3 + 5*x" + " ...... ");
			Function function = new Function("f(x) = (3 + 5*x");
			exp[testId] = new Expression("");
			bool flag3 = function.checkSyntax();
			bool flag4 = false;
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 231:
		{
			mXparser.consolePrint("f(x) = (3 + 5*x)" + " ...... ");
			Function function = new Function("f(x) = (3 + 5*x)");
			exp[testId] = new Expression("");
			bool flag3 = function.checkSyntax();
			bool flag4 = true;
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 232:
		{
			mXparser.consolePrint("[npar]" + " ...... ");
			Expression expression = new Expression("[npar]");
			exp[testId] = expression;
			bool flag3 = expression.checkSyntax();
			bool flag4 = false;
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 233:
		{
			mXparser.consolePrint("par(1)" + " ...... ");
			Expression expression = new Expression("par(1)");
			exp[testId] = expression;
			bool flag3 = expression.checkSyntax();
			bool flag4 = false;
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 234:
		{
			mXparser.consolePrint("f(x) = [npar] + par(1)" + " ...... ");
			Function function = new Function("f(x) = [npar] + par(1)");
			exp[testId] = new Expression("");
			bool flag3 = function.checkSyntax();
			bool flag4 = true;
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 235:
		{
			mXparser.consolePrint("f(...) = [npar] + par(1)" + " ...... ");
			Function function = new Function("f(...) = [npar] + par(1)");
			exp[testId] = new Expression("");
			bool flag3 = function.checkSyntax();
			bool flag4 = true;
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 236:
		{
			mXparser.consolePrint("f(... = [npar] + par(1)" + " ...... ");
			Function function = new Function("f(... = [npar] + par(1)");
			exp[testId] = new Expression("");
			bool flag3 = function.checkSyntax();
			bool flag4 = false;
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 237:
		{
			mXparser.consolePrint("{fun-ext-var}" + " ...... ");
			FunExtVar functionExtensionVariadic2 = new FunExtVar();
			Function function = new Function("f", functionExtensionVariadic2);
			exp[testId] = new Expression("");
			bool flag3 = function.checkSyntax();
			bool flag4 = true;
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 238:
		{
			FunExtVar functionExtensionVariadic = new FunExtVar();
			Function function = new Function("f(...) = sum(i, 1, [npar], par(i) )");
			Function function2 = new Function("g", functionExtensionVariadic);
			mXparser.consolePrint("f(1) + f(1,2) + f(1,2,3) + g(1) + g(1,2) + g(1,2,3)" + " ...... ");
			Expression expression = new Expression("f(1) + f(1,2) + f(1,2,3) + g(1) + g(1,2) + g(1,2,3)", function, function2);
			exp[testId] = expression;
			bool flag3 = expression.checkSyntax();
			bool flag4 = true;
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 239:
		{
			mXparser.consolePrint(".2" + " ...... ");
			Expression expression = new Expression(".2");
			exp[testId] = expression;
			bool flag3 = expression.checkSyntax();
			bool flag4 = true;
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 240:
		{
			mXparser.consolePrint("+.2" + " ...... ");
			Expression expression = new Expression("+.2");
			exp[testId] = expression;
			bool flag3 = expression.checkSyntax();
			bool flag4 = true;
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 241:
		{
			mXparser.consolePrint("-.2" + " ...... ");
			Expression expression = new Expression("-.2");
			exp[testId] = expression;
			bool flag3 = expression.checkSyntax();
			bool flag4 = true;
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 242:
		{
			mXparser.consolePrint("-.2^.3" + " ...... ");
			Expression expression = new Expression("-.2^.3");
			exp[testId] = expression;
			bool flag3 = expression.checkSyntax();
			bool flag4 = true;
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 243:
		{
			mXparser.consolePrint(".2 ^ .3" + " ...... ");
			Expression expression = new Expression(".2 ^ .3");
			exp[testId] = expression;
			bool flag3 = expression.checkSyntax();
			bool flag4 = true;
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 244:
		{
			mXparser.consolePrint("-2 + 3 - .2 + 1.5 - .2^.3 + (2/.3)" + " ...... ");
			Expression expression = new Expression("-2 + 3 - .2 + 1.5 - .2^.3 + (2/.3)");
			exp[testId] = expression;
			bool flag3 = expression.checkSyntax();
			bool flag4 = true;
			if (flag3 == flag4)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		case 245:
		{
			Argument argument2 = new Argument("fun");
			argument = new Argument("x");
			mXparser.consolePrint("fun(x)" + " ...... ");
			Expression expression = new Expression("fun(x)", argument2, argument);
			exp[testId] = expression;
			bool flag2 = expression.checkLexSyntax();
			bool flag3 = expression.checkSyntax();
			bool flag4 = false;
			if (flag3 == flag4 && flag2)
			{
				flag = true;
			}
			mXparser.consolePrint(flag3 + " reg ... " + flag4 + " -->  -----> " + text);
			break;
		}
		}
		if (flag)
		{
			mXparser.consolePrint("OK");
		}
		else
		{
			mXparser.consolePrint("ERROR");
		}
		return flag;
	}

	public static int Start(int numOfTests)
	{
		mXparser.setDefaultOptions();
		int num = 0;
		int num2 = 0;
		exp = new Expression[numOfTests + 1];
		bool[] array = new bool[numOfTests + 1];
		long num3 = mXparser.currentTimeMillis();
		for (int i = 0; i <= numOfTests; i++)
		{
			if (mXparser.isCurrentCalculationCancelled())
			{
				return -1;
			}
			bool flag = runTest(i);
			array[i] = flag;
			if (flag)
			{
				num++;
			}
			else
			{
				num2++;
			}
			mXparser.consolePrintln(", time: " + exp[i].getComputingTime() + " s.");
		}
		long num4 = mXparser.currentTimeMillis();
		mXparser.consolePrintln("OK : " + num + ", ERRORs: " + num2 + ", total time: " + (double)(num4 - num3) / 1000.0 + " s.");
		for (int j = 0; j <= numOfTests; j++)
		{
			if (!array[j])
			{
				mXparser.consolePrintln("ERROR: " + j);
			}
		}
		mXparser.resetCancelCurrentCalculationFlag();
		return num2;
	}

	public static int Start()
	{
		return Start(245);
	}

	public static void Main(string[] args)
	{
		Start();
		mXparser.resetCancelCurrentCalculationFlag();
	}
}
