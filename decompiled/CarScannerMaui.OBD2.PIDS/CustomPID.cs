using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using CarScannerMaui.ABRP;
using CarScannerMaui.Common;
using CarScannerMaui.OBD2.VWTP20;
using CarScannerMaui.Settings;
using CarScannerMaui.ViewModels;
using Newtonsoft.Json;
using org.mariuszgromada.math.mxparser;

namespace CarScannerMaui.OBD2.PIDS;

public class CustomPID : PID, IPIDFloatValue, IPID, INotifyPropertyChanged, IPIDWithRequiredPids
{
	private int _StartByteId;

	private int _DataLength;

	private double _Multiplier = 1.0;

	private double _Divider = 1.0;

	private double _Offset;

	private bool _IsSigned;

	private CustomPIDType _Type;

	private int _Bit;

	private bool _ReversedByteSet;

	private int _OrderId = -1;

	private string _TextValueVariants;

	protected Dictionary<int, string> _TextValuesDict = new Dictionary<int, string>(0);

	private bool _IsAvailable = true;

	private string _Formula = "";

	private object lockobj = new object();

	private int[] FormulaElements = new int[0];

	private bool _IsFormulaCorrect;

	private Expression _engine;

	private byte[] lastData;

	private Func<byte[], double> internalFormula;

	public static string[] DICT_LETTERS = new string[182]
	{
		"A", "B", "C", "D", "E", "F", "G", "H", "I", "J",
		"K", "L", "M", "N", "O", "P", "Q", "R", "S", "T",
		"U", "V", "W", "X", "Y", "Z", "AA", "AB", "AC", "AD",
		"AE", "AF", "AG", "AH", "AI", "AJ", "AK", "AL", "AM", "AN",
		"AO", "AP", "AQ", "AR", "AS", "AT", "AU", "AV", "AW", "AX",
		"AY", "AZ", "BA", "BB", "BC", "BD", "BE", "BF", "BG", "BH",
		"BI", "BJ", "BK", "BL", "BM", "BN", "BO", "BP", "BQ", "BR",
		"BS", "BT", "BU", "BV", "BW", "BX", "BY", "BZ", "CA", "CB",
		"CC", "CD", "CE", "CF", "CG", "CH", "CI", "CJ", "CK", "CL",
		"CM", "CN", "CO", "CP", "CQ", "CR", "CS", "CT", "CU", "CV",
		"CW", "CX", "CY", "CZ", "DA", "DB", "DC", "DD", "DE", "DF",
		"DG", "DH", "DI", "DJ", "DK", "DL", "DM", "DN", "DO", "DP",
		"DQ", "DR", "DS", "DT", "DU", "DV", "DW", "DX", "DY", "DZ",
		"EA", "EB", "EC", "ED", "EE", "EF", "EG", "EH", "EI", "EJ",
		"EK", "EL", "EM", "EN", "EO", "EP", "EQ", "ER", "ES", "ET",
		"EU", "EV", "EW", "EX", "EY", "EZ", "FA", "FB", "FC", "FD",
		"FE", "FF", "FG", "FH", "FI", "FJ", "FK", "FL", "FM", "FN",
		"FO", "FP", "FQ", "FR", "FS", "FT", "FU", "FV", "FW", "FX",
		"FY", "FZ"
	};

	private Argument[] arguments = new Argument[0];

	private UnitsHelper.Units _Units;

	private double _Value;

	private string _BeforeCommand = string.Empty;

	private string _AfterCommand = string.Empty;

	private bool _IsAction;

	internal static string[] tokensToRemove = new string[371]
	{
		"sin", "cos", "tan", "tg", "cot", "ctg", "ctan", "sec", "cosec", "csc",
		"arcsin", "arsin", "asin", "arccos", "arcos", "acos", "arctg", "atg", "arctan", "atan",
		"arccot", "acot", "arcctg", "actg", "arcctan", "actan", "ln", "log2", "log10", "rad",
		"exp", "sqrt", "sinh", "cosh", "tanh", "tgh", "ctgh", "coth", "ctanh", "sech",
		"cosech", "csch", "deg", "abs", "sgn", "floor", "ceil", "not", "arcsinh", "arsinh",
		"asinh", "arccosh", "arcosh", "acosh", "arctgh", "atgh", "arctanh", "atanh", "arcctgh", "actgh",
		"arccoth", "arcoth", "acoth", "arcctanh", "actanh", "arcsech", "arsech", "asech", "arccosech", "arcosech",
		"acosech", "arccsch", "arcsch", "acsch", "Sa", "sinc", "Sinc", "Bell", "Luc", "Fib",
		"harm", "ispr", "Pi", "Ei", "li", "Li", "erf", "erfc", "erfInv", "erfcInv",
		"ulp", "log", "mod", "C", "Bern", "Stirl1", "Stirl2", "Worp", "Euler", "KDelta",
		"EulerPol", "Harm", "rUni", "rUnid", "round", "rNor", "chi", "CHi", "Chi", "cHi",
		"pUni", "cUni", "qUni", "pNor", "cNor", "qNor", "iff", "min", "max", "ConFrac",
		"ConPol", "gcd", "lcm", "add", "multi", "mean", "var", "std", "rList", "sum",
		"prod", "int", "der", "der-", "der+", "dern", "diff", "difb", "avg", "vari",
		"stdi", "mini", "maxi", "solve", "pi", "e", "[gam]", "[phi]", "[PN]", "[B*]",
		"[F'd]", "[F'a]", "[C2]", "[M1]", "[B2]", "[B4]", "[BN'L]", "[Kat]", "[K*]", "[K.]",
		"[B'L]", "[RS'm]", "[EB'e]", "[Bern]", "[GKW'l]", "[HSM's]", "[lm]", "[Cah]", "[Ll]", "[AG]",
		"[L*]", "[L.]", "[Dz3]", "[A3n]", "[Bh]", "[Pt]", "[L2]", "[Nv]", "[Ks]", "[Kh]",
		"[FR]", "[La]", "[P2]", "[Om]", "[MRB]", "[li2]", "[EG]", "[c]", "[G.]", "[g]",
		"[hP]", "[h-]", "[lP]", "[mP]", "[tP]", "[ly]", "[au]", "[pc]", "[kpc]", "[Earth-R-eq]",
		"[Earth-R-po]", "[Earth-R]", "[Earth-M]", "[Earth-D]", "[Moon-R]", "[Moon-M]", "[Moon-D]", "[Solar-R]", "[Solar-M]", "[Mercury-R]",
		"[Mercury-M]", "[Mercury-D]", "[Venus-R]", "[Venus-M]", "[Venus-D]", "[Mars-R]", "[Mars-M]", "[Mars-D]", "[Jupiter-R]", "[Jupiter-M]",
		"[Jupiter-D]", "[Saturn-R]", "[Saturn-M]", "[Saturn-D]", "[Uranus-R]", "[Uranus-M]", "[Uranus-D]", "[Neptune-R]", "[Neptune-M]", "[Neptune-D]",
		"[Uni]", "[Int]", "[Int1]", "[Int2]", "[Int3]", "[Int4]", "[Int5]", "[Int6]", "[Int7]", "[Int8]",
		"[Int9]", "[nat]", "[nat1]", "[nat2]", "[nat3]", "[nat4]", "[nat5]", "[nat6]", "[nat7]", "[nat8]",
		"[nat9]", "[Nat]", "[Nat1]", "[Nat2]", "[Nat3]", "[Nat4]", "[Nat5]", "[Nat6]", "[Nat7]", "[Nat8]",
		"[Nat9]", "[Nor]", "@~", "@&", "@^", "@|", "@<<", "@>>", "[%]", "[%%]",
		"[Y]", "[sept]", "[Z]", "[sext]", "[quint]", "[E]", "[quad]", "[P]", "[T]", "[tril]",
		"[bil]", "[G]", "[M]", "[mil]", "[th]", "[k]", "[hecto]", "[hund]", "[deca]", "[ten]",
		"[deci]", "[centi]", "[milli]", "[mic]", "[n]", "[p]", "[f]", "[a]", "[z]", "[y]",
		"[m]", "[km]", "[cm]", "[mm]", "[inch]", "[yd]", "[ft]", "[mile]", "[nmi]", "[m2]",
		"[cm2]", "[mm2]", "[are]", "[ha]", "[acre]", "[km2]", "[mm3]", "[cm3]", "[m3]", "[km3]",
		"[ml]", "[l]", "[gall]", "[pint]", "[s]", "[ms]", "[min]", "[h]", "[day]", "[week]",
		"[yearj]", "[kg]", "[gr]", "[mg]", "[dag]", "[t]", "[oz]", "[lb]", "[b]", "[kb]",
		"[Mb]", "[Gb]", "[Tb]", "[Pb]", "[Eb]", "[Zb]", "[Yb]", "[B]", "[kB]", "[MB]",
		"[GB]", "[TB]", "[PB]", "[EB]", "[ZB]", "[YB]", "[J]", "[eV]", "[keV]", "[MeV]",
		"[GeV]", "[TeV]", "[m/s]", "[km/h]", "[mi/h]", "[knot]", "[m/s2]", "[km/h2]", "[mi/h2]", "[rad]",
		"[deg]"
	};

	private static char[] SPLITTER = new char[2] { ';', '\\' };

	private bool? _RequiresSTCommands;

	private static string[] empty_string_array = new string[0];

	private List<IPID> _RequiredPIDs = new List<IPID>();

	public override string Command
	{
		get
		{
			return base.Command;
		}
		set
		{
			base.Command = value;
			NotifyPropertyChanged("VagGroup");
			NotifyPropertyChanged("VagUnit");
		}
	}

	[JsonProperty("SBI")]
	public int StartByteId
	{
		get
		{
			return _StartByteId;
		}
		set
		{
			_StartByteId = value;
			NotifyPropertyChanged("StartByteId");
		}
	}

	[JsonProperty("DL")]
	public int DataLength
	{
		get
		{
			return _DataLength;
		}
		set
		{
			_DataLength = value;
			NotifyPropertyChanged("DataLength");
		}
	}

	[JsonProperty("MUL")]
	public double Multiplier
	{
		get
		{
			return _Multiplier;
		}
		set
		{
			_Multiplier = value;
			NotifyPropertyChanged("Multiplier");
		}
	}

	[JsonProperty("DIV")]
	public double Divider
	{
		get
		{
			if (_Divider == 0.0 || !double.IsFinite(_Divider))
			{
				return 1.0;
			}
			return _Divider;
		}
		set
		{
			_Divider = value;
			NotifyPropertyChanged("Divider");
		}
	}

	[JsonProperty("OFS")]
	public double Offset
	{
		get
		{
			return _Offset;
		}
		set
		{
			_Offset = value;
			NotifyPropertyChanged("Offset");
		}
	}

	[JsonProperty("SIG")]
	public bool IsSigned
	{
		get
		{
			return _IsSigned;
		}
		set
		{
			_IsSigned = value;
			NotifyPropertyChanged("IsSigned");
		}
	}

	[JsonProperty("TP")]
	public CustomPIDType Type
	{
		get
		{
			return _Type;
		}
		set
		{
			if (_Type != value)
			{
				_Type = value;
				NotifyPropertyChanged("Type");
				NotifyPropertyChanged("IsAction");
			}
		}
	}

	[JsonProperty("BIT")]
	public int Bit
	{
		get
		{
			return _Bit;
		}
		set
		{
			_Bit = value;
			NotifyPropertyChanged("Bit");
		}
	}

	[JsonProperty("FHID")]
	public bool IsFormulaHidden { get; set; }

	[JsonProperty("RBS")]
	public bool ReversedByteSet
	{
		get
		{
			return _ReversedByteSet;
		}
		set
		{
			_ReversedByteSet = value;
			NotifyPropertyChanged("ReversedByteSet");
		}
	}

	[JsonProperty("ORD")]
	public int OrderId
	{
		get
		{
			return _OrderId;
		}
		set
		{
			_OrderId = value;
			NotifyPropertyChanged("OrderId");
		}
	}

	[JsonProperty("TVV")]
	public string TextValueVariants
	{
		get
		{
			return _TextValueVariants;
		}
		set
		{
			if (_TextValueVariants != value)
			{
				_TextValueVariants = value;
				NotifyPropertyChanged("TextValueVariants");
				UpdateTextValuesDict(_TextValuesDict, value);
			}
		}
	}

	[JsonIgnore]
	public string VagGroup
	{
		get
		{
			if (Command != null && Command.StartsWith("VWTP:"))
			{
				string[] array = Command.Split(VWTPManager.CmdSplitter, StringSplitOptions.RemoveEmptyEntries);
				if (array.Length >= 3)
				{
					return BitHelpers.ConvertHexToInt(array[2].Substring(2)).ToString();
				}
			}
			return "";
		}
	}

	[JsonIgnore]
	public string VagUnit
	{
		get
		{
			if (Command != null && Command.StartsWith("VWTP:"))
			{
				string[] array = Command.Split(VWTPManager.CmdSplitter, StringSplitOptions.RemoveEmptyEntries);
				if (array.Length >= 2)
				{
					return VWTPManager.CANAddressToUnit(array[1]);
				}
			}
			return "";
		}
	}

	[JsonIgnore]
	public string VagItemInGroup => (StartByteId + 1).ToString();

	[JsonIgnore]
	public override bool IsAvailable
	{
		get
		{
			return _IsAvailable;
		}
		set
		{
			_IsAvailable = value;
		}
	}

	[JsonProperty("FR")]
	public string Formula
	{
		get
		{
			return _Formula;
		}
		set
		{
			if (_Formula != value)
			{
				_Formula = value;
				ReloadFormula();
			}
			NotifyPropertyChanged("Formula");
		}
	}

	[JsonIgnore]
	public bool IsFormulaCorrect
	{
		get
		{
			return _IsFormulaCorrect;
		}
		set
		{
			_IsFormulaCorrect = value;
			NotifyPropertyChanged("IsFormulaCorrect");
		}
	}

	private Expression engine
	{
		get
		{
			if (_engine == null)
			{
				InitializeEngine();
			}
			return _engine;
		}
	}

	[JsonIgnore]
	public string ActionValue { get; set; } = "";

	[JsonProperty("UN")]
	public UnitsHelper.Units Units
	{
		get
		{
			return _Units;
		}
		set
		{
			_Units = value;
			NotifyPropertyChanged("Units");
		}
	}

	[JsonIgnore]
	public double Value
	{
		get
		{
			return _Value;
		}
		protected set
		{
			_Value = value;
			OnValueChanged();
		}
	}

	[JsonProperty("BCM")]
	public virtual string BeforeCommand
	{
		get
		{
			return _BeforeCommand;
		}
		set
		{
			if (value == null)
			{
				_BeforeCommand = string.Empty;
			}
			else
			{
				_BeforeCommand = value.ToUpper();
			}
			_RequiresSTCommands = null;
			NotifyPropertyChanged("BeforeCommand");
		}
	}

	[JsonProperty("ACM")]
	public virtual string AfterCommand
	{
		get
		{
			return _AfterCommand;
		}
		set
		{
			if (value == null)
			{
				_AfterCommand = string.Empty;
			}
			else
			{
				_AfterCommand = value.ToUpper();
			}
			_RequiresSTCommands = null;
			NotifyPropertyChanged("AfterCommand");
		}
	}

	[JsonProperty("ACT")]
	public bool IsAction
	{
		get
		{
			return Type == CustomPIDType.Action;
		}
		set
		{
		}
	}

	[JsonProperty("TRNS")]
	public ObservableCollection<TranslationItem> Translations { get; set; } = new ObservableCollection<TranslationItem>();

	[JsonIgnore]
	public bool RequiresSTCommands
	{
		get
		{
			if (!_RequiresSTCommands.HasValue)
			{
				if (!string.IsNullOrEmpty(BeforeCommand))
				{
					string[] array = StringToCommands(BeforeCommand);
					foreach (string text in array)
					{
						if (text.StartsWith("ST") || text.StartsWith("st"))
						{
							_RequiresSTCommands = true;
							return true;
						}
					}
				}
				if (!string.IsNullOrEmpty(AfterCommand))
				{
					string[] array = StringToCommands(AfterCommand);
					foreach (string text2 in array)
					{
						if (text2.StartsWith("ST") || text2.StartsWith("st"))
						{
							_RequiresSTCommands = true;
							return true;
						}
					}
				}
				_RequiresSTCommands = false;
				return false;
			}
			return _RequiresSTCommands.Value;
		}
	}

	[JsonIgnore]
	public IReadOnlyList<IPID> RequiredPIDs => _RequiredPIDs;

	[JsonConstructor]
	public CustomPID(string Name, string ShortName, string Command, string Header, string Formula, UnitsHelper.Units Units, double MinValue, double MaxValue, string BeforeCommand, string AfterCommand, bool IsAction, Roles Role, CustomPIDType Type, int StartByteId, int DataLength, double Multiplier, double Divider, double Offset, bool IsSigned, bool IsFormulaHidden, bool IsVisible = true, ObservableCollection<TranslationItem> Translations = null)
		: base(Name, Command)
	{
		base.ShortName = ShortName;
		this.Units = Units;
		Maximum = MaxValue;
		Minimum = MinValue;
		this.Formula = Formula;
		this.Header = Header;
		this.Type = Type;
		base.Name = ReplaceFromResource(Name);
		base.ShortName = ReplaceFromResource(ShortName);
		this.BeforeCommand = BeforeCommand;
		this.AfterCommand = AfterCommand;
		if (IsAction)
		{
			this.Type = CustomPIDType.Action;
		}
		HasAnnotation = false;
		base.Role = Role;
		this.StartByteId = StartByteId;
		this.DataLength = DataLength;
		this.Multiplier = Multiplier;
		this.Divider = Divider;
		this.Offset = Offset;
		this.IsSigned = IsSigned;
		this.IsFormulaHidden = IsFormulaHidden;
		base.IsVisible = IsVisible;
		if (Translations == null)
		{
			this.Translations = new ObservableCollection<TranslationItem>();
		}
		else
		{
			this.Translations = Translations;
		}
		if (Translations == null || this.Translations.Count <= 0)
		{
			return;
		}
		TranslationItem translationItem = Translations.FirstOrDefault((TranslationItem translationItem2) => translationItem2.Language == App.CurrentLanguageCode);
		if (translationItem != null)
		{
			if (!string.IsNullOrEmpty(translationItem.Name))
			{
				base.Name = translationItem.Name;
			}
			if (!string.IsNullOrEmpty(translationItem.ShortName))
			{
				base.ShortName = translationItem.ShortName;
			}
		}
	}

	public void SetValue(double value)
	{
		TimeStamp = App.OBDReader.stopwatch.Elapsed;
		Value = value;
	}

	public void SendNaN()
	{
		TimeStamp = App.OBDReader.stopwatch.Elapsed;
		Value = double.NaN;
	}

	public static void UpdateTextValuesDict(Dictionary<int, string> dict, string s)
	{
		if (dict == null || string.IsNullOrEmpty(s))
		{
			return;
		}
		string[] array = s.Split(new char[3] { '\r', '\n', ';' }, StringSplitOptions.RemoveEmptyEntries);
		foreach (string text in array)
		{
			if (text == null)
			{
				continue;
			}
			int num2 = -1;
			num2 = text.IndexOf('=');
			if (num2 >= 0)
			{
				string text2 = text.Substring(0, num2).Trim();
				string value = text.Substring(num2 + 1).Trim();
				if (int.TryParse(text2, out var result))
				{
					dict[result] = value;
				}
			}
		}
	}

	public string GetTextValueVariantOrNull(double value)
	{
		if (_TextValuesDict == null || _TextValuesDict.Count == 0)
		{
			return null;
		}
		int key = (int)value;
		if (_TextValuesDict.TryGetValue(key, out string value2))
		{
			return value2;
		}
		return null;
	}

	public override bool Equals(object obj)
	{
		if (this == obj)
		{
			return true;
		}
		if (obj == null)
		{
			return false;
		}
		if (!(obj is CustomPID))
		{
			return false;
		}
		CustomPID customPID = (CustomPID)obj;
		if (customPID.Command == Command && customPID.Name == Name && customPID.ShortName == ShortName && customPID.Units == Units && customPID.Formula == Formula && customPID.Command == Command && customPID.Header == Header && customPID.AfterCommand == AfterCommand && customPID.BeforeCommand == BeforeCommand && customPID.IsAction == IsAction && customPID.Type == Type && customPID.Bit == Bit && customPID.DataLength == DataLength && customPID.IsSigned == IsSigned && customPID.Multiplier == Multiplier && customPID.Offset == Offset && customPID.Role == Role && customPID.StartByteId == StartByteId)
		{
			return true;
		}
		return false;
	}

	protected static bool CheckFormulaHasLinksToOtherPids(ReadOnlySpan<char> s)
	{
		int length = s.Length;
		for (int num = 0; num < length; num++)
		{
			char c2 = s[num];
			switch (c2)
			{
			case '{':
			{
				int num4;
				for (num4 = num + 1; num4 < length && s[num4] != '}'; num4++)
				{
				}
				if (num4 < length && num4 - num - 1 > 0)
				{
					return true;
				}
				break;
			}
			case 'P':
			case 'p':
			{
				if (num + 3 >= length)
				{
					break;
				}
				char c3 = s[num + 1];
				char c4 = s[num + 2];
				char c5 = s[num + 3];
				if ((c2 == 'P' && c3 == 'I' && c4 == 'D' && c5 == '(') || (c2 == 'p' && c3 == 'i' && c4 == 'd' && c5 == '('))
				{
					int num2 = num + 4;
					int num3;
					for (num3 = num2; num3 < length && s[num3] != ')'; num3++)
					{
					}
					if (num3 < length && num3 - num2 > 0)
					{
						return true;
					}
				}
				break;
			}
			}
		}
		return false;
	}

	private bool DependsOnThis(IPID pid, HashSet<IPID> visited)
	{
		if (pid == null)
		{
			return false;
		}
		if (pid == this)
		{
			return true;
		}
		if (!visited.Add(pid))
		{
			return false;
		}
		if (pid is IPIDWithRequiredPids iPIDWithRequiredPids)
		{
			foreach (IPID requiredPID in iPIDWithRequiredPids.RequiredPIDs)
			{
				if (DependsOnThis(requiredPID, visited))
				{
					return true;
				}
			}
		}
		return false;
	}

	public void ReloadFormula()
	{
		foreach (IPID requiredPID in _RequiredPIDs)
		{
			requiredPID.ValueChanged -= RequiredPid_ValueChanged;
		}
		_RequiredPIDs.Clear();
		if (!string.IsNullOrEmpty(_Formula))
		{
			if (CheckFormulaHasLinksToOtherPids(_Formula) && CustomPIDViewModel.CurrentProfile.Loaded && CustomPIDViewModel.CurrentCustom.Loaded)
			{
				try
				{
					if (_Formula.Contains("{" + Name + "}") || _Formula.Contains($"PID({Id})") || _Formula.Contains($"pid({Id})"))
					{
						IsFormulaCorrect = false;
						return;
					}
					List<IPID> dependencyPidsFromPidFormula = GetDependencyPidsFromPidFormula(_Formula);
					var (expressionString, list) = GetPidIdsDictFromFormulaString(_Formula);
					if (dependencyPidsFromPidFormula != null && dependencyPidsFromPidFormula.Count > 0)
					{
						foreach (IPID item in dependencyPidsFromPidFormula)
						{
							_RequiredPIDs.Add(item);
						}
					}
					if (list != null && list.Count > 0)
					{
						foreach (IPID item2 in list)
						{
							_RequiredPIDs.Add(item2);
						}
					}
					if (_RequiredPIDs.Any((IPID pid) => DependsOnThis(pid, new HashSet<IPID>(ReferenceEqualityComparer.Instance))))
					{
						_RequiredPIDs.Clear();
						IsFormulaCorrect = false;
						return;
					}
					engine.setExpressionString(expressionString);
					foreach (IPID requiredPID2 in RequiredPIDs)
					{
						requiredPID2.ValueChanged -= RequiredPid_ValueChanged;
						requiredPID2.ValueChanged += RequiredPid_ValueChanged;
					}
				}
				catch (Exception)
				{
					_RequiredPIDs.Clear();
					IsFormulaCorrect = false;
					return;
				}
			}
			else
			{
				engine.setExpressionString(_Formula);
			}
			try
			{
				FormulaElements = GetFormulaElements(engine.getExpressionString());
				engine.removeAllArguments();
				arguments = new Argument[FormulaElements.Length];
				for (int num = 0; num < arguments.Length; num++)
				{
					arguments[num] = new Argument(DICT_LETTERS[FormulaElements[num]], 0.0);
				}
				engine.addArguments(arguments);
				IsFormulaCorrect = engine.checkSyntax();
				if (IsFormulaCorrect)
				{
					return;
				}
				foreach (IPID requiredPID3 in _RequiredPIDs)
				{
					requiredPID3.ValueChanged -= RequiredPid_ValueChanged;
				}
				_RequiredPIDs.Clear();
				return;
			}
			catch (Exception)
			{
				foreach (IPID requiredPID4 in _RequiredPIDs)
				{
					requiredPID4.ValueChanged -= RequiredPid_ValueChanged;
				}
				_RequiredPIDs.Clear();
				IsFormulaCorrect = false;
				return;
			}
		}
		IsFormulaCorrect = false;
	}

	private void RequiredPid_ValueChanged(object sender, PID e)
	{
		if (e == null || (!string.IsNullOrEmpty(Command) && lastData == null))
		{
			return;
		}
		lock (lockobj)
		{
			if (TimeStamp.Ticks != e.TimeStamp.Ticks)
			{
				Decode(lastData, e.TimeStamp, "");
			}
		}
	}

	private int[] GetFormulaElements(string _formula)
	{
		char[] separator = new char[19]
		{
			' ', '(', ')', '*', '/', '+', '-', '>', '<', '@',
			'!', '^', '~', ',', ' ', ';', '=', '!', '&'
		};
		string[] array = _formula.Split(separator, StringSplitOptions.RemoveEmptyEntries);
		List<int> list = new List<int>(array.Length);
		string[] array2 = array;
		foreach (string value in array2)
		{
			int num2 = Array.IndexOf(DICT_LETTERS, value);
			if (num2 >= 0 && !list.Contains(num2))
			{
				list.Add(num2);
			}
		}
		return list.ToArray();
	}

	private void InitializeEngine()
	{
		mXparser.removeBuiltinTokens(tokensToRemove);
		mXparser.removeBuiltinTokens(DICT_LETTERS);
		_engine = new Expression("");
		_engine.setSilentMode();
		Function function = new Function("GetBit", new GetBitFunc());
		Function function2 = new Function("BIT", new BITFunc());
		Function function3 = new Function("SIGNED", new SignedFunc());
		Function function4 = new Function("signed", new SignedFunc());
		Function function5 = new Function("Signed", new SignedFunc());
		Function function6 = new Function("ShortSigned", new ShortSignedFunc());
		Function function7 = new Function("And", new BitAndFunc());
		Function function8 = new Function("Shr", new BitShrFunc());
		Function function9 = new Function("Shl", new BitShlFunc());
		Function function10 = new Function("MAX", new MaxFunc());
		Function function11 = new Function("MIN", new MinFunc());
		Function function12 = new Function("ABS", new AbsFunc());
		Function function13 = new Function("FLOAT32", new Float32Func());
		Function function14 = new Function("FLOAT64", new Float64Func());
		Function function15 = new Function("float32", new Float32Func());
		Function function16 = new Function("float64", new Float64Func());
		Function function17 = new Function("int24", new Int24Func());
		Function function18 = new Function("INT24", new Int24Func());
		Function function19 = new Function("int32", new Int32Func());
		Function function20 = new Function("INT32", new Int32Func());
		Function function21 = new Function("int16", new Int16Func());
		Function function22 = new Function("INT16", new Int16Func());
		Function function23 = new Function("IF", new IFCapitalFunc());
		Function function24 = new Function("PID", new GetPidFunc());
		Function function25 = new Function("pid", new GetPidFunc());
		Function function26 = new Function("SetVar", new SetVarFunc());
		Function function27 = new Function("SetVarOnce", new SetVarOnceFunc());
		Function function28 = new Function("GetVar", new GetVarFunc());
		Function function29 = new Function("GetTimestampMs", new GetTimestampMsFunc());
		engine.addFunctions(function, function4, function3, function5, function6, function7, function8, function9, function10, function11, function12, function15, function16, function13, function14, function17, function18, function2, function21, function22, function19, function20, function23, function24, function25, function26, function27, function28, function29);
		byte[] source_data = new byte[DICT_LETTERS.Length];
		engine.addArguments(BuildDictionary(source_data));
	}

	private static double ShortSigned(double A, double B)
	{
		return (short)((int)A * 256 + (int)B);
	}

	private static double GetBitDouble(double b, double bitNumber)
	{
		if (BitHelpers.GetBit_1_8((byte)b, (int)bitNumber))
		{
			return 1.0;
		}
		return 0.0;
	}

	private static double BitAnd(double b, double bitNumber)
	{
		return (int)b & (int)bitNumber;
	}

	private static double BitShr(double b, double bitNumber)
	{
		return (int)b >> (int)bitNumber;
	}

	private static double BitShl(double b, double bitNumber)
	{
		return (int)b << (int)bitNumber;
	}

	public override void Decode(byte[] data, TimeSpan timeStamp, string response_header)
	{
		TimeStamp = timeStamp;
		if (IsAction)
		{
			ActionValue = BitConverter.ToString(data).Replace("-", " ");
			OnValueChanged();
			return;
		}
		try
		{
			lastData = data;
			switch (Type)
			{
			case CustomPIDType.Formula:
				DecodeFormula(data);
				break;
			case CustomPIDType.ByteSet:
				if (ReversedByteSet)
				{
					DecodeReversedByteSet(data);
				}
				else
				{
					DecodeByteSet(data);
				}
				break;
			case CustomPIDType.BitValue:
				DecodeBitValue(data);
				break;
			case CustomPIDType.InternalOBD2:
				DecodeInternalOBDII(data);
				break;
			case CustomPIDType.VWTPGroupItem:
				DecodeVWTPGroupItem(data);
				break;
			}
			if (ABRPRole != ABRPRoles.None && SharedSettings.Current.AbrpEnabled)
			{
				App.OBDReader?.CurrentCarData?.AbrpBuffer?.AddValueWithUnitsConversion(Value, Units, ABRPRole);
			}
		}
		catch (Exception)
		{
		}
	}

	private void DecodeVWTPGroupItem(byte[] data)
	{
		int num = StartByteId * 3 + 3;
		if (data.Length >= num)
		{
			var (num2, units) = VWTPFormulaManager.GetResult(data[StartByteId * 3], data[StartByteId * 3 + 1], data[StartByteId * 3 + 2]);
			if (Units != units)
			{
				Units = units;
			}
			if (Role == Roles.Speed)
			{
				Value = num2 * SharedSettings.Current.SpeedCorrectionFactor;
			}
			else
			{
				Value = num2;
			}
		}
	}

	public void SetInternalFormual(Func<byte[], double> decodeDelegate)
	{
		internalFormula = decodeDelegate;
	}

	private void DecodeInternalOBDII(byte[] data)
	{
		if (internalFormula != null)
		{
			double value = internalFormula(data);
			Value = value;
		}
	}

	private void DecodeReversedByteSet(byte[] data)
	{
		if (data.Length < StartByteId + DataLength)
		{
			return;
		}
		double num = double.NaN;
		int num2 = DataLength;
		if (num2 == 0)
		{
			num2 = data.Length - StartByteId;
		}
		if (num2 > 4)
		{
			num2 = 4;
		}
		if (IsSigned)
		{
			switch (num2)
			{
			case 1:
				num = (sbyte)data[StartByteId];
				break;
			case 2:
				num = (short)(data[StartByteId + 1] * 256 + data[StartByteId]);
				break;
			case 3:
				num = (sbyte)data[StartByteId + 2] * 65536 + data[StartByteId + 1] * 256 + data[StartByteId];
				break;
			case 4:
			{
				byte[] array = new byte[4]
				{
					data[StartByteId],
					data[StartByteId + 1],
					data[StartByteId + 2],
					data[StartByteId + 3]
				};
				int num3 = 0;
				num = (array[num3++] << 24) | (array[num3++] << 16) | (array[num3++] << 8) | array[num3++];
				break;
			}
			}
		}
		else
		{
			switch (num2)
			{
			case 1:
				num = (int)data[StartByteId];
				break;
			case 2:
				num = data[StartByteId + 1] * 256 + data[StartByteId];
				break;
			case 3:
				num = data[StartByteId + 2] * 65536 + data[StartByteId + 1] * 256 + data[StartByteId];
				break;
			case 4:
			{
				byte[] array2 = new byte[4];
				Array.Copy(data, StartByteId, array2, 0, 4);
				if (!BitConverter.IsLittleEndian)
				{
					Array.Reverse(array2);
				}
				num = BitConverter.ToUInt32(array2, 0);
				break;
			}
			default:
				num = data[StartByteId + 3] * 256 * 256 * 256 + data[StartByteId + 2] * 256 * 256 + data[StartByteId + 1] * 256 + data[StartByteId];
				break;
			}
		}
		num *= Multiplier;
		num /= Divider;
		num += Offset;
		if (Role == Roles.Speed)
		{
			Value = num * SharedSettings.Current.SpeedCorrectionFactor;
		}
		else
		{
			Value = num;
		}
	}

	private void DecodeBitValue(byte[] data)
	{
		if (StartByteId < data.Length)
		{
			if (GetBitFunc.GetBit0_7(data[StartByteId], Bit))
			{
				Value = 1.0;
			}
			else
			{
				Value = 0.0;
			}
		}
	}

	private void DecodeByteSet(byte[] data)
	{
		if (data.Length < StartByteId + DataLength)
		{
			return;
		}
		double num = double.NaN;
		int num2 = DataLength;
		if (num2 == 0)
		{
			num2 = data.Length - StartByteId;
		}
		if (num2 > 4)
		{
			num2 = 4;
		}
		if (IsSigned)
		{
			switch (num2)
			{
			case 1:
				num = (sbyte)data[StartByteId];
				break;
			case 2:
				num = (short)(data[StartByteId] * 256 + data[StartByteId + 1]);
				break;
			case 3:
				num = (sbyte)data[StartByteId] * 65536 + data[StartByteId + 1] * 256 + data[StartByteId + 2];
				break;
			case 4:
			{
				int startByteId = StartByteId;
				num = (data[startByteId++] << 24) | (data[startByteId++] << 16) | (data[startByteId++] << 8) | data[startByteId++];
				break;
			}
			}
		}
		else
		{
			switch (num2)
			{
			case 1:
				num = (int)data[StartByteId];
				break;
			case 2:
				num = data[StartByteId] * 256 + data[StartByteId + 1];
				break;
			case 3:
				num = data[StartByteId] * 65536 + data[StartByteId + 1] * 256 + data[StartByteId + 2];
				break;
			case 4:
			{
				byte[] array = new byte[4];
				Array.Copy(data, StartByteId, array, 0, 4);
				if (BitConverter.IsLittleEndian)
				{
					Array.Reverse(array);
				}
				num = BitConverter.ToUInt32(array, 0);
				break;
			}
			default:
				num = data[StartByteId] * 256 * 256 * 256 + data[StartByteId + 1] * 256 * 256 + data[StartByteId + 2] * 256 + data[StartByteId + 3];
				break;
			}
		}
		num *= Multiplier;
		num /= Divider;
		num += Offset;
		if (Role == Roles.Speed)
		{
			Value = num * SharedSettings.Current.SpeedCorrectionFactor;
		}
		else
		{
			Value = num;
		}
	}

	[DebuggerStepThrough]
	private void DecodeFormula(byte[] data)
	{
		try
		{
			if (engine == null)
			{
				InitializeEngine();
			}
			if (BuildDictionaryV2(data))
			{
				double num = engine.calculate();
				if (Role == Roles.Speed)
				{
					Value = num * SharedSettings.Current.SpeedCorrectionFactor;
				}
				else
				{
					Value = num;
				}
			}
		}
		catch (Exception)
		{
		}
	}

	public static string GetLetterFromPosition(int position)
	{
		return DICT_LETTERS[position];
	}

	public static int GetByteNumberFromLetter(string letter)
	{
		return Array.IndexOf(DICT_LETTERS, letter);
	}

	private bool BuildDictionaryV2(byte[] source_data)
	{
		bool result = true;
		for (int num = 0; num < arguments.Length; num++)
		{
			int num2 = FormulaElements[num];
			if (source_data.Length > num2)
			{
				byte b2 = source_data[num2];
				arguments[num].setArgumentValue((int)b2);
			}
			else
			{
				result = false;
			}
		}
		return result;
	}

	private static Argument[] BuildDictionary(byte[] source_data)
	{
		Argument[] array = new Argument[source_data.Length];
		for (int num = 0; num < source_data.Length && num < DICT_LETTERS.Length; num++)
		{
			if (array[num] == null)
			{
				array[num] = new Argument(DICT_LETTERS[num], (int)source_data[num]);
			}
			else
			{
				array[num].setArgumentValue((int)source_data[num]);
			}
		}
		return array;
	}

	private static string ReplaceFromResource(string input)
	{
		try
		{
			if (string.IsNullOrEmpty(input))
			{
				return "";
			}
			int num = input.IndexOf("RES(", StringComparison.Ordinal);
			if (num < 0)
			{
				return input;
			}
			string text = input.Substring(num);
			int num2 = text.IndexOf(")", StringComparison.Ordinal);
			if (num2 < 0)
			{
				return input;
			}
			text = text.Substring(0, num2 + 1);
			string resourceString = PID.GetResourceString(text.Substring(4, text.Length - 1 - 4));
			if (resourceString == null)
			{
				return input;
			}
			return ReplaceFromResource(input.Replace(text, resourceString));
		}
		catch (Exception)
		{
			return input;
		}
	}

	internal static string[] StringToCommands(string input)
	{
		if (string.IsNullOrEmpty(input))
		{
			return new string[0];
		}
		return input.Trim().Split(new char[2] { '\\', ';' }, StringSplitOptions.RemoveEmptyEntries);
	}

	private static string[] GetDependencyPidNamesV2(string formula)
	{
		int num = 0;
		for (int num2 = 0; num2 < formula.Length; num2++)
		{
			char c2 = formula[num2];
			char c3 = '\0';
			if (num2 > 0)
			{
				c3 = formula[num2 - 1];
			}
			if ((c2 == '{' || c2 == '}') && c3 != '\\')
			{
				num++;
			}
		}
		if (num == 0)
		{
			return empty_string_array;
		}
		if (num % 2 != 0)
		{
			return null;
		}
		string[] array = new string[num / 2];
		int num3 = 0;
		int num4 = -1;
		int num5 = 0;
		for (; num3 < formula.Length; num3++)
		{
			char c4 = '\0';
			if (num3 > 0)
			{
				c4 = formula[num3 - 1];
			}
			if (formula[num3] == '{' && c4 != '\\')
			{
				if (num4 < 0)
				{
					num4 = num3;
				}
			}
			else if (num4 >= 0 && formula[num3] == '}' && c4 != '\\')
			{
				int num6 = num3 - num4;
				string text = formula.Substring(num4 + 1, num6 - 1);
				array[num5] = text;
				num5++;
				num4 = -1;
			}
		}
		return array;
	}

	private static List<int> GetDependencyPidIdsFromPidFormula(string _formula)
	{
		List<int> list = null;
		int num = 0;
		while (true)
		{
			int num2 = _formula.IndexOf("PID(", num, StringComparison.OrdinalIgnoreCase);
			if (num2 < 0)
			{
				break;
			}
			int num3 = _formula.IndexOf(')', num2);
			if (num3 < 0)
			{
				throw new ArgumentException("Missing closing bracket in formula");
			}
			if (num3 > 0 && num3 > num)
			{
				int item = int.Parse(_formula.Substring(num2 + 4, num3 - (num2 + 4)));
				if (list == null)
				{
					list = new List<int>();
				}
				list.Add(item);
			}
			num = num3 + 1;
		}
		return list;
	}

	private static List<IPID> GetDependencyPidsFromPidFormula(string _formula)
	{
		List<int> dependencyPidIdsFromPidFormula = GetDependencyPidIdsFromPidFormula(_formula);
		if (dependencyPidIdsFromPidFormula == null)
		{
			return null;
		}
		List<IPID> list = new List<IPID>(dependencyPidIdsFromPidFormula.Count);
		foreach (int item in dependencyPidIdsFromPidFormula)
		{
			IPID iPID = App.OBDReader.CurrentCarData.FindPIDById(item);
			if (iPID != null && iPID is IPIDFloatValue)
			{
				list.Add(iPID);
			}
		}
		return list;
	}

	private static (string, List<IPID>) GetPidIdsDictFromFormulaString(string formulaString)
	{
		string[] dependencyPidNamesV = GetDependencyPidNamesV2(formulaString);
		if (dependencyPidNamesV == null)
		{
			return ("", null);
		}
		if (dependencyPidNamesV.Length == 0)
		{
			return (formulaString, null);
		}
		string text = formulaString;
		List<IPID> list = new List<IPID>(dependencyPidNamesV.Length);
		string[] array = dependencyPidNamesV;
		foreach (string text2 in array)
		{
			string text3 = text2.Replace("\\{", "{").Replace("\\}", "}");
			IPID iPID = App.OBDReader?.CurrentCarData?.FindPIDByName(text3);
			if (iPID == null)
			{
				throw new InvalidOperationException("Referenced PID not found: " + text3);
			}
			if (!list.Contains(iPID))
			{
				list.Add(iPID);
			}
			string newValue = "PID(" + iPID.Id + ")";
			text = text.Replace("{" + text2 + "}", newValue);
		}
		return (text, list);
	}

	public override void Dispose()
	{
		foreach (IPID requiredPID in RequiredPIDs)
		{
			requiredPID.ValueChanged -= RequiredPid_ValueChanged;
		}
		_RequiredPIDs.Clear();
		base.Dispose();
	}
}
