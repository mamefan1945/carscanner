using System;
using System.Globalization;

namespace CarScannerMaui.OBD2.PIDS;

public class NC_PIDWithFloatValueFormula : NC_CustomPID
{
	protected Func<byte[], double> FuncFormula;

	public override string Header
	{
		get
		{
			if (App.OBDReader.CurrentELMFormat == ELMFormat.CAN11bit)
			{
				return "7E0";
			}
			if (App.OBDReader.CurrentELMFormat == ELMFormat.CAN29bit)
			{
				return "DA15F1";
			}
			return "";
		}
		set
		{
			base.Header = value;
		}
	}

	public NC_PIDWithFloatValueFormula(string Name, string Command, Func<byte[], double> funcFormula, UnitsHelper.Units unit)
		: base(Name, Name, Command, "", "", unit, 0.0, 100.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: true)
	{
		base.Name = Name;
		this.Command = Command;
		if (Translate.HasString("PID_" + Command + "_Short", out string target))
		{
			ShortName = target;
		}
		else
		{
			ShortName = Name;
		}
		int result = 0;
		if (int.TryParse(Command, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out result))
		{
			intCommand = result;
		}
		else
		{
			intCommand = -1;
		}
		FuncFormula = funcFormula;
	}

	public override void Decode(byte[] data, TimeSpan timeStamp, string response_header)
	{
		TimeStamp = timeStamp;
		Value = FuncFormula(data);
	}
}
