using System.Collections.ObjectModel;
using CarScannerMaui.Settings;

namespace CarScannerMaui.OBD2.PIDS;

public class NC_CustomPID : CustomPID
{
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

	public override string BeforeCommand
	{
		get
		{
			if (App.OBDReader.CurrentELMFormat == ELMFormat.CAN11bit && SharedSettings.Current.NissanConsult3OpenCloseSession)
			{
				return "10C0";
			}
			return "";
		}
		set
		{
		}
	}

	public override string AfterCommand
	{
		get
		{
			if (App.OBDReader.CurrentELMFormat == ELMFormat.CAN11bit && SharedSettings.Current.NissanConsult3OpenCloseSession)
			{
				return "1081";
			}
			return "";
		}
		set
		{
		}
	}

	public NC_CustomPID(string Name, string ShortName, string Command, string Header, string Formula, UnitsHelper.Units Units, double MinValue, double MaxValue, string BeforeCommand, string AfterCommand, bool IsAction, Roles Role, CustomPIDType Type, int StartByteId, int DataLength, double Multiplier, double Divider, double Offset, bool IsSigned, bool IsFormulaHidden, bool IsVisible = true, ObservableCollection<TranslationItem> Translations = null)
		: base(Name, ShortName, Command, Header, Formula, Units, MinValue, MaxValue, BeforeCommand, AfterCommand, IsAction, Role, Type, StartByteId, DataLength, Multiplier, Divider, Offset, IsSigned, IsFormulaHidden, IsVisible, Translations)
	{
	}
}
