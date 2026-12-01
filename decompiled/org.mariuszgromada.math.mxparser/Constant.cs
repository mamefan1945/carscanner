using System;
using System.Collections.Generic;

namespace org.mariuszgromada.math.mxparser;

[CLSCompliant(true)]
public class Constant : PrimitiveElement
{
	public const int NOT_FOUND = -1;

	public const int TYPE_ID = 104;

	public const string TYPE_DESC = "User defined constant";

	public const bool NO_SYNTAX_ERRORS = true;

	public const bool SYNTAX_ERROR_OR_STATUS_UNKNOWN = false;

	private const string NO_SYNTAX_ERROR_MSG = "Constant - no syntax errors.";

	private string constantName;

	private double constantValue;

	private string description;

	private List<Expression> relatedExpressionsList;

	private bool syntaxStatus;

	private string errorMessage;

	public Constant(string constantName, double constantValue)
		: base(104)
	{
		relatedExpressionsList = new List<Expression>();
		if (mXparser.regexMatch(constantName, "(([a-zA-Z_])+([a-zA-Z0-9_])*|\\[([a-zA-Z_])+([a-zA-Z0-9_])*\\])"))
		{
			this.constantName = constantName;
			this.constantValue = constantValue;
			description = "";
			syntaxStatus = true;
			errorMessage = "Constant - no syntax errors.";
		}
		else
		{
			syntaxStatus = false;
			errorMessage = "[" + constantName + "] --> invalid constant name, pattern not mathes: (\\s)*([a-zA-Z_])+([a-zA-Z0-9_])*(\\s)*";
		}
	}

	public Constant(string constantName, double constantValue, string description)
		: base(104)
	{
		relatedExpressionsList = new List<Expression>();
		if (mXparser.regexMatch(constantName, "(([a-zA-Z_])+([a-zA-Z0-9_])*|\\[([a-zA-Z_])+([a-zA-Z0-9_])*\\])"))
		{
			this.constantName = constantName;
			this.constantValue = constantValue;
			this.description = description;
			syntaxStatus = true;
			errorMessage = "Constant - no syntax errors.";
		}
		else
		{
			syntaxStatus = false;
			errorMessage = "[" + constantName + "] --> invalid constant name, pattern not mathes: (\\s)*([a-zA-Z_])+([a-zA-Z0-9_])*(\\s)*";
		}
	}

	public Constant(string constantDefinitionString, params PrimitiveElement[] elements)
		: base(104)
	{
		description = "";
		syntaxStatus = false;
		relatedExpressionsList = new List<Expression>();
		if (mXparser.regexMatch(constantDefinitionString, "(\\s)*(([a-zA-Z_])+([a-zA-Z0-9_])*|\\[([a-zA-Z_])+([a-zA-Z0-9_])*\\])(\\s)*=(\\s)*(.)+(\\s)*"))
		{
			HeadEqBody headEqBody = new HeadEqBody(constantDefinitionString);
			constantName = headEqBody.headTokens[0].tokenStr;
			Expression expression = new Expression(headEqBody.bodyStr, elements);
			constantValue = expression.calculate();
			syntaxStatus = expression.getSyntaxStatus();
			errorMessage = expression.getErrorMessage();
		}
		else
		{
			errorMessage = "[" + constantDefinitionString + "] --> pattern not mathes: (\\s)*([a-zA-Z_])+([a-zA-Z0-9_])*(\\s)*=(\\s)*(.)+(\\s)*";
		}
	}

	public string getConstantName()
	{
		return constantName;
	}

	public void setConstantName(string constantName)
	{
		if (mXparser.regexMatch(constantName, "(([a-zA-Z_])+([a-zA-Z0-9_])*|\\[([a-zA-Z_])+([a-zA-Z0-9_])*\\])"))
		{
			this.constantName = constantName;
			setExpressionModifiedFlags();
		}
		else
		{
			syntaxStatus = false;
			errorMessage = "[" + constantName + "] --> invalid constant name, pattern not mathes: (\\s)*([a-zA-Z_])+([a-zA-Z0-9_])*(\\s)*";
		}
	}

	public void setConstantValue(double constantValue)
	{
		this.constantValue = constantValue;
	}

	public double getConstantValue()
	{
		return constantValue;
	}

	public string getDescription()
	{
		return description;
	}

	public void setDescription(string description)
	{
		this.description = description;
	}

	public string getErrorMessage()
	{
		return errorMessage;
	}

	public bool getSyntaxStatus()
	{
		return syntaxStatus;
	}

	internal void addRelatedExpression(Expression expression)
	{
		if (expression != null && !relatedExpressionsList.Contains(expression))
		{
			relatedExpressionsList.Add(expression);
		}
	}

	internal void removeRelatedExpression(Expression expression)
	{
		if (expression != null)
		{
			relatedExpressionsList.Remove(expression);
		}
	}

	private void setExpressionModifiedFlags()
	{
		foreach (Expression relatedExpressions in relatedExpressionsList)
		{
			relatedExpressions.setExpressionModifiedFlag();
		}
	}
}
