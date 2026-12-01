using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Input;
using CarScannerMaui.Controls;
using CarScannerMaui.DTC;
using CarScannerMaui.ECUModels;
using CarScannerMaui.Navigation;
using CarScannerMaui.OBD2;
using CarScannerMaui.Pages;
using CarScannerMaui.PlatformAdapters;
using CarScannerMaui.ProfilesV2;
using CarScannerMaui.Settings;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.ApplicationModel.DataTransfer;
using Microsoft.Maui.Controls;
using Newtonsoft.Json;

namespace CarScannerMaui.DTCv2;

public class DTCv2Model : INotifyPropertyChanged, IDisposable
{
	private bool _disposed;

	private bool _v3Enabled;

	private bool _v3ResultsActive;

	private bool _v3PublishingSuspended;

	private string brand;

	private bool _IsSetup = true;

	private bool _IsResults;

	private bool _IsCancelButtonEnabled = true;

	private ObservableCollection<IECU> _ECUListFull;

	private ObservableCollection<IECU> _ECUListFound = new ObservableCollection<IECU>();

	private bool _DisplayDetected = true;

	internal ISupportedUnitsDetector SupportedUnitsDetector = new BaseSupportedUnitsDetector();

	private string _BrandSpecificHintSetup = "";

	private string _BrandSpecificHintResults = "";

	private bool _IsFilterVisible;

	private DateTime lastBackButtonTapped = DateTime.MinValue;

	private string _StatusText = ActivityFrame.PLEASE_WAIT_TEXT;

	private bool _IsBusy;

	private bool _HasDTCToDisplay = true;

	private bool _BadELMDetected;

	private readonly object _operationSync = new object();

	private CancellationTokenSource? cancellationTokenSource;

	private FormattedString _ECUInfoReport = new FormattedString();

	public ObservableCollection<DTCv3ResultGroup> V3Groups { get; private set; } = new ObservableCollection<DTCv3ResultGroup>();

	public bool ShowV3EmptyResults
	{
		get
		{
			if (!IsBusy)
			{
				return !HasDTCToDisplay;
			}
			return false;
		}
	}

	public static bool IsDTCv2Available
	{
		get
		{
			string text = SharedSettings.Current.BrandForDTC;
			if (string.IsNullOrEmpty(text))
			{
				text = SharedSettings.Current.SelectedBrand;
			}
			switch (App.OBDReader.CurrentELMFormat)
			{
			case ELMFormat.CAN11bit:
				if (text != null)
				{
					switch (text.Length)
					{
					case 4:
						switch (text[3])
						{
						case 'i':
							break;
						case 't':
							goto IL_03db;
						case 'd':
							goto IL_03f0;
						case 'p':
							goto IL_0405;
						case 'a':
							goto IL_041a;
						case 'а':
							goto IL_043f;
						case 'l':
							goto IL_0454;
						case 'b':
							goto IL_0469;
						case 'G':
							goto IL_047e;
						case 'K':
							goto IL_0493;
						case 'O':
							goto IL_04a8;
						default:
							goto end_IL_0052;
						}
						if (!(text == "Audi") && !(text == "Mini"))
						{
							break;
						}
						goto IL_0b4e;
					case 10:
					{
						char c2 = text[0];
						if ((uint)c2 <= 76u)
						{
							if (c2 != 'G')
							{
								if (c2 != 'L' || !(text == "Land Rover"))
								{
									break;
								}
							}
							else if (!(text == "Great Wall"))
							{
								break;
							}
						}
						else if (c2 != 'M')
						{
							if (c2 != 'V' || !(text == "Volkswagen"))
							{
								break;
							}
						}
						else if (!(text == "Mitsubishi"))
						{
							break;
						}
						goto IL_0b4e;
					}
					case 5:
						switch (text[2])
						{
						case 'o':
							break;
						case 't':
							goto IL_0536;
						case 'p':
							goto IL_054b;
						case 'x':
							goto IL_0560;
						case 'l':
							goto IL_0575;
						case 'c':
							goto IL_059a;
						case 'z':
							goto IL_05af;
						case 'd':
							goto IL_05c4;
						case 'e':
							goto IL_05d9;
						case 'i':
							goto IL_061e;
						case 'v':
							goto IL_0643;
						case 'U':
							goto IL_0678;
						case 'u':
							goto IL_068d;
						case 'h':
							goto IL_06a2;
						case 'f':
							goto IL_06b7;
						case 'y':
							goto IL_06cc;
						case 'r':
							goto IL_06e1;
						default:
							goto end_IL_0052;
						}
						if (!(text == "Skoda") && !(text == "Omoda"))
						{
							break;
						}
						goto IL_0b4e;
					case 7:
						switch (text[4])
						{
						case 'l':
							break;
						case 't':
							goto IL_070b;
						case 'c':
							goto IL_0720;
						case 'd':
							goto IL_0735;
						case 's':
							goto IL_074a;
						case 'u':
							goto IL_075f;
						case 'o':
							goto IL_0794;
						case 'e':
							goto IL_07b9;
						case 'i':
							goto IL_07ce;
						case 'g':
							goto IL_07e3;
						case 'в':
							goto IL_07f8;
						default:
							goto end_IL_0052;
						}
						if (!(text == "Bentley"))
						{
							break;
						}
						goto IL_0b4e;
					case 6:
						switch (text[3])
						{
						case 's':
							break;
						case 'o':
							goto IL_0822;
						case 'a':
							goto IL_0847;
						case 'u':
							goto IL_086c;
						case 'w':
							goto IL_0891;
						case 'd':
							goto IL_08a6;
						case 'm':
							goto IL_08bb;
						case 'p':
							goto IL_08d0;
						case 'g':
							goto IL_08e5;
						case 'i':
							if (!(text == "Wuling"))
							{
								goto end_IL_0052;
							}
							return true;
						default:
							goto end_IL_0052;
						}
						if (!(text == "Nissan"))
						{
							break;
						}
						goto IL_0b4e;
					case 8:
						switch (text[4])
						{
						case 'n':
							break;
						case 's':
							goto IL_0934;
						case 'l':
							goto IL_0949;
						case 'h':
							goto IL_095e;
						case 'p':
							goto IL_0973;
						case 'f':
							goto IL_0988;
						case 'F':
							goto IL_099d;
						default:
							goto end_IL_0052;
						}
						if (!(text == "Infiniti") && !(text == "Infinity"))
						{
							break;
						}
						goto IL_0b4e;
					case 3:
						switch (text[0])
						{
						case 'K':
							break;
						case 'R':
							goto IL_09d7;
						case 'B':
							goto IL_09ec;
						case 'В':
							goto IL_0a21;
						case 'V':
							goto IL_0a36;
						case 'G':
							goto IL_0a4b;
						case 'O':
							goto IL_0a70;
						case 'W':
							goto IL_0a85;
						case 'J':
							goto IL_0a9a;
						case 'F':
							goto IL_0aaf;
						case 'U':
							if (!(text == "UAZ"))
							{
								goto end_IL_0052;
							}
							goto IL_0b54;
						case 'У':
							if (!(text == "УАЗ"))
							{
								goto end_IL_0052;
							}
							goto IL_0b54;
						default:
							goto end_IL_0052;
							IL_0b54:
							return true;
						}
						if (!(text == "Kia") && !(text == "KTM"))
						{
							break;
						}
						goto IL_0b4e;
					case 2:
					{
						char c2 = text[0];
						if (c2 != 'D')
						{
							if (c2 != 'M' || !(text == "MG"))
							{
								break;
							}
						}
						else if (!(text == "DS"))
						{
							break;
						}
						goto IL_0b4e;
					}
					case 9:
					{
						char c2 = text[0];
						if (c2 != 'C')
						{
							if (c2 != 'S' || !(text == "SsangYong"))
							{
								break;
							}
						}
						else if (!(text == "Chevrolet"))
						{
							break;
						}
						goto IL_0b4e;
					}
					case 11:
						if (!(text == "Range Rover"))
						{
							break;
						}
						goto IL_0b4e;
					case 13:
						if (!(text == "Mercedes-Benz"))
						{
							break;
						}
						goto IL_0b4e;
					case 14:
						{
							_ = text == "General Motors";
							goto IL_0b4e;
						}
						IL_059a:
						if (!(text == "Dacia"))
						{
							break;
						}
						goto IL_0b4e;
						IL_0b52:
						return true;
						IL_0575:
						if (!(text == "Volvo") && !(text == "Euler"))
						{
							break;
						}
						goto IL_0b4e;
						IL_0560:
						if (!(text == "Lexus"))
						{
							break;
						}
						goto IL_0b4e;
						IL_0536:
						if (!(text == "Jetta"))
						{
							break;
						}
						goto IL_0b4e;
						IL_054b:
						if (!(text == "Cupra"))
						{
							break;
						}
						goto IL_0b4e;
						IL_0aaf:
						if (!(text == "FAW"))
						{
							break;
						}
						goto IL_0b4e;
						IL_0a9a:
						if (!(text == "JAC"))
						{
							break;
						}
						goto IL_0b4e;
						IL_0a85:
						if (!(text == "WEY"))
						{
							break;
						}
						goto IL_0b4e;
						IL_0a70:
						if (!(text == "Ora"))
						{
							break;
						}
						goto IL_0b4e;
						IL_0a4b:
						if (text == "GMC")
						{
							goto IL_0b4e;
						}
						if (!(text == "GAC"))
						{
							break;
						}
						goto IL_0b50;
						IL_0a36:
						if (!(text == "VAZ"))
						{
							break;
						}
						goto IL_0b4e;
						IL_0a21:
						if (!(text == "ВАЗ"))
						{
							break;
						}
						goto IL_0b4e;
						IL_09ec:
						switch (text)
						{
						case "BMW":
						case "BYD":
						case "Byd":
							break;
						default:
							goto end_IL_0052;
						}
						goto IL_0b4e;
						IL_09d7:
						if (!(text == "RAM"))
						{
							break;
						}
						goto IL_0b4e;
						IL_04a8:
						if (!(text == "AITO"))
						{
							break;
						}
						goto IL_0b52;
						IL_0493:
						if (!(text == "DFSK"))
						{
							break;
						}
						goto IL_0b52;
						IL_099d:
						if (!(text == "DongFeng"))
						{
							break;
						}
						goto IL_0b52;
						IL_0988:
						if (!(text == "Dongfeng"))
						{
							break;
						}
						goto IL_0b52;
						IL_0973:
						if (!(text == "Trumpchi"))
						{
							break;
						}
						goto IL_0b50;
						IL_0b50:
						return true;
						IL_095e:
						if (!(text == "Vauxhall"))
						{
							break;
						}
						goto IL_0b4e;
						IL_0949:
						if (!(text == "Cadillac"))
						{
							break;
						}
						goto IL_0b4e;
						IL_0934:
						if (!(text == "Chrysler"))
						{
							break;
						}
						goto IL_0b4e;
						IL_0469:
						if (!(text == "Saab"))
						{
							break;
						}
						goto IL_0b4e;
						IL_043f:
						if (!(text == "Лада"))
						{
							break;
						}
						goto IL_0b4e;
						IL_08e5:
						if (!(text == "Hongqi"))
						{
							break;
						}
						goto IL_0b4e;
						IL_08d0:
						if (!(text == "Deepal"))
						{
							break;
						}
						goto IL_0b4e;
						IL_08bb:
						if (!(text == "Hummer"))
						{
							break;
						}
						goto IL_0b4e;
						IL_08a6:
						if (!(text == "Holden"))
						{
							break;
						}
						goto IL_0b4e;
						IL_0891:
						if (!(text == "Daewoo"))
						{
							break;
						}
						goto IL_0b4e;
						IL_086c:
						if (!(text == "Suzuki") && !(text == "Saturn"))
						{
							break;
						}
						goto IL_0b4e;
						IL_041a:
						if (!(text == "Lada"))
						{
							if (!(text == "Tata"))
							{
								break;
							}
							return true;
						}
						goto IL_0b4e;
						IL_0847:
						if (!(text == "Subaru"))
						{
							if (!(text == "Yamaha"))
							{
								break;
							}
							return true;
						}
						goto IL_0b4e;
						IL_0454:
						if (!(text == "Opel"))
						{
							break;
						}
						goto IL_0b4e;
						IL_0b4e:
						return true;
						IL_0822:
						if (!(text == "Toyota") && !(text == "Jetour"))
						{
							break;
						}
						goto IL_0b4e;
						IL_03f0:
						if (!(text == "Ford"))
						{
							break;
						}
						goto IL_0b4e;
						IL_03db:
						if (!(text == "Seat"))
						{
							break;
						}
						goto IL_0b4e;
						IL_07f8:
						if (!(text == "Москвич"))
						{
							break;
						}
						goto IL_0b4e;
						IL_07e3:
						if (!(text == "Changan"))
						{
							break;
						}
						goto IL_0b4e;
						IL_07ce:
						if (!(text == "Pontiac"))
						{
							break;
						}
						goto IL_0b4e;
						IL_07b9:
						if (!(text == "Peugeot"))
						{
							break;
						}
						goto IL_0b4e;
						IL_0794:
						if (!(text == "Citroen") && !(text == "Lincoln"))
						{
							break;
						}
						goto IL_0b4e;
						IL_075f:
						switch (text)
						{
						case "Renault":
						case "Mercury":
							break;
						case "Evolute":
							goto IL_0b52;
						default:
							goto end_IL_0052;
						}
						goto IL_0b4e;
						IL_074a:
						if (!(text == "Genesis"))
						{
							break;
						}
						goto IL_0b4e;
						IL_0735:
						if (!(text == "Hyundai"))
						{
							break;
						}
						goto IL_0b4e;
						IL_0720:
						if (!(text == "Porsche"))
						{
							break;
						}
						goto IL_0b4e;
						IL_070b:
						if (!(text == "Bugatti"))
						{
							break;
						}
						goto IL_0b4e;
						IL_0405:
						if (!(text == "Jeep"))
						{
							break;
						}
						goto IL_0b4e;
						IL_06e1:
						if (!(text == "Seres"))
						{
							break;
						}
						goto IL_0b52;
						IL_06cc:
						if (!(text == "Voyah"))
						{
							break;
						}
						goto IL_0b52;
						IL_06b7:
						if (!(text == "Lifan"))
						{
							break;
						}
						goto IL_0b4e;
						IL_06a2:
						if (!(text == "Sehol"))
						{
							break;
						}
						goto IL_0b4e;
						IL_068d:
						if (!(text == "Isuzu"))
						{
							break;
						}
						goto IL_0b4e;
						IL_0678:
						if (!(text == "ISUZU"))
						{
							break;
						}
						goto IL_0b4e;
						IL_0643:
						switch (text)
						{
						case "Ravon":
						case "Haval":
						case "Hover":
							break;
						default:
							goto end_IL_0052;
						}
						goto IL_0b4e;
						IL_061e:
						if (!(text == "Kaiyi") && !(text == "Buick"))
						{
							break;
						}
						goto IL_0b4e;
						IL_047e:
						if (!(text == "DFFG"))
						{
							break;
						}
						goto IL_0b52;
						IL_05d9:
						switch (text)
						{
						case "Chery":
						case "Exeed":
						case "Chevy":
						case "Geely":
							break;
						default:
							goto end_IL_0052;
						}
						goto IL_0b4e;
						IL_05c4:
						if (!(text == "Dodge"))
						{
							break;
						}
						goto IL_0b4e;
						IL_05af:
						if (!(text == "Mazda"))
						{
							break;
						}
						goto IL_0b4e;
						end_IL_0052:
						break;
					}
				}
				return true;
			case ELMFormat.CAN29bit:
				switch (text)
				{
				case "Honda":
				case "Acura":
				case "Cupra":
				case "Skoda":
				case "Dacia":
				case "Dodge":
				case "Volvo":
				case "Geely":
				case "Jeep":
				case "Seat":
				case "Audi":
				case "Fiat":
				case "Alfa Romeo":
				case "Land Rover":
				case "Volkswagen":
				case "Porsche":
				case "Renault":
				case "Jaguar":
				case "Nissan":
				case "Toyota":
				case "Lynk & Co":
				case "Range Rover":
					return true;
				}
				break;
			case ELMFormat.KWP:
				if (SharedSettings.Current.DTCReadingModeV2 == DTCModeV2.ReplaceAuto && !string.IsNullOrEmpty(SharedSettings.Current.DTCReadingSequence))
				{
					return false;
				}
				if (SharedSettings.Current.DTCClearingModeV2 == DTCModeV2.ReplaceAuto && !string.IsNullOrEmpty(SharedSettings.Current.DTCClearingSequence))
				{
					return false;
				}
				switch (text)
				{
				case "Audi":
				case "Seat":
				case "Jetta":
				case "Skoda":
				case "Delphi":
				case "Volkswagen":
				case "Porsche":
					return true;
				case "Nissan":
				case "Suzuki":
				case "BMW":
					return false;
				default:
					return true;
				}
			}
			return false;
		}
	}

	public bool IsSetup
	{
		get
		{
			return _IsSetup;
		}
		private set
		{
			_IsSetup = value;
			OnPropertyChanged("IsSetup");
		}
	}

	public bool IsResults
	{
		get
		{
			return _IsResults;
		}
		private set
		{
			if (value && !_IsResults)
			{
				IsCancelButtonEnabled = true;
			}
			_IsResults = value;
			OnPropertyChanged("IsResults");
		}
	}

	public bool IsCancelButtonEnabled
	{
		get
		{
			return _IsCancelButtonEnabled;
		}
		set
		{
			_IsCancelButtonEnabled = value;
			OnPropertyChanged("IsCancelButtonEnabled");
		}
	}

	public ObservableCollection<IECU> ECUListFull
	{
		get
		{
			return _ECUListFull;
		}
		private set
		{
			_ECUListFull = value;
			OnPropertyChanged("ECUListFull");
			ECUListDetected?.Clear();
			OnPropertyChanged("ECUListDetected");
			OnPropertyChanged("ECUListToDisplay");
		}
	}

	public ObservableCollection<IECU> ECUListDetected { get; private set; } = new ObservableCollection<IECU>();

	public ObservableCollection<IECU> ECUListFound
	{
		get
		{
			return _ECUListFound;
		}
		private set
		{
			if (_ECUListFound != value)
			{
				_ECUListFound = value;
				OnPropertyChanged("ECUListFound");
			}
		}
	}

	public ObservableCollection<IECU> ECUListToDisplay
	{
		get
		{
			if (SupportedUnitsDetector == null || SupportedUnitsDetector is BaseSupportedUnitsDetector)
			{
				return ECUListFull;
			}
			if (DisplayDetected)
			{
				return ECUListDetected;
			}
			return ECUListFull;
		}
	}

	public bool DisplayAllOrDetectedSelector
	{
		get
		{
			if (SupportedUnitsDetector == null || SupportedUnitsDetector is BaseSupportedUnitsDetector)
			{
				return false;
			}
			if (ECUListDetected == ECUListFull || ECUListDetected.Count < 2)
			{
				return false;
			}
			return true;
		}
	}

	public bool DisplayDetected
	{
		get
		{
			return _DisplayDetected;
		}
		set
		{
			if (_DisplayDetected != value)
			{
				_DisplayDetected = value;
				OnPropertyChanged("DisplayDetected");
				OnPropertyChanged("ECUListToDisplay");
			}
		}
	}

	public Command ShareCommand => new Command(() =>
	{
		RunCommandSafe(ShareDTCAsync, "ShareCommand");
	});

	public Command ReadDTCCommand { get; private set; }

	public Command ClearDTCCommand => new Command(() =>
	{
		RunCommandSafe(ExecuteClearDTCCommandAsync, "ClearDTCCommand");
	});

	public string BrandSpecificHintSetup
	{
		get
		{
			return _BrandSpecificHintSetup;
		}
		set
		{
			_BrandSpecificHintSetup = value;
			OnPropertyChanged("BrandSpecificHintSetup");
		}
	}

	public string BrandSpecificHintResults
	{
		get
		{
			return _BrandSpecificHintResults;
		}
		set
		{
			_BrandSpecificHintResults = value;
			OnPropertyChanged("BrandSpecificHintResults");
		}
	}

	public Command CancelCommand { get; private set; }

	public Command BackToSetupCommand { get; private set; }

	public Command BackToMainScreenCommand { get; private set; }

	public Command CheckAllCommand => new Command(() =>
	{
		LifecycleLogger.LogFire("CheckAllCommand", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\DTCv2\\DTCv2Model.cs", 1428);
		foreach (IECU item in ECUListFull)
		{
			item.IsSelected = true;
		}
	});

	public Command CheckNoneCommand => new Command(() =>
	{
		LifecycleLogger.LogFire("CheckNoneCommand", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\DTCv2\\DTCv2Model.cs", 1437);
		foreach (IECU item in ECUListFull)
		{
			item.IsSelected = false;
		}
	});

	public bool IsFilterVisible
	{
		get
		{
			return _IsFilterVisible;
		}
		set
		{
			_IsFilterVisible = value;
			OnPropertyChanged("IsFilterVisible");
		}
	}

	public Command FilterSwitchCommand => new Command(() =>
	{
		LifecycleLogger.LogFire("FilterSwitchCommand", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\DTCv2\\DTCv2Model.cs", 1457);
		IsFilterVisible = !IsFilterVisible;
	});

	public Command BackButtonCommand => new Command(() =>
	{
		DateTime now = DateTime.Now;
		if (!(now - lastBackButtonTapped < TimeSpan.FromSeconds(1L)))
		{
			lastBackButtonTapped = now;
			LifecycleLogger.LogFire("BackButtonCommand", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\DTCv2\\DTCv2Model.cs", 1474);
			if (IsSetup)
			{
				BackToMainScreenCommand.Execute(null);
			}
			else if (IsBusy)
			{
				CancelCommand.Execute(null);
			}
			else
			{
				BackToSetupCommand.Execute(null);
			}
		}
	});

	public string StatusText
	{
		get
		{
			return _StatusText;
		}
		set
		{
			_StatusText = value;
			OnPropertyChanged("StatusText");
		}
	}

	public bool IsBusy
	{
		get
		{
			return _IsBusy;
		}
		set
		{
			_IsBusy = value;
			OnPropertyChanged("IsBusy");
			OnPropertyChanged("ShowV3EmptyResults");
		}
	}

	public bool HasDTCToDisplay
	{
		get
		{
			return _HasDTCToDisplay;
		}
		set
		{
			_HasDTCToDisplay = value;
			OnPropertyChanged("HasDTCToDisplay");
			OnPropertyChanged("ShowV3EmptyResults");
		}
	}

	public bool BadELMDetected
	{
		get
		{
			return _BadELMDetected;
		}
		set
		{
			_BadELMDetected = value;
			MainThread.BeginInvokeOnMainThread(() =>
			{
				OnPropertyChanged("BadELMDetected");
			});
		}
	}

	public FormattedString ECUInfoReport
	{
		get
		{
			return _ECUInfoReport;
		}
		set
		{
			_ECUInfoReport = value;
			OnPropertyChanged("ECUInfoReport");
		}
	}

	public ICommand ReadECUInfoCommand => new Command(() =>
	{
		RunCommandSafe(() => ReadECUInfo(null), "ReadECUInfoCommand");
	});

	public ICommand ShareECUInfoCommand => new Command(() =>
	{
		RunCommandSafe(ShareECUInfoAsync, "ShareECUInfoCommand");
	});

	public event PropertyChangedEventHandler PropertyChanged;

	public void Dispose()
	{
		if (!_disposed)
		{
			_disposed = true;
			_v3ResultsActive = false;
			SharedSettings.Current.PropertyChanged -= SharedSettings_PropertyChanged;
			CancelCurrentOperation();
		}
	}

	public void EnableV3Presentation()
	{
		_v3Enabled = true;
	}

	public void SetV3ResultsActive(bool active)
	{
		bool flag = active && !_disposed;
		if (_v3ResultsActive != flag)
		{
			_v3ResultsActive = flag;
			if (_v3ResultsActive)
			{
				PublishV3Groups();
			}
		}
	}

	public void SuspendV3GroupUpdates(bool suspend)
	{
		_v3PublishingSuspended = suspend;
		if (!suspend)
		{
			PublishV3Groups();
		}
	}

	private void PublishV3Groups()
	{
		if (!_v3Enabled || !_v3ResultsActive || _v3PublishingSuspended || _disposed)
		{
			return;
		}
		if (!MainThread.IsMainThread)
		{
			MainThread.BeginInvokeOnMainThread(PublishV3Groups);
			return;
		}
		ObservableCollection<DTCv3ResultGroup> observableCollection = new ObservableCollection<DTCv3ResultGroup>();
		foreach (IECU item in ECUListFound)
		{
			IEnumerable<DTCItemV2> source;
			if (item.DTCCollection.Count <= 0)
			{
				IEnumerable<DTCItemV2> enumerable = item;
				source = enumerable;
			}
			else
			{
				IEnumerable<DTCItemV2> enumerable = item.DTCCollection;
				source = enumerable;
			}
			DTCItemV2[] array = source.Where((DTCItemV2 dtc) => (!SharedSettings.Current.HideArchiveDTC || !dtc.IsArchive) && (!SharedSettings.Current.HideDTCWithUncomplitedTests || !dtc.OnlyTestNotComplitedDTC)).ToArray();
			if (array.Length != 0)
			{
				observableCollection.Add(new DTCv3ResultGroup(item, array));
			}
		}
		V3Groups = observableCollection;
		OnPropertyChanged("V3Groups");
		HasDTCToDisplay = observableCollection.Count > 0;
	}

	public Task StartV3ReadAsync()
	{
		return ReadDTC(null);
	}

	public Task StartV3ClearAsync()
	{
		return ClearDTC(null);
	}

	public Task<bool> ConfirmV3ClearAsync()
	{
		return AskForDTCClearing();
	}

	public DTCv2Model()
	{
		brand = SharedSettings.Current.BrandForDTC;
		if (string.IsNullOrEmpty(brand))
		{
			brand = SharedSettings.Current.SelectedBrand;
		}
		ECUListFound = new ObservableCollection<IECU>();
		ReadDTCCommand = new Command(() =>
		{
			RunCommandSafe(() => ReadDTC(null), "ReadDTCCommand");
		});
		CancelCommand = new Command(Cancel);
		BackToSetupCommand = new Command(BackToSetup);
		BackToMainScreenCommand = new Command(() =>
		{
			RunCommandSafe(BackToMainScreenAsync, "BackToMainScreenCommand");
		});
		SharedSettings.Current.PropertyChanged += SharedSettings_PropertyChanged;
	}

	public async Task Initialize()
	{
		LifecycleLogger.LogFire("Initialize", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\DTCv2\\DTCv2Model.cs", 440);
		switch (App.OBDReader.CurrentELMFormat)
		{
		case ELMFormat.CAN11bit:
		{
			string profileUpdateAlias;
			switch (brand)
			{
			case "Audi":
			case "Seat":
			case "Volkswagen":
			case "Skoda":
			case "Cupra":
			case "Jetta":
			case "Bentley":
			case "Bugatti":
			case "Porsche":
				ECUListFull = new ObservableCollection<IECU>(VAGECU.ECUs);
				SupportedUnitsDetector = new VagUDSSupportedUnitsDetector();
				break;
			case "Nissan":
			case "Infiniti":
			case "Infinity":
				ECUListFull = new ObservableCollection<IECU>(NissanCANECU.ECUs);
				break;
			case "Mitsubishi":
				ECUListFull = new ObservableCollection<IECU>(MitsubishiCANECU.ECUs);
				break;
			case "Hyundai":
			case "Genesis":
			case "Kia":
				ECUListFull = new ObservableCollection<IECU>(HyundaiKiaCANECU.ECUs);
				BrandSpecificHintSetup = Translate.GetString("dtc_HyundaiSetupHint");
				break;
			case "Lexus":
			case "Toyota":
				ECUListFull = new ObservableCollection<IECU>(ToyotaCANECU.ECUs);
				break;
			case "Toyota29+11":
				ECUListFull = new ObservableCollection<IECU>(ToyotaCAN29Bit.ECUs.Concat(ToyotaCANECU.ECUs));
				break;
			case "Mini":
			case "BMW":
				ECUListFull = new ObservableCollection<IECU>(BMWGatewayCANECU.ECUs);
				break;
			case "Citroen":
			case "Peugeot":
			case "DS":
				ECUListFull = new ObservableCollection<IECU>(CitroenPeugeotCAN11bit.ECUs);
				break;
			case "Ford":
			case "Lincoln":
			case "Mercury":
				ECUListFull = new ObservableCollection<IECU>(FordCANECU.ECUs);
				break;
			case "Jeep":
			case "Dodge":
			case "Chrysler":
			case "RAM":
				ECUListFull = new ObservableCollection<IECU>(JeepChryslerDodgeCANECU.ECUs);
				break;
			case "Lada":
			case "Лада":
			case "ВАЗ":
			case "VAZ":
				ECUListFull = new ObservableCollection<IECU>(LadaECUCAN.ECUs);
				break;
			case "Mazda":
				ECUListFull = new ObservableCollection<IECU>(MazdaECUCAN11bit.ECUs);
				break;
			case "Dacia":
			case "Renault":
			{
				List<IECU> list6 = Renault29bitCANECU.ECUs.ToList();
				IReadOnlyList<IECU> eCUs3 = RenaultDaciaCAN11bitECU.ECUs;
				list6.RemoveAll((IECU iECU) => iECU is OBD2Can29bitECU);
				ECUListFull = new ObservableCollection<IECU>(eCUs3.Concat(list6));
				break;
			}
			case "Subaru":
				ECUListFull = new ObservableCollection<IECU>(SubaruCANECU.ECUs);
				break;
			case "Volvo":
				profileUpdateAlias = SharedSettings.Current.ProfileUpdateAlias;
				if (profileUpdateAlias != null)
				{
					int length = profileUpdateAlias.Length;
					if (length <= 11)
					{
						if (length != 8)
						{
							if (length == 11 && profileUpdateAlias == "Volvo 2010+")
							{
								goto IL_0f1f;
							}
						}
						else if (profileUpdateAlias == "D2 (1.6)")
						{
							goto IL_0f1f;
						}
					}
					else if (length != 32)
					{
						if (length == 35 && profileUpdateAlias == "Volvo S80-V70 with 2.0D Ford engine")
						{
							goto IL_0f1f;
						}
					}
					else
					{
						switch (profileUpdateAlias[5])
						{
						case '1':
							break;
						case ' ':
							goto IL_0e45;
						case '3':
							goto IL_0e5b;
						case '0':
							goto IL_0e82;
						case '2':
							if (profileUpdateAlias == "d039520dffb647318b17a78daffbea5d")
							{
								goto IL_0f34;
							}
							goto IL_0f49;
						case '6':
							if (profileUpdateAlias == "27fbf62a5f9845e791a413f387e060d3")
							{
								goto IL_0f34;
							}
							goto IL_0f49;
						case '4':
							if (profileUpdateAlias == "ead764bfaeb7421fa210abc9f19a59fc")
							{
								goto IL_0f34;
							}
							goto IL_0f49;
						case 'd':
							if (profileUpdateAlias == "76d64d01184541249adb0da64f0d421a")
							{
								goto IL_0f34;
							}
							goto IL_0f49;
						case 'f':
							if (profileUpdateAlias == "6c80ff6e03e846a7a16922fc7a4a0359")
							{
								goto IL_0f34;
							}
							goto IL_0f49;
						default:
							goto IL_0f49;
							IL_0f34:
							ECUListFull = new ObservableCollection<IECU>(VolvoSPA29bitECU.ECUs);
							goto end_IL_0057;
						}
						if (profileUpdateAlias == "7a29617cc40446609b8396baf0f3af53")
						{
							goto IL_0f1f;
						}
					}
				}
				goto IL_0f49;
			case "Suzuki":
				ECUListFull = new ObservableCollection<IECU>(SuzukiCAN.ECUs);
				break;
			case "Land Rover":
			case "Jaguar":
			case "Range Rover":
				ECUListFull = new ObservableCollection<IECU>(LandRoverECUCAN11bit.ECUs);
				SharedSettings.Current.HideArchiveDTC = true;
				SharedSettings.Current.HideDTCWithUncomplitedTests = true;
				break;
			case "MG":
				ECUListFull = new ObservableCollection<IECU>(MGZSEV.ECUs);
				break;
			case "Omoda":
			case "Chery":
			case "Exeed":
			case "Kaiyi":
			case "Jetour":
				ECUListFull = new ObservableCollection<IECU>(CheryExeedECU.ECUs);
				break;
			case "Geely":
				ECUListFull = new ObservableCollection<IECU>(GeelyCANECU.ECUs);
				break;
			case "Mercedes-Benz":
				ECUListFull = new ObservableCollection<IECU>(MercedesBenzCANECU.ECUs);
				break;
			case "Saab":
			case "Opel":
			case "Chevy":
			case "Buick":
			case "Ravon":
			case "Pontiac":
			case "Saturn":
			case "Daewoo":
			case "Holden":
			case "Hummer":
			case "Cadillac":
			case "Vauxhall":
			case "GMC":
			case "Chevrolet":
			case "General Motors":
				ECUListFull = new ObservableCollection<IECU>(GMCANECU.ECUs);
				break;
			case "Changan":
			case "Deepal":
				ECUListFull = new ObservableCollection<IECU>(ChanganCANECU.ECUs);
				break;
			case "KTM":
				ECUListFull = new ObservableCollection<IECU>(KTMCANECU.ECUs);
				break;
			case "Great Wall":
			case "Euler":
			case "Haval":
			case "Hover":
			case "Ora":
			case "WEY":
				ECUListFull = new ObservableCollection<IECU>(HavalCANECU.ECUs);
				break;
			case "SsangYong":
				ECUListFull = new ObservableCollection<IECU>(SsangYongCANECU.ECUs);
				break;
			case "ISUZU":
			case "Isuzu":
				ECUListFull = new ObservableCollection<IECU>(ISUZUCAN11bitECU.ECUs);
				break;
			case "BYD":
			case "Byd":
				ECUListFull = new ObservableCollection<IECU>(BydCANECU.ECUs);
				break;
			case "Sehol":
			case "Москвич":
			case "JAC":
				ECUListFull = new ObservableCollection<IECU>(JACCAN11bitECU.ECUs);
				break;
			case "FAW":
				ECUListFull = new ObservableCollection<IECU>(FAWCANECU.ECUs);
				break;
			case "Hongqi":
				ECUListFull = new ObservableCollection<IECU>(HongqiCANECU.ECUs);
				break;
			case "Lifan":
				ECUListFull = new ObservableCollection<IECU>(LifanECUCAN11bit.ECUs);
				break;
			case "Trumpchi":
			case "GAC":
				ECUListFull = new ObservableCollection<IECU>(GACCAN11bitECU.ECUs);
				break;
			case "DFFG":
			case "DFSK":
			case "Evolute":
			case "Dongfeng":
				ECUListFull = new ObservableCollection<IECU>(DongFengCAN11bitECU.ECUs);
				break;
			case "UAZ":
			case "УАЗ":
				ECUListFull = new ObservableCollection<IECU>(UAZCAN11bit.ECUs);
				break;
			case "Yamaha":
				ECUListFull = new ObservableCollection<IECU>(YamahaCANECU.ECUs);
				break;
			case "Tata":
				ECUListFull = new ObservableCollection<IECU>(TataECU.ECUs);
				break;
			case "Wuling":
				ECUListFull = new ObservableCollection<IECU>(WuLingCANECU.ECUs);
				break;
			default:
				{
					ECUListFull = new ObservableCollection<IECU>(GenericCAN11bitBrand.ECUs);
					break;
				}
				IL_0e82:
				if (profileUpdateAlias == "7747e05956024118aaba6db5b89100fa")
				{
					goto IL_0f1f;
				}
				goto IL_0f49;
				IL_0e5b:
				if (profileUpdateAlias == "4b6d63d2e23f438eb11a6f5ff7267a93" || profileUpdateAlias == "83ffc37f09394359aba236bc11854e14")
				{
					goto IL_0f1f;
				}
				goto IL_0f49;
				IL_0e45:
				if (profileUpdateAlias == "Volvo 2014+ VEA engine (not SPA)")
				{
					goto IL_0f1f;
				}
				goto IL_0f49;
				IL_0f1f:
				ECUListFull = new ObservableCollection<IECU>(VolvoCAN11bitECU.ECUs);
				break;
				IL_0f49:
				ECUListFull = new ObservableCollection<IECU>(VolvoCAN11bitECU.ECUs.Concat(VolvoSPA29bitECU.ECUs));
				break;
				end_IL_0057:
				break;
			}
			break;
		}
		case ELMFormat.KWP:
			switch (brand)
			{
			case "Audi":
			case "Seat":
			case "Jetta":
			case "Skoda":
			case "Porsche":
			case "Volkswagen":
			{
				List<IECU> list5 = VAGECU.ECUs.ToList();
				list5.RemoveAll((IECU iECU) => iECU is OBD2Can11bitECU);
				list5.Insert(0, new OBD2KWPECU());
				ECUListFull = new ObservableCollection<IECU>(list5);
				break;
			}
			case "Delphi":
				ECUListFull = new ObservableCollection<IECU>(DelphiKWP_ECU.ECUs);
				break;
			case "Dacia":
			case "Renault":
			{
				List<IECU> list3 = new List<IECU>();
				list3.Add(new OBD2KWPECU());
				List<BaseKWPECU> collection = BaseKWPECU.BuildDetectedECUs();
				list3.AddRange(collection);
				list3.AddRange(RenaultKWPECU.ECUs);
				List<IECU> list4 = RenaultDaciaCAN11bitECU.ECUs.ToList();
				list4.RemoveAll((IECU iECU) => iECU is OBD2Can11bitECU);
				list3.AddRange(list4);
				ECUListFull = new ObservableCollection<IECU>(list3);
				break;
			}
			}
			break;
		case ELMFormat.CAN29bit:
			switch (brand)
			{
			case "Honda":
			case "Acura":
				ECUListFull = new ObservableCollection<IECU>(HondaECU29bit.ECUs);
				break;
			case "Skoda":
			case "Cupra":
			case "Jetta":
			case "Seat":
			case "Audi":
			case "Volkswagen":
			case "Porsche":
				ECUListFull = new ObservableCollection<IECU>(VAGECU.ECUs);
				SupportedUnitsDetector = new VagUDSSupportedUnitsDetector();
				break;
			case "Dodge":
			case "Jeep":
			case "Fiat":
			case "Alfa Romeo":
				ECUListFull = new ObservableCollection<IECU>(FiatCAN29bitECU.ECUs);
				break;
			case "Dacia":
			case "Renault":
			{
				IReadOnlyList<IECU> eCUs2 = Renault29bitCANECU.ECUs;
				List<IECU> list2 = RenaultDaciaCAN11bitECU.ECUs.ToList();
				list2.RemoveAll((IECU iECU) => iECU is OBD2Can11bitECU);
				ECUListFull = new ObservableCollection<IECU>(eCUs2.Concat(list2));
				break;
			}
			case "Nissan":
			{
				IReadOnlyList<IECU> eCUs = Renault29bitCANECU.ECUs;
				List<IECU> list = NissanCANECU.ECUs.ToList();
				list.RemoveAll((IECU iECU) => iECU is OBD2Can11bitECU);
				ECUListFull = new ObservableCollection<IECU>(eCUs.Concat(list));
				break;
			}
			case "Volvo":
			case "Geely":
			case "Lynk & Co":
				ECUListFull = new ObservableCollection<IECU>(VolvoSPA29bitECU.ECUs);
				break;
			case "Land Rover":
			case "Jaguar":
			case "Range Rover":
				ECUListFull = new ObservableCollection<IECU>(LandRover29BitCANECU.ECUs);
				SharedSettings.Current.HideArchiveDTC = true;
				SharedSettings.Current.HideDTCWithUncomplitedTests = true;
				break;
			case "Toyota":
			case "Toyota29Bit":
			case "Toyota29":
				ECUListFull = new ObservableCollection<IECU>(ToyotaCAN29Bit.ECUs);
				break;
			}
			break;
		}
		if (ECUListFull == null)
		{
			List<IECU> list7 = new List<IECU>();
			if (App.OBDReader.CurrentELMFormat == ELMFormat.KWP)
			{
				list7.Add(new OBD2KWPECU());
				foreach (BaseKWPECU item in BaseKWPECU.BuildDetectedECUs())
				{
					list7.Add(item);
				}
				string[] source = new string[0];
				switch (App.OBDReader.CurrentProtocolNumber)
				{
				case 1:
					source = new string[5] { "6158F1", "616AF1", "6110F1", "6118F1", "616AF1" };
					break;
				case 2:
					source = new string[9] { "6C10F1", "6C58F1", "6C40F1", "6C1AF1", "6818F1", "6810F1", "6858F1", "6828F1", "686AF1" };
					break;
				case 3:
					source = new string[7] { "6828F1", "6858F1", "6818F1", "686AF1", "6810F1", "6812F1", "687AF1" };
					break;
				case 4:
				case 5:
					source = new string[16]
					{
						"8110F1", "8111F1", "8112F1", "8113F1", "8114F1", "8658F1", "C241F1", "C218F1", "C230F1", "C258F1",
						"C228F1", "C233F1", "8116F1", "8118F1", "811AF1", "807AF1"
					};
					break;
				}
				List<string> readDTCCommands = new List<string>
				{
					"03", "03", "07", "07", "0A", "1800FF00", "1802FF00", "1802FFFF", "1800FFFF", "18FF00",
					"17FF00", "13FF00", "1902AF", "1902AC", "19028D", "190223", "190278", "190208", "190FAC", "190F8D",
					"190F23", "19D2FF00"
				};
				List<string> clearDTCCommands = new List<string> { "04", "04", "14", "14FF00", "14FFFFFF", "140000" };
				foreach (BaseKWPECU item2 in source.Select((string header) => new BaseKWPECU
				{
					Name = "ECU Address $" + header.Substring(2, 2),
					RequestHeader = header,
					ReadDTCCommands = readDTCCommands,
					ClearDTCCommands = clearDTCCommands,
					TestIfEcuExists = false
				}).ToList())
				{
					string ecuAddress = item2.RequestHeader.Substring(2, 2);
					if (!list7.Any((IECU iECU) => iECU.RequestHeader != null && iECU.RequestHeader.Length == 6 && iECU.RequestHeader.Substring(2, 2) == ecuAddress))
					{
						list7.Add(item2);
					}
				}
			}
			else if (App.OBDReader.CurrentELMFormat == ELMFormat.CAN11bit)
			{
				list7.Add(new OBD2Can11bitECU());
			}
			else if (App.OBDReader.CurrentELMFormat == ELMFormat.CAN29bit)
			{
				list7.Add(new OBD2Can29bitECU());
			}
			ECUListFull = new ObservableCollection<IECU>(list7);
		}
		await DetectSupportedUnits();
		string dTCFoundECUs = SharedSettings.Current.DTCFoundECUs;
		foreach (IECU item3 in ECUListFull)
		{
			item3.IsSelected = false;
		}
		if (string.IsNullOrEmpty(dTCFoundECUs) || dTCFoundECUs == "[]")
		{
			foreach (IECU item4 in ECUListToDisplay)
			{
				item4.IsSelected = true;
			}
			return;
		}
		try
		{
			int[] array = JsonConvert.DeserializeObject<int[]>(dTCFoundECUs);
			foreach (IECU item5 in ECUListToDisplay)
			{
				if (array.Contains(item5.GetHashCode()))
				{
					item5.IsSelected = true;
				}
				else
				{
					item5.IsSelected = false;
				}
			}
		}
		catch (Exception)
		{
			foreach (IECU item6 in ECUListToDisplay)
			{
				item6.IsSelected = true;
			}
		}
	}

	private async Task DetectSupportedUnits()
	{
		LifecycleLogger.LogFire("DetectSupportedUnits", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\DTCv2\\DTCv2Model.cs", 948);
		IsBusy = true;
		try
		{
			ECUListDetected = new ObservableCollection<IECU>(await SupportedUnitsDetector.DetectSupported(ECUListFull));
		}
		catch (Exception)
		{
			ECUListDetected = ECUListFull;
		}
		finally
		{
			DisplayDetected = ECUListDetected.Count > 1;
			OnPropertyChanged("ECUListDetected");
			OnPropertyChanged("ECUListToDisplay");
			OnPropertyChanged("DisplayAllOrDetectedSelector");
			IsBusy = false;
		}
	}

	private void SharedSettings_PropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "HideArchiveDTC" || e.PropertyName == "HideDTCWithUncomplitedTests")
		{
			UpdateCollections();
		}
	}

	private void UpdateCollections()
	{
		LifecycleLogger.LogFire("UpdateCollections", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\DTCv2\\DTCv2Model.cs", 1004);
		if (ECUListFull == null)
		{
			return;
		}
		foreach (IECU item in ECUListFull)
		{
			item.UpdateCollection();
		}
		List<IECU> list = ECUListFull.Where((IECU iECU) =>
		{
			if (!_v3Enabled)
			{
				return iECU.Count > 0;
			}
			return iECU.DTCCollection.Count > 0 || iECU.Count > 0;
		}).ToList();
		ECUListFound = new ObservableCollection<IECU>(list);
		PublishV3Groups();
		if (!_v3Enabled)
		{
			HasDTCToDisplay = ECUListFound.Count > 0;
		}
	}

	protected void OnPropertyChanged(string propertyName)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	private async Task ShareDTCAsync()
	{
		if (HasDTCToDisplay && !IsBusy)
		{
			await Share.RequestAsync(ReportGenerator.CreateReport(ECUListFull.Where((IECU iECU) => iECU.IsSelected).ToList()));
		}
	}

	private async Task ExecuteClearDTCCommandAsync()
	{
		LifecycleLogger.LogFire("ExecuteClearDTCCommandAsync", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\DTCv2\\DTCv2Model.cs", 1164);
		if (IsBusy)
		{
			return;
		}
		if (IsResults || (_v3Enabled && _v3ResultsActive))
		{
			if (!HasDTCToDisplay)
			{
				await ReturnToSetupAsync();
				return;
			}
			string action_clear_found = Translate.GetString("dtc_ClearFoundDTC");
			string action_clear_full = Translate.GetString("dtc_ClearFullMode");
			string title = Translate.GetString("dtc_ClearFoundsQuestion");
			string cancel = Translate.GetString("common_Cancel");
			string mass_clear = Translate.GetString("codingDB_DtcClearInMostOfUnits_Name");
			string[] buttons = new string[2] { action_clear_found, action_clear_full };
			Page page = GetDtcPage();
			if (page == null)
			{
				return;
			}
			string text;
			try
			{
				text = await page.DisplayActionSheetCustom(title, cancel, null, buttons);
			}
			catch (Exception)
			{
				return;
			}
			if (GetDtcPage() != page || text == cancel || text == null)
			{
				return;
			}
			if (text == action_clear_full)
			{
				await ReturnToSetupAsync();
			}
			else if (text == action_clear_found)
			{
				if (!(await AskForDTCClearing()))
				{
					return;
				}
				List<IECU> list = ECUListFound.ToList();
				foreach (IECU item in list)
				{
					item.IsSelected = true;
				}
				await ClearDTC(list);
			}
			else if (text == mass_clear)
			{
				await VagMassClear();
			}
		}
		else
		{
			if (!IsSetup)
			{
				return;
			}
			Page dtcPage = GetDtcPage();
			if (dtcPage == null)
			{
				return;
			}
			if (!ECUListFull.Any((IECU iECU) => iECU.IsSelected))
			{
				try
				{
					await dtcPage.DisplayAlert(Translate.GetString("dtc_NoECUSelected_Title"), Translate.GetString("dtc_NoECUSelected_Text"), "OK");
					return;
				}
				catch
				{
					return;
				}
			}
			if (await AskForDTCClearing())
			{
				await ClearDTC(null);
			}
		}
	}

	private async Task VagMassClear()
	{
		if (!TryBeginOperation(out CancellationTokenSource operationCts))
		{
			return;
		}
		LifecycleLogger.LogFire("VagMassClear", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\DTCv2\\DTCv2Model.cs", 1353);
		CancellationToken token = operationCts.Token;
		IsResults = true;
		IsSetup = false;
		BadELMDetected = false;
		ECUListFound.Clear();
		try
		{
			await App.OBDReader.DebugWrite("\r\n[DTCv2VagMassClear]\r\n");
			if (!(await CheckAndRestoreECUConnection(token)))
			{
				return;
			}
			token.ThrowIfCancellationRequested();
			foreach (IECU item in ECUListFull)
			{
				item.Reset();
			}
			OBDRequest oBDRequest = new OBDRequest("3E80", "700", "", "", Repeat: false);
			OBDRequest oBDRequest2 = new OBDRequest("04", "700", "", "", Repeat: false);
			OBDRequest oBDRequest3 = new OBDRequest("14FFFFFF", "700", "", "", Repeat: false);
			App.OBDReader.ReplaceQueue(new OBDRequest[29]
			{
				oBDRequest2, oBDRequest, oBDRequest, oBDRequest, oBDRequest, oBDRequest, oBDRequest, oBDRequest, oBDRequest, oBDRequest,
				oBDRequest, oBDRequest, oBDRequest, oBDRequest, oBDRequest, oBDRequest, oBDRequest, oBDRequest, oBDRequest3, oBDRequest,
				oBDRequest, oBDRequest, oBDRequest, oBDRequest, oBDRequest, oBDRequest, oBDRequest, oBDRequest, oBDRequest
			});
			await App.OBDReader.WaitForCommandQueue();
			if (token.IsCancellationRequested)
			{
				return;
			}
			Page dtcPage = GetDtcPage();
			if (dtcPage == null)
			{
				return;
			}
			try
			{
				await dtcPage.DisplayAlert(Translate.GetString("dtc_DTCClearFinished_Title"), Translate.GetString("dtc_DTCClearFinished_Text"), "OK");
			}
			catch
			{
			}
		}
		catch (OperationCanceledException) when (token.IsCancellationRequested)
		{
		}
		finally
		{
			IsSetup = true;
			IsResults = false;
			EndOperation(operationCts);
		}
	}

	private bool TryBeginOperation(out CancellationTokenSource operationCts)
	{
		lock (_operationSync)
		{
			if (_disposed || cancellationTokenSource != null || IsBusy)
			{
				operationCts = null;
				return false;
			}
			operationCts = new CancellationTokenSource();
			cancellationTokenSource = operationCts;
		}
		IsBusy = true;
		IsCancelButtonEnabled = true;
		return true;
	}

	private void EndOperation(CancellationTokenSource operationCts)
	{
		bool flag;
		lock (_operationSync)
		{
			flag = cancellationTokenSource == operationCts;
			if (flag)
			{
				cancellationTokenSource = null;
			}
		}
		try
		{
			operationCts.Dispose();
		}
		catch
		{
		}
		if (flag)
		{
			IsCancelButtonEnabled = true;
			IsBusy = false;
		}
	}

	private void CancelCurrentOperation()
	{
		CancellationTokenSource cancellationTokenSource;
		lock (_operationSync)
		{
			cancellationTokenSource = this.cancellationTokenSource;
		}
		if (cancellationTokenSource == null)
		{
			return;
		}
		IsCancelButtonEnabled = false;
		try
		{
			cancellationTokenSource.Cancel();
		}
		catch (ObjectDisposedException)
		{
		}
	}

	private void RunCommandSafe(Func<Task> action, string operationName)
	{
		RunCommandSafeAsync(action, operationName);
	}

	private static async Task RunCommandSafeAsync(Func<Task> action, string operationName)
	{
		try
		{
			await action();
		}
		catch (OperationCanceledException)
		{
		}
		catch (Exception ex2)
		{
			LifecycleLogger.Log(ex2.ToString(), "RunCommandSafeAsync", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\DTCv2\\DTCv2Model.cs", 1673, writeToLog: true);
		}
	}

	private static Page? GetDtcPage()
	{
		return Shell.Current?.Navigation?.NavigationStack?.LastOrDefault((Page page) => page is DTCv3Setup || page is DTCv3Results);
	}

	private static EcuInfoPage? GetEcuInfoPage()
	{
		Shell current = Shell.Current;
		if (current == null)
		{
			return null;
		}
		INavigation navigation = current.Navigation;
		if (navigation == null)
		{
			return null;
		}
		IReadOnlyList<Page> navigationStack = navigation.NavigationStack;
		if (navigationStack == null)
		{
			return null;
		}
		return navigationStack.OfType<EcuInfoPage>().LastOrDefault();
	}

	private async Task ShareECUInfoAsync()
	{
		LifecycleLogger.LogFire("ShareECUInfoAsync", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\DTCv2\\DTCv2Model.cs", 1720);
		StringBuilder stringBuilder = new StringBuilder();
		foreach (IECU item in ECUListFound)
		{
			stringBuilder.AppendLine(item.Name);
			stringBuilder.AppendLine(item.ECUInfo);
			stringBuilder.AppendLine("--------------------");
		}
		await Share.RequestAsync(stringBuilder.ToString());
	}

	private async Task ReadECUInfo(List<IECU>? selectedECUs)
	{
		LifecycleLogger.LogFire("ReadECUInfo", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\DTCv2\\DTCv2Model.cs", 1736);
		if (IsBusy)
		{
			return;
		}
		if (!ECUListToDisplay.Any((IECU iECU3) => iECU3.IsSelected))
		{
			EcuInfoPage ecuInfoPage = GetEcuInfoPage();
			if (ecuInfoPage != null)
			{
				try
				{
					await ecuInfoPage.DisplayAlert(Translate.GetString("dtc_NoECUSelected_Title"), Translate.GetString("dtc_NoECUSelected_Text"), "OK");
				}
				catch
				{
				}
			}
		}
		else
		{
			if (!TryBeginOperation(out CancellationTokenSource operationCts))
			{
				return;
			}
			CancellationToken token = operationCts.Token;
			try
			{
				ECUInfoReport.Spans.Clear();
				OnPropertyChanged("ECUInfoReport");
				ECUListFound.Clear();
				HasDTCToDisplay = true;
				IsResults = true;
				BadELMDetected = false;
				IsSetup = false;
				await App.OBDReader.DebugWrite("\r\n[ECUInfov2Read]\r\n");
				if (!(await CheckAndRestoreECUConnection(token)))
				{
					return;
				}
				token.ThrowIfCancellationRequested();
				if (selectedECUs == null)
				{
					selectedECUs = ECUListToDisplay.Where((IECU iECU3) => iECU3.IsSelected).ToList();
				}
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("\r\n[Selected:");
				foreach (IECU selectedECU in selectedECUs)
				{
					stringBuilder.Append(selectedECU.Name);
					stringBuilder.Append(",");
				}
				stringBuilder.Append("]\r\n");
				await App.OBDReader.DebugWrite(Encoding.UTF8.GetBytes(stringBuilder.ToString()));
				token.ThrowIfCancellationRequested();
				foreach (IECU item in ECUListToDisplay)
				{
					item.Reset();
				}
				IECU iECU = selectedECUs.FirstOrDefault((IECU iECU3) => !string.IsNullOrEmpty(iECU3.RequestHeader));
				if (iECU != null)
				{
					iECU.TestELMDevice = true;
				}
				foreach (IECU selectedECU2 in selectedECUs)
				{
					selectedECU2.ECUInfo = "";
				}
				for (int i2 = 0; i2 < selectedECUs.Count; i2++)
				{
					token.ThrowIfCancellationRequested();
					IECU ecu = selectedECUs[i2];
					if (ecu.IsSelected)
					{
						StatusText = $"{i2 + 1}/{selectedECUs.Count}" + "\n" + ecu.Name;
						IECU iECU2 = ecu;
						iECU2.ECUInfo = await ecu.GetECUInformationReportAsync(token);
						if (!string.IsNullOrEmpty(ecu.ECUInfo))
						{
							ECUListFound.Add(ecu);
						}
						await MainThread.InvokeOnMainThreadAsync(() =>
						{
							OnPropertyChanged("ECUInfoReport");
						});
						if (token.IsCancellationRequested)
						{
							break;
						}
					}
				}
				if (!token.IsCancellationRequested)
				{
					List<IECU> list = ECUListToDisplay.Where((IECU iECU3) => iECU3.ECUExists).ToList();
					int[] value = list.Select((IECU iECU3) => iECU3.GetHashCode()).ToArray();
					SharedSettings.Current.DTCFoundECUs = JsonConvert.SerializeObject(value);
					foreach (IECU item2 in ECUListFull)
					{
						item2.IsSelected = list.Contains(item2);
					}
				}
				HasDTCToDisplay = ECUListFound.Count != 0;
			}
			catch (OperationCanceledException) when (token.IsCancellationRequested)
			{
			}
			finally
			{
				EndOperation(operationCts);
			}
		}
	}

	private async Task ReadDTC(List<IECU>? selectedECUs)
	{
		LifecycleLogger.LogFire("ReadDTC", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\DTCv2\\DTCv2Model.cs", 1863);
		if (IsBusy)
		{
			return;
		}
		if (!ECUListFull.Any((IECU iECU2) => iECU2.IsSelected))
		{
			Page dtcPage = GetDtcPage();
			if (dtcPage != null)
			{
				try
				{
					await dtcPage.DisplayAlert(Translate.GetString("dtc_NoECUSelected_Title"), Translate.GetString("dtc_NoECUSelected_Text"), "OK");
				}
				catch
				{
				}
			}
		}
		else
		{
			if (!TryBeginOperation(out CancellationTokenSource operationCts))
			{
				return;
			}
			CancellationToken token = operationCts.Token;
			IsCancelButtonEnabled = true;
			ECUListFound.Clear();
			PublishV3Groups();
			HasDTCToDisplay = true;
			IsResults = true;
			BadELMDetected = false;
			IsSetup = false;
			try
			{
				if (selectedECUs == null)
				{
					selectedECUs = ECUListToDisplay.Where((IECU iECU2) => iECU2.IsSelected).ToList();
				}
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("\r\n[Selected:");
				foreach (IECU selectedECU in selectedECUs)
				{
					stringBuilder.Append(selectedECU.Name);
					stringBuilder.Append(",");
				}
				stringBuilder.Append("]\r\n");
				await App.OBDReader.DebugWrite($"\r\n[DTCv2Read]\r\n[Selected:{stringBuilder}]\r\n");
				if (!(await CheckAndRestoreECUConnection(token)))
				{
					return;
				}
				token.ThrowIfCancellationRequested();
				foreach (IECU item in ECUListToDisplay)
				{
					item.Reset();
				}
				IECU iECU = selectedECUs.FirstOrDefault((IECU iECU2) => !string.IsNullOrEmpty(iECU2.RequestHeader));
				if (iECU != null)
				{
					iECU.TestELMDevice = true;
				}
				Action badELMDetectedAction = () =>
				{
					BadELMDetected = true;
				};
				switch (SharedSettings.Current.SelectedBrand)
				{
				case "Audi":
				case "Seat":
				case "Cupra":
				case "Skoda":
				case "Bentley":
				case "Porsche":
				case "Bugatti":
				case "Volkswagen":
					await App.OBDReader.DebugWrite("\r\n[DTCv2Read:VagUnpackStart]\r\n");
					token.ThrowIfCancellationRequested();
					StatusText = Translate.GetString("common_PleaseWait") + "\nUnpacking DTC database...";
					await Task.Run(() =>
					{
						ad.g();
					});
					token.ThrowIfCancellationRequested();
					StatusText = Translate.GetString("common_PleaseWait");
					await App.OBDReader.DebugWrite("\r\n[DTCv2Read:VagUnpackFinish]\r\n");
					break;
				}
				for (int i2 = 0; i2 < selectedECUs.Count; i2++)
				{
					token.ThrowIfCancellationRequested();
					IECU ecu = selectedECUs[i2];
					if (!ecu.IsSelected)
					{
						continue;
					}
					await App.OBDReader.DebugWrite($"\r\n[Reading ECU {i2}/{selectedECUs.Count}: {ecu.Name}: Start]\r\n");
					StatusText = $"{i2 + 1}/{selectedECUs.Count}" + "\n" + ecu.Name;
					await ecu.ReadDTCAsync(selectedECUs, badELMDetectedAction, token);
					await App.OBDReader.DebugWrite($"\r\n[Reading ECU {i2}/{selectedECUs.Count}: {ecu.Name}: Finish]\r\n");
					ecu.UpdateCollection();
					try
					{
						if ((_v3Enabled && (ecu.DTCCollection.Count > 0 || ecu.Count > 0)) || (!_v3Enabled && ecu.Count > 0))
						{
							if (!ECUListFound.Contains(ecu))
							{
								ECUListFound.Add(ecu);
							}
							PublishV3Groups();
						}
					}
					catch (Exception)
					{
					}
					if (token.IsCancellationRequested)
					{
						break;
					}
				}
				await App.OBDReader.DebugWrite("\r\n[DTCReadV2 Finished reading ECUs]\r\n");
				if (!token.IsCancellationRequested)
				{
					List<IECU> list = ECUListFull.Where((IECU iECU2) => iECU2.ECUExists).ToList();
					int[] value = list.Select((IECU iECU2) => iECU2.GetHashCode()).ToArray();
					SharedSettings.Current.DTCFoundECUs = JsonConvert.SerializeObject(value);
					foreach (IECU item2 in ECUListToDisplay)
					{
						item2.IsSelected = list.Contains(item2);
					}
				}
				PublishV3Groups();
				if (!_v3Enabled)
				{
					HasDTCToDisplay = ECUListFound.Count != 0;
				}
			}
			catch (OperationCanceledException) when (token.IsCancellationRequested)
			{
			}
			finally
			{
				try
				{
					ad.k();
				}
				catch
				{
				}
				EndOperation(operationCts);
			}
		}
	}

	private async Task ClearDTC(List<IECU>? selectedECUs)
	{
		if (!TryBeginOperation(out CancellationTokenSource operationCts))
		{
			return;
		}
		CancellationToken token = operationCts.Token;
		bool completed = false;
		IsResults = true;
		IsSetup = false;
		BadELMDetected = false;
		if (!_v3Enabled)
		{
			ECUListFound.Clear();
		}
		try
		{
			_ = 6;
			try
			{
				if (selectedECUs == null)
				{
					selectedECUs = ECUListToDisplay.Where((IECU iECU2) => iECU2.IsSelected).ToList();
				}
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("\r\n[Selected:");
				foreach (IECU selectedECU in selectedECUs)
				{
					stringBuilder.Append(selectedECU.Name);
					stringBuilder.Append(",");
				}
				stringBuilder.Append("]\r\n");
				await App.OBDReader.DebugWrite($"\r\n[DTCv2Clear:Start]\r\n[Selected:{stringBuilder}]\r\n");
				if (!(await CheckAndRestoreECUConnection(token)))
				{
					goto end_IL_00a2;
				}
				token.ThrowIfCancellationRequested();
				if (!_v3Enabled)
				{
					foreach (IECU item in ECUListToDisplay)
					{
						item.Reset();
					}
				}
				IECU iECU = selectedECUs.FirstOrDefault((IECU iECU2) => !string.IsNullOrEmpty(iECU2.RequestHeader));
				if (iECU != null)
				{
					iECU.TestELMDevice = true;
				}
				Action badELMDetectedAction = () =>
				{
					BadELMDetected = true;
				};
				for (int i2 = 0; i2 < selectedECUs.Count; i2++)
				{
					token.ThrowIfCancellationRequested();
					IECU ecu = selectedECUs[i2];
					if (ecu.IsSelected)
					{
						StatusText = $"{i2 + 1}/{selectedECUs.Count}" + "\n" + ecu.Name;
						ecu.Reset();
						await App.OBDReader.DebugWrite($"\r\n[Clearing ECU {i2}/{selectedECUs.Count}: {ecu.Name}: Start]\r\n");
						await ecu.ClearDTCAsync(selectedECUs, badELMDetectedAction, token);
						token.ThrowIfCancellationRequested();
						await App.OBDReader.DebugWrite($"\r\n[Clearing ECU {i2}/{selectedECUs.Count}: {ecu.Name}: Finish]\r\n");
						ecu.Reset();
						ECUListFound = new ObservableCollection<IECU>(ECUListFound.Where((IECU iECU2) => iECU2 != ecu));
						PublishV3Groups();
						if (!_v3Enabled)
						{
							HasDTCToDisplay = ECUListFound.Count > 0;
						}
					}
				}
				token.ThrowIfCancellationRequested();
				completed = true;
				await App.OBDReader.DebugWrite("\r\n[DTCv2Clear:Finished]\r\n");
				Page dtcPage = GetDtcPage();
				if (dtcPage != null)
				{
					try
					{
						await dtcPage.DisplayAlert(Translate.GetString("common_WARNING"), Translate.GetString("dtc_DTCClearFinished_Text"), "OK");
					}
					catch (Exception)
					{
					}
				}
				goto end_IL_007b;
				end_IL_00a2:;
			}
			catch (OperationCanceledException) when (token.IsCancellationRequested)
			{
				goto end_IL_007b;
			}
			end_IL_007b:;
		}
		finally
		{
			EndOperation(operationCts);
			if (completed && !_disposed && GetDtcPage() is DTCv3Results)
			{
				await ReturnToSetupAsync();
			}
			else if (!_v3Enabled && !(GetDtcPage() is DTCv3Results))
			{
				IsSetup = true;
				IsResults = false;
			}
		}
	}

	public async Task ClearDTCForOneECU(IECU ecu)
	{
		LifecycleLogger.LogFire("ClearDTCForOneECU", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\DTCv2\\DTCv2Model.cs", 2195);
		if (ecu == null || IsBusy)
		{
			return;
		}
		Page confirmationPage = GetDtcPage();
		if (confirmationPage == null)
		{
			return;
		}
		bool flag;
		try
		{
			flag = await confirmationPage.DisplayAlert(Translate.GetString("common_WARNING"), string.Format(Translate.GetString("dtc_ClearOneECUDTC"), ecu.Name), "OK", Translate.GetString("common_Cancel"));
		}
		catch
		{
			return;
		}
		if (!flag || GetDtcPage() != confirmationPage || !TryBeginOperation(out CancellationTokenSource operationCts))
		{
			return;
		}
		CancellationToken token = operationCts.Token;
		bool cleared = false;
		bool returnToSetup = false;
		IsResults = true;
		IsSetup = false;
		BadELMDetected = false;
		try
		{
			int num;
			_ = num - 1;
			_ = 5;
			try
			{
				await App.OBDReader.DebugWrite("\r\n[DTCv2ClearSingleECU:" + ecu.Name + "]\r\n");
				if (!(await CheckAndRestoreECUConnection(token)))
				{
					goto end_IL_01df;
				}
				token.ThrowIfCancellationRequested();
				StatusText = "Clearing 1/1\n" + ecu.Name;
				ecu.Reset();
				if (!string.IsNullOrEmpty(ecu.RequestHeader))
				{
					ecu.TestELMDevice = true;
				}
				await App.OBDReader.DebugWrite("\r\n[DTCv2ClearSingleECU:" + ecu.Name + ":Start]\r\n");
				await ecu.ClearDTCAsync(Array.Empty<IECU>(), () =>
				{
					BadELMDetected = true;
				}, token);
				token.ThrowIfCancellationRequested();
				await App.OBDReader.DebugWrite("\r\n[DTCv2ClearSingleECU:" + ecu.Name + ":Finish]\r\n");
				ecu.Reset();
				ECUListFound = new ObservableCollection<IECU>(ECUListFound.Where((IECU iECU) => iECU != ecu));
				PublishV3Groups();
				if (!_v3Enabled)
				{
					HasDTCToDisplay = ECUListFound.Count > 0;
				}
				cleared = true;
				returnToSetup = ECUListFound.Count == 0 && GetDtcPage() is DTCv3Results dTCv3Results && dTCv3Results.Model == this;
				Page dtcPage = GetDtcPage();
				if (dtcPage != null)
				{
					try
					{
						await dtcPage.DisplayAlert(Translate.GetString("dtc_DTCClearFinished_Title"), Translate.GetString("dtc_DTCClearFinished_Text"), "OK");
					}
					catch (Exception)
					{
					}
				}
				goto end_IL_01b8;
				end_IL_01df:;
			}
			catch (OperationCanceledException) when (token.IsCancellationRequested)
			{
				goto end_IL_01b8;
			}
			catch (Exception)
			{
				goto end_IL_01b8;
			}
			end_IL_01b8:;
		}
		finally
		{
			EndOperation(operationCts);
			if ((cleared & returnToSetup) && !_disposed)
			{
				await ReturnToSetupAsync();
			}
		}
	}

	private async Task<bool> AskForDTCClearing()
	{
		LifecycleLogger.LogFire("AskForDTCClearing", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\DTCv2\\DTCv2Model.cs", 2308);
		Page page = GetDtcPage();
		if (page == null)
		{
			return false;
		}
		try
		{
			return await page.DisplayAlert(Translate.GetString("common_WARNING"), Translate.GetString("dtc_OldStyle_CleanCodes_Text"), "OK", Translate.GetString("common_Cancel")) && GetDtcPage() == page;
		}
		catch (Exception)
		{
			return false;
		}
	}

	private void Cancel()
	{
		LifecycleLogger.LogFire("Cancel", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\DTCv2\\DTCv2Model.cs", 2344);
		App.OBDReader.DebugWrite("[DTCv2Model: Cancel requested]");
		CancelCurrentOperation();
	}

	private void BackToSetup()
	{
		LifecycleLogger.LogFire("BackToSetup", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\DTCv2\\DTCv2Model.cs", 2351);
		if (GetDtcPage() is DTCv3Results)
		{
			RunCommandSafe(ReturnToSetupAsync, "BackToSetup");
			return;
		}
		IsSetup = true;
		IsResults = false;
	}

	private async Task ReturnToSetupAsync()
	{
		if (_disposed)
		{
			return;
		}
		if (GetDtcPage() is DTCv3Results dTCv3Results)
		{
			if (dTCv3Results.Model == this)
			{
				SetV3ResultsActive(active: false);
				await AppNavigation.GoBackAsync();
				if (GetDtcPage() is DTCv3Setup dTCv3Setup && dTCv3Setup.Model == this)
				{
					IsSetup = true;
					IsResults = false;
				}
			}
		}
		else if (!_v3Enabled)
		{
			IsSetup = true;
			IsResults = false;
		}
	}

	private async Task BackToMainScreenAsync()
	{
		LifecycleLogger.LogFire("BackToMainScreenAsync", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\DTCv2\\DTCv2Model.cs", 2412);
		Page page = Shell.Current?.Navigation?.NavigationStack?.LastOrDefault();
		if (page is DTCv3Results)
		{
			await ReturnToSetupAsync();
		}
		else
		{
			if (!(page is DTCv3Setup) && !(page is EcuInfoPage))
			{
				return;
			}
			try
			{
				if (OperatingSystem.IsIOS())
				{
					IPlatformSpecificServiceIOS iOSService = PlatformHelper.IOSService;
					if (iOSService != null)
					{
						iOSService.PopGestureEnabled = true;
					}
				}
				await AppNavigation.GoBackAsync();
				Dispose();
			}
			catch (Exception)
			{
			}
		}
	}

	private async Task<bool> CheckAndRestoreECUConnection(CancellationToken token)
	{
		LifecycleLogger.LogFire("CheckAndRestoreECUConnection", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\DTCv2\\DTCv2Model.cs", 2441);
		token.ThrowIfCancellationRequested();
		StatusText = Translate.GetString("dtc_CheckingConnection");
		await App.OBDReader.DebugWrite("\r\n[CheckAndRestoreECUConnection: Start]\r\n");
		bool hasEcuConnection = await App.OBDReader.CheckECUConnectionWhileRunning();
		if (token.IsCancellationRequested)
		{
			return false;
		}
		await App.OBDReader.DebugWrite($"\r\n[CheckAndRestoreECUConnection: hasEcuConnection={hasEcuConnection}]\r\n");
		if (!hasEcuConnection)
		{
			StatusText = Translate.GetString("main_ECU_Connection") + " " + Translate.GetString("main_StatusConnecting");
			IsCancelButtonEnabled = false;
			await App.OBDReader.Stop("From DTCv2Mode/CheckAndRestoreECUConnection");
			if (token.IsCancellationRequested)
			{
				return false;
			}
			await App.OBDReader.DebugWrite("\r\n[CheckAndRestoreECUConnection: ReInitConnectionStart]\r\n");
			await App.OBDReader.ReinitializeConnectionToECU("DTCResults finishing queue #1633");
			if (token.IsCancellationRequested)
			{
				return false;
			}
			await App.OBDReader.DebugWrite("\r\n[CheckAndRestoreECUConnection: ReInitConnectionFinish]\r\n");
			IsCancelButtonEnabled = true;
			StatusText = Translate.GetString("main_ECU_Connection") + " " + Translate.GetString("main_StatusConnected");
		}
		else
		{
			StatusText = ActivityFrame.PLEASE_WAIT_TEXT;
		}
		if (token.IsCancellationRequested)
		{
			return false;
		}
		await App.OBDReader.DebugWrite("\r\n[CheckAndRestoreECUConnection: Finish]\r\n");
		return !token.IsCancellationRequested;
	}
}
