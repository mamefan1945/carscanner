using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using CarScannerMaui.Coding.DB.BMW;
using CarScannerMaui.Coding.DB.Nissan;
using CarScannerMaui.Coding.DB.Toyota;
using CarScannerMaui.Common;
using CarScannerMaui.Controls;
using CarScannerMaui.OBD2;
using CarScannerMaui.OBD2.PIDS;
using CarScannerMaui.PlatformAdapters;
using CarScannerMaui.Settings;
using LocalizationResourceManager.Maui;
using Microsoft.Maui;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Xaml.Internals;
using Microsoft.Maui.Graphics;

namespace CarScannerMaui.Pages;

[XamlFilePath("Pages\\TerminalPage.xaml")]
public class TerminalPage : AutoAdjustableContentPage
{
	private bool turnOnECUPingAfterFinish;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private CollectionView cv;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private CustomEntry entryCmd;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Button btnSend;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Button btnCancel;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ComplexAdViewV2 ad;

	public ObservableCollection<TerminalElement> Model { get; private set; } = new ObservableCollection<TerminalElement>();

	public static TerminalPage Instance { get; private set; }

	public TerminalPage()
	{
		LifecycleLogger.LogFire(".ctor", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\TerminalPage.xaml.cs", 18);
		InitializeComponent();
		ad.IsVisible = !SharedSettings.Current.AdsProductPurchased;
		Instance = this;
		turnOnECUPingAfterFinish = SharedSettings.Current.AlwaysPingECU;
		cv.ItemsSource = Model;
	}

	protected override bool OnBackButtonPressed()
	{
		LifecycleLogger.LogFire("OnBackButtonPressed", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\TerminalPage.xaml.cs", 36);
		Instance = null;
		SharedSettings.Current.AlwaysPingECU = turnOnECUPingAfterFinish;
		return base.OnBackButtonPressed();
	}

	protected override async void OnNavigatedTo(NavigatedToEventArgs args)
	{
		LifecycleLogger.LogFire("OnNavigatedTo", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\TerminalPage.xaml.cs", 44);
		App.OBDReader.CurrentMode = OBDDataReader.OBDModes.Terminal;
		await App.OBDReader.ClearRequestQueue();
	}

	protected override void OnNavigatingFrom(NavigatingFromEventArgs args)
	{
		LifecycleLogger.LogFire("OnNavigatingFrom", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\TerminalPage.xaml.cs", 51);
		App.OBDReader.NO_DATA_Counter = 0;
		App.OBDReader.CurrentMode = OBDDataReader.OBDModes.Universal;
	}

	internal void OnResponseReceived(string data, OBDRequest request)
	{
		if (request != null)
		{
			Model.Add(new TerminalElement
			{
				ElementType = TerminalElementTypes.Command,
				Text = request.Command
			});
		}
		string[] array = data.Split(new char[1] { '\r' }, StringSplitOptions.RemoveEmptyEntries);
		foreach (string text in array)
		{
			Model.Add(new TerminalElement
			{
				ElementType = TerminalElementTypes.Response,
				Text = text
			});
		}
		if (Model.Count % 10 == 0 || App.OBDReader.GetQueueCount() == 0)
		{
			cv.ScrollTo(Model.Count - 1, -1, ScrollToPosition.MakeVisible, animate: false);
		}
	}

	private async void btnSend_Clicked(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnSend_Clicked", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\TerminalPage.xaml.cs", 84);
		try
		{
			btnSend.IsEnabled = false;
			btnSend.IsVisible = false;
			btnCancel.IsVisible = true;
			btnCancel.IsEnabled = true;
			entryCmd.IsEnabled = false;
			turnOnECUPingAfterFinish = SharedSettings.Current.AlwaysPingECU;
			SharedSettings.Current.AlwaysPingECU = false;
			string text = await ParseInput(entryCmd.Text);
			if (string.IsNullOrEmpty(text))
			{
				return;
			}
			string[] array = text.Split(new char[1] { ';' }, StringSplitOptions.RemoveEmptyEntries);
			if (array.Length == 0)
			{
				return;
			}
			entryCmd.Text = "";
			entryCmd.Unfocus();
			PlatformHelper.CommonService.HideKeyboard();
			if (App.OBDSimulator.IsActive)
			{
				string[] array2 = array;
				foreach (string text2 in array2)
				{
					Model.Add(new TerminalElement
					{
						ElementType = TerminalElementTypes.Command,
						Text = text2
					});
					Model.Add(new TerminalElement
					{
						ElementType = TerminalElementTypes.Response,
						Text = "<<" + text2
					});
				}
				cv.ScrollTo(Model.Count - 1, -1, ScrollToPosition.MakeVisible, animate: false);
			}
			else
			{
				List<OBDRequest> list = array.Select((string cmd) => new OBDRequest(cmd, "", "", "", false, (IPID)null)).ToList();
				App.OBDReader.NO_DATA_Counter = list.Count * -1;
				App.OBDReader.ReplaceQueue(list);
				await App.OBDReader.WaitForCommandQueue();
				App.OBDReader.NO_DATA_Counter = 0;
			}
		}
		catch (Exception)
		{
		}
		finally
		{
			btnSend.IsEnabled = true;
			btnSend.IsVisible = true;
			btnCancel.IsVisible = false;
			btnCancel.IsEnabled = false;
			entryCmd.IsEnabled = true;
			SharedSettings.Current.AlwaysPingECU = turnOnECUPingAfterFinish;
		}
	}

	private async ValueTask<string> ParseInput(string cmd)
	{
		if (cmd.ToLowerInvariant().StartsWith("www:"))
		{
			try
			{
				string text = cmd.Split(new char[1] { ':' }, StringSplitOptions.RemoveEmptyEntries).Skip(1).First();
				string text2 = await HttpDownloader.Get("https://www.carscanner.info/terminal/" + text);
				if (!string.IsNullOrEmpty(text2))
				{
					return text2;
				}
			}
			catch (Exception)
			{
				return "";
			}
		}
		switch (cmd)
		{
		case "[TOYOTAFULL]":
		{
			Progress<string> progress2 = new Progress<string>((string data) =>
			{
				MainThread.BeginInvokeOnMainThread(() =>
				{
					OnResponseReceived(data, null);
				});
			});
			await new ToyotaUnitsDetector().ReadAllUnits(progress2);
			return "";
		}
		case "[NISSANFULL]":
		{
			Progress<string> progress = new Progress<string>((string data) =>
			{
				MainThread.BeginInvokeOnMainThread(() =>
				{
					OnResponseReceived(data, null);
				});
			});
			await new NissanUnitsDetector().ReadAllUnits(progress);
			return "";
		}
		case "[BMWFULL]":
		{
			Progress<string> progress3 = new Progress<string>((string data) =>
			{
				MainThread.BeginInvokeOnMainThread(() =>
				{
					OnResponseReceived(data, null);
				});
			});
			await new BMWUnitsDetector().ReadAllUnits(progress3);
			return "";
		}
		default:
			if (cmd.StartsWith('['))
			{
				List<string> builtInSequence = GetBuiltInSequence(cmd);
				return string.Join(';', builtInSequence);
			}
			return cmd;
		}
	}

	private List<string> GetBuiltInSequence(string cmd)
	{
		LifecycleLogger.LogFire("GetBuiltInSequence", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\TerminalPage.xaml.cs", 194);
		switch (cmd)
		{
		case "[TOYOTACAN]":
		{
			List<string> list = new List<string>();
			string[] array = new string[5] { "7E0", "7E1", "7C0", "7C4", "791" };
			string[] array2 = new string[69]
			{
				"40", "2A", "B5", "AD", "67", "E9", "B6", "41", "42", "E0",
				"90", "91", "93", "B9", "A1", "A2", "A4", "A7", "B8", "AB",
				"80", "83", "85", "8A", "8B", "8C", "8D", "DC", "DD", "DE",
				"C7", "70", "7C", "38", "36", "39", "3A", "2A", "44", "EC",
				"A5", "A6", "A8", "DB", "DA", "3B", "60", "02", "2C", "51",
				"4F", "B0", "5B", "52", "C8", "7A", "AE", "7B", "AC", "69",
				"26", "5F", "D3", "EB", "6D", "0F", "79", "F3", "0C"
			};
			string[] array3 = array;
			foreach (string text in array3)
			{
				string[] collection = $"ATAL;ATSH{text};ATCRA{CAN11bitHelper.GetPossibleResponseHeader(text, "Toyota", null)};ATFCSH{text};ATFCSD300010;ATFCSM1;3E;A803;ATCAF0;3000100000000000;3000100000000000;3000100000000000;ATCAF1;2100;1A80;1A81;1A8881;1A8800;".Split(new char[1] { ';' }, StringSplitOptions.RemoveEmptyEntries);
				list.AddRange(collection);
			}
			array3 = array2;
			foreach (string value in array3)
			{
				string[] collection2 = $"ATAL;ATSH750;ATCRA758;ATFCSH750;ATFCSD{value}300010;ATFCSM1;ATCEA{value};ATTA{value}3E;A803;ATCAF0;ATAL;{value}30001000000000;{value}30001000000000;{value}30001000000000;ATCAF1;2100;1A80;1A81;1A8881;1A8800;".Split(new char[1] { ';' }, StringSplitOptions.RemoveEmptyEntries);
				list.AddRange(collection2);
			}
			return list;
		}
		case "[GMDTC]":
			return "ATAT0;ATSTFF;ATCF7E8;ATCM7FF;A98112;A98112;ATSH7DF;ATCF7E8;ATCM7E0;A98112;A98112;ATSH101;A98112;A98112;ATCF643;A98112;A98112;ATCF640;A98112;A98112;ATCM7E0;ATFCSH7E0;ATFCSD300000;ATFCSM1;ATCF7E8;A98112;A98112;ATCM5FF;A98112;A98112;ATSH7E0;A98112;A98112;ATFCSH243;ATSH243;ATCF643;ATCM4FF;A98112;A98112;ATFCSH245;ATSH245;ATCF645;ATCM4FF;A98112;A98112;ATFCSH241;ATSH241;ATCF641;ATCM4FF;A98112;A98112;ATFCSH245;ATSH245;ATCF645;ATCM4FF;A98112;A98112;ATFCSH242;ATSH242;ATCF642;ATCM4FF;A98112;A98112;ATFCSH7E1;ATSH7E1;ATCF7E9;ATCM5FF;A98112;A98112;ATFCSH7E2;ATSH7E2;ATCF7EA;ATCM5FF;A98112;A98112;".Split(new char[1] { ';' }, StringSplitOptions.RemoveEmptyEntries).ToList();
		case "[HKCAN]":
			App.OBDReader.DebugWrite("\r\n[HKCAN]\r\n");
			return "ATSH7DF;0100;010C;0105;ATSH7E0;ATFCSH7E0;ATFCSD300000;ATFCSM1;2100;2101;2102;2103;2104;2105;2106;2107;2108;2109;210A;210B;210C;210D;210E;210F;2110;2111;2112;2113;2114;2115;2116;2117;2118;2119;211A;211B;211D;211F;2120;2121;2122;2123;2124;2125;2126;2127;2128;2129;21A0;2190;1A90;2172;21948001;21B0;21B3;21C0;22ED03;22E0F1;22ED94;211E;212B;22E000;22E001;22E002;22E003;22E004;22E005;22E006;22E007;22E008;22E009;22E017;22E019;22E021;22E00A;22E00D;22E00E;22E014;228520;22ED01;22ED02;22ED03;22ED04;22ED05;22ED06;22ED07;22ED27;22ED1F;22E0F2;22F190;22EDA2;22ED01;22ED02;22ED03;22ED04;22ED05;22ED06;22ED07;22ED08;22ED09;22ED0A;22ED0B;22ED0C;22ED0D;22ED0F;22ED11;22ED12;22ED13;22ED15;22ED17;22ED18;22ED19;22ED1A;22ED1B;22ED1C;22ED1D;22ED1E;22E010;22E011;22E012;22E013;22E016;22E01B;22E01D;22E01F;22E020;22E022;22E023;22E025;22E026;22E027;22E028;22E029;22E00B;22E00C;22E00F;22E015;22E02A;22E02C;22E02D;22ED10;22ED11;22ED14;22ED18;22E0F1;22ED94;22ED29;22E0F2;228520;228530;22851A;2285A2;1003;22E000;22E001;22E002;22E003;22E004;22E005;22E006;22E007;22E008;22E009;22E017;22E019;22E021;22E00A;22E00D;22E00E;22E014;228520;228520;228530;22851A;2285A2;ATSH7E1;ATFCSH7E1;ATFCSD300000;ATFCSM1;21A0;21A1;2201A0;2201A4;222081;222089;2201A4;1003;21A0;21A1;2201A0;2201A4;222081;222089;2201A4;2201A5;2201A6;ATSH7E5;ATFCSH7E5;ATFCSD300000;ATFCSM1;21C0;2201A1;1090;21C0;2201A1;ATSH7D4;ATFCSH7D4;ATFCSD300000;ATFCSM1;2101;220101;ATSH7D1;ATFCSH7D1;ATFCSD300000;ATFCSM1;2101;2102;22C101;22C104;22C105;22C102;22C103;22C100;224000;224001;224002;224003;220104;220201;ATSH7A0;ATFCSH7A0;ATFCSD300000;ATFCSM1;22C00B;1003;22C00B;22C00C;22C001;22C002;22C00D;22C00E;22C00F;ATSH7D6;ATFCSH7D6;ATFCSD300000;ATFCSM1;2106;ATSH740;ATFCSH740;ATFCSD300000;ATFCSM1;21C0;2201A1;1090;21C0;2201A1;2201A2;2201A3;ATSH7E4;ATFCSH7E4;ATFCSD300000;ATFCSM1;2100;2101;2102;2103;2104;2105;2106;2120;220101;220105;220106;220102;220103;22010A;22010C;1081;1003;1001;220104;220107;220108;22010B;220111;220114;220130;220131;220132;220133;220134;ATSH7C5;2101;ATSH794;2102;ATSH7E2;2100;2102;ATSH7E7;ATFCSH7E7;ATFCSD300000;ATFCSM1;2101;2102;2103;2104;2105;2106;2107;2108;2109;2110;2111;ATSH7C6;ATFCSH7C6;ATFCSD300000;ATFCSM1;22B002;2102;22B003;22B001;2101;212A;ATSH7B3;ATFCSH7B3;ATFCSD300000;ATFCSM1;220100;ATSH7B2;ATFCSH7B2;ATFCSD300000;ATFCSM1;2100;2101;220100".Split(new char[1] { ';' }, StringSplitOptions.RemoveEmptyEntries).ToList();
		case "[MBFULL]":
			return new string[817]
			{
				"ATSP6", "ATH1", "ATE1", "ATSH7E0", "ATFCSH7E0", "ATCRA7E8", "ATFCSD300828", "ATFCSM1", "10032", "10C02",
				"1A90", "220009", "22000B", "2104", "2103", "210A", "2105", "301601", "2102", "210D",
				"210E", "2108", "304F01", "2106", "2127", "2113", "2111", "2109", "306501", "306401",
				"2101", "302301", "302401", "302501", "302601", "2115", "301501", "302201", "302701", "210C",
				"304201", "304001", "21A3", "22B540", "22B542", "22B544", "22B548", "222044", "22202B", "22D044",
				"22D093", "222051", "22D010", "222018", "226430", "226432", "222027", "226250", "22640E", "222038",
				"222037", "226254", "226255", "22C001", "22C220", "22C003", "22C006", "22C007", "226221", "226220",
				"22622A", "222019", "222028", "224014", "226232", "22624B", "226242", "226241", "226233", "222030",
				"222032", "222040", "222039", "226162", "22D062", "226041", "226042", "226043", "226044", "226040",
				"22D049", "309201", "309001", "210F", "309601", "309701", "2126", "2121", "220201", "220220",
				"220200", "220400", "220410", "220420", "220163", "220164", "220165", "220166", "220168", "22016A",
				"22016B", "22016C", "22016D", "22016F", "220170", "220171", "220172", "220173", "220174", "220176",
				"22017A", "22017B", "22017E", "22017F", "220181", "220182", "220184", "220188", "220189", "22018A",
				"22018F", "220198", "22019A", "22019F", "2201A0", "2201A2", "2201A3", "2201A4", "2201A5", "2201A6",
				"2201C9", "2201D1", "2201D2", "2201DE", "2201E0", "2201E1", "2201E2", "2201EF", "2201F0", "2201F2",
				"2201F4", "2201F5", "2201FA", "2201FF", "220202", "220203", "220205", "220209", "22020A", "22020B",
				"220211", "220212", "220225", "220226", "220227", "22022B", "22022F", "220294", "220296", "220298",
				"220299", "22029A", "22029B", "221004", "22D011", "22D012", "22D013", "22D019", "22D01A", "22D01B",
				"22D053", "22D058", "22D05C", "22D087", "22D0A0", "22D0A1", "22D0A2", "22D0A3", "220330", "220332",
				"220364", "220365", "220366", "220368", "220369", "22036A", "22036B", "2203A1", "2203A2", "2203A3",
				"2203A5", "2203A8", "2201A7", "2201CF", "2201D7", "2201FB", "22020C", "22020D", "22020E", "22020F",
				"220210", "220292", "22D051", "2203BD", "2203C2", "22D05D", "220412", "220413", "221002", "222006",
				"222013", "222014", "222015", "22201C", "222024", "222026", "222029", "22202A", "22202C", "22202E",
				"22202F", "222035", "22203D", "22203E", "222046", "22400A", "22400D", "22400E", "224010", "22500A",
				"22500B", "22500D", "22500F", "225014", "225024", "225025", "225028", "22502B", "225030", "226008",
				"22600D", "22600E", "22601A", "22601F", "226038", "226051", "21A2", "30A601", "21A1", "21A5",
				"22D054", "22633D", "22633C", "226335", "226334", "222067", "22633B", "22633A", "222066", "222016",
				"225031", "222022", "226450", "22D022", "22D023", "224002", "224003", "22D052", "226088", "226087",
				"226428", "226056", "22605E", "226065", "2260A5", "2260A8", "2260BF", "2260C0", "2260DC", "2260F3",
				"2260F6", "2260F7", "22611D", "226149", "226152", "226163", "226170", "226172", "226175", "22619A",
				"2261FE", "226214", "226217", "226218", "226219", "22621A", "22621C", "22621D", "22625D", "22625E",
				"226262", "22630A", "22630E", "22631B", "22631C", "22631D", "226320", "226321", "226322", "226323",
				"226324", "226327", "226328", "22632F", "226331", "226332", "226333", "22635E", "226384", "226551",
				"226575", "226576", "226591", "226594", "226596", "226597", "226598", "2265A2", "2265A3", "2265A4",
				"2265A5", "2265A6", "2265A7", "2265A8", "2265A9", "2265AA", "2265AB", "2265AC", "2265AD", "2265AE",
				"2265AF", "2265B0", "2265B1", "2265B2", "2265B3", "2265B4", "2265B5", "2265B6", "2265B7", "2265B8",
				"2265B9", "2265BA", "2265BB", "2265BC", "2265BE", "2265BF", "2265C0", "2265C1", "2265C2", "2265C3",
				"2265C4", "2265C5", "2265C6", "2265C8", "2265CA", "2265CB", "2265CC", "226601", "226605", "226606",
				"22670A", "226713", "22D050", "3103032A", "22C330", "22C33B", "22C34E", "22C350", "22C351", "22C352",
				"22C353", "22C354", "22C356", "22C357", "22C358", "22C359", "22C35A", "22C35C", "22C35F", "22C360",
				"22C361", "22C363", "22C364", "22C365", "22C366", "22C367", "22C368", "22C36B", "22C36E", "22C382",
				"22C38C", "22C3DC", "22CD07", "22CD22", "22CD28", "22CD2A", "22CD2B", "22D04D", "22D04E", "22D05B",
				"22D060", "22D061", "22D081", "22D082", "310303A7", "222011", "220301", "220319", "220321", "220401",
				"220404", "221600", "221601", "221602", "221606", "221650", "221652", "221653", "221656", "222096",
				"222021", "224000", "224001", "224050", "224051", "224052", "224053", "226105", "226103", "225004",
				"225022", "222100", "222101", "222102", "222103", "222071", "222070", "222098", "224073", "22D031",
				"222023", "222077", "226351", "226132", "226353", "22D006", "22D034", "222079", "22D057", "222000",
				"222001", "223017", "226355", "22301E", "22301F", "224012", "226181", "226183", "222012", "222009",
				"222034", "222095", "222025", "22D066", "22C200", "22D048", "226402", "226382", "222053", "224040",
				"226509", "226504", "226505", "226506", "226503", "225002", "225001", "22D027", "225021", "225027",
				"226021", "226022", "226023", "226024", "226025", "226026", "222017", "222063", "222061", "22D005",
				"225029", "224005", "222007", "226000", "226001", "224067", "224065", "224066", "224064", "22D036",
				"22D037", "22D038", "22D039", "226182", "226184", "222062", "222049", "222010", "222008", "226271",
				"222045", "22201E", "2146", "217C", "2157", "2156", "2110", "2166", "216E", "2114",
				"2165", "217D", "2158", "2107", "215A", "215B", "2159", "2116", "2117", "2118",
				"2112", "210B", "217B", "22114601", "22112501", "22112601", "22110301", "22114001", "22111001", "22116701",
				"22110A01", "22110D01", "22110E01", "22115B01", "22115A01", "22115C01", "22111D01", "22111E01", "2211D101", "22111401",
				"22111301", "22114301", "22111701", "22111801", "22112B01", "22112C01", "22112D01", "22112E01", "22112F01", "22113001",
				"22113101", "22113201", "22116B01", "22116C01", "22111B01", "22111C01", "22112101", "22111F01", "22112201", "22112001",
				"22110601", "22116801", "22116901", "22110701", "22116A01", "22113301", "22113401", "22113501", "22113601", "22113701",
				"22113801", "22110C01", "22110401", "22110501", "22110201", "22110101", "22113F01", "22117301", "22117401", "22117201",
				"", "22111501", "22111601", "22116F01", "22111101", "22114201", "22111201", "22110B01", "216F", "305501",
				"2139", "213A", "2163", "217E", "305701", "214B", "214A", "305201", "215D", "211A",
				"2119", "2167", "2171", "211B", "2172", "2173", "215C", "211C", "226429", "226303",
				"226319", "226311", "226304", "226312", "226305", "226313", "226306", "226314", "226307", "226315",
				"226308", "226316", "22206F", "222069", "226329", "22207A", "222076", "226030", "226031", "226032",
				"226033", "226034", "226035", "222081", "22207C", "222080", "22207B", "222078", "22626B", "22626A",
				"22626E", "224039", "225120", "22D073", "222050", "225122", "22D111", "224011", "224013", "226154",
				"226153", "222135", "305601", "222004", "222005", "222020", "223013", "224022", "225015", "225045",
				"225051", "225058", "226068", "226090", "226091", "226496", "226702", "226711", "226724", "226726",
				"301001", "301101", "301201", "2142", "306801", "301B01", "2162", "22D094", "22D095", "2201A1",
				"301301", "2180", "2169", "2144", "216A", "303001", "303201", "222134", "222137", "222136",
				"222131", "222130", "222133", "222132", "222041", "226285", "226287", "226289", "222056", "222055",
				"22205A", "222059", "222064", "222058", "222057", "226472", "226474", "226470", "222123", "22C201",
				"222122", "222121", "22201D", "22201F", "226278", "225032", "226451", "226452", "226453", "226454",
				"226455", "226299", "22D001", "225105", "225101", "225100", "225103", "225102", "224015", "224021",
				"224016", "224019", "224033", "224017", "22D056", "226257", "226302", "22606D", "222119", "226089",
				"226425", "226427", "226109", "225011", "22D029", "22D026", "22D028", "226245", "222120", "222068",
				"22D03B", "22D108", "22205C", "22205B", "22D06F", "22D003", "226279", "226280", "226405", "226252",
				"22626C", "226275", "226273", "226274", "226272", "226277", "226276", "226431", "22D035", "224070",
				"226139", "222036", "22204C", "22D043", "22204A", "220101", "220100", "22B547", "22B541", "22B543",
				"22B545", "22B549", "ATFSCM1", "ATD", "ATE0", "ATH1", "ATS0"
			}.ToList();
		default:
			return new List<string> { "0100" };
		}
	}

	private void btnCancel_Clicked(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnCancel_Clicked", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\TerminalPage.xaml.cs", 353);
		btnSend.IsEnabled = true;
		btnSend.IsVisible = true;
		btnCancel.IsVisible = false;
		btnCancel.IsEnabled = false;
		App.OBDReader.ClearRequestQueue();
	}

	private void entryCmd_Completed(object sender, EventArgs e)
	{
		btnSend_Clicked(null, null);
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	[MemberNotNull("cv")]
	[MemberNotNull("entryCmd")]
	[MemberNotNull("btnSend")]
	[MemberNotNull("btnCancel")]
	[MemberNotNull("ad")]
	private void InitializeComponent()
	{
		TranslateExtension translateExtension = new TranslateExtension();
		StaticResourceExtension staticResourceExtension = new StaticResourceExtension();
		DataTemplate dataTemplate = new DataTemplate();
		CollectionView collectionView = new CollectionView();
		StaticResourceExtension staticResourceExtension2 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension3 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension = new AppThemeBindingExtension();
		StaticResourceExtension staticResourceExtension4 = new StaticResourceExtension();
		CustomEntry customEntry = new CustomEntry();
		StaticResourceExtension staticResourceExtension5 = new StaticResourceExtension();
		TranslateExtension translateExtension2 = new TranslateExtension();
		Button button = new Button();
		StaticResourceExtension staticResourceExtension6 = new StaticResourceExtension();
		TranslateExtension translateExtension3 = new TranslateExtension();
		Button button2 = new Button();
		Grid grid = new Grid();
		ComplexAdViewV2 complexAdViewV = new ComplexAdViewV2();
		Grid grid2 = new Grid();
		TerminalPage terminalPage;
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(terminalPage = this) ?? new NameScope());
		NameScope.SetNameScope(terminalPage, nameScope);
		grid2.transientNamescope = nameScope;
		collectionView.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("cv", (object)collectionView);
		if (collectionView.StyleId == null)
		{
			collectionView.StyleId = "cv";
		}
		grid.transientNamescope = nameScope;
		customEntry.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("entryCmd", (object)customEntry);
		if (customEntry.StyleId == null)
		{
			customEntry.StyleId = "entryCmd";
		}
		button.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnSend", (object)button);
		if (button.StyleId == null)
		{
			button.StyleId = "btnSend";
		}
		button2.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnCancel", (object)button2);
		if (button2.StyleId == null)
		{
			button2.StyleId = "btnCancel";
		}
		complexAdViewV.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("ad", (object)complexAdViewV);
		if (complexAdViewV.StyleId == null)
		{
			complexAdViewV.StyleId = "ad";
		}
		cv = collectionView;
		entryCmd = customEntry;
		btnSend = button;
		btnCancel = button2;
		ad = complexAdViewV;
		translateExtension.Text = "settingsRoot_Terminal";
		BindingBase binding = ((IMarkupExtension<BindingBase>)translateExtension).ProvideValue((IServiceProvider)null);
		terminalPage.SetBinding(Page.TitleProperty, binding);
		staticResourceExtension.Key = "PagePadding";
		StaticResourceExtension staticResourceExtension7 = new StaticResourceExtension
		{
			Key = "PagePadding"
		};
		XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
		Type? typeFromHandle = typeof(IProvideValueTarget);
		object[] array = new object[0 + 1];
		array[0] = terminalPage;
		object obj;
		xamlServiceProvider.Add(typeFromHandle, obj = new SimpleValueTargetProvider(array, Page.PaddingProperty, new NameScope[2] { nameScope, nameScope }, terminalPage));
		xamlServiceProvider.Add(typeof(IReferenceProvider), obj);
		xamlServiceProvider.Add(typeof(IRootObjectProvider), obj);
		xamlServiceProvider.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(11, 5)));
		object obj2 = staticResourceExtension7.ProvideValue(xamlServiceProvider);
		terminalPage.SetValue(Page.PaddingProperty, (obj2 == null || !typeof(BindingBase).IsAssignableFrom(obj2.GetType())) ? ((object)(Thickness)obj2) : obj2);
		grid2.SetValue(Grid.RowDefinitionsProperty, new RowDefinitionCollection(new RowDefinition(GridLength.Star), new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Auto)));
		grid2.SetValue(Grid.RowSpacingProperty, 5.0);
		collectionView.SetValue(Grid.RowProperty, 0);
		collectionView.SetValue(StructuredItemsView.ItemSizingStrategyProperty, ItemSizingStrategy.MeasureAllItems);
		NameScope _scope0 = nameScope;
		NameScope _scope1 = nameScope;
		NameScope _scope2 = nameScope;
		NameScope _scope3 = nameScope;
		NameScope _scope4 = nameScope;
		NameScope _scope5 = nameScope;
		NameScope _scope6 = nameScope;
		NameScope _scope7 = nameScope;
		NameScope _scope8 = nameScope;
		NameScope _scope9 = nameScope;
		NameScope _scope10 = nameScope;
		NameScope _scope11 = nameScope;
		NameScope _scope12 = nameScope;
		NameScope _scope13 = nameScope;
		NameScope _scope14 = nameScope;
		NameScope _scope15 = nameScope;
		NameScope _scope16 = nameScope;
		NameScope _scope17 = nameScope;
		NameScope _scope18 = nameScope;
		NameScope _scope19 = nameScope;
		NameScope _scope20 = nameScope;
		NameScope _scope21 = nameScope;
		NameScope _scope22 = nameScope;
		NameScope _scope23 = nameScope;
		NameScope _scope24 = nameScope;
		NameScope _scope25 = nameScope;
		NameScope _scope26 = nameScope;
		NameScope _scope27 = nameScope;
		NameScope _scope28 = nameScope;
		NameScope _scope29 = nameScope;
		NameScope _scope30 = nameScope;
		NameScope _scope31 = nameScope;
		NameScope _scope32 = nameScope;
		NameScope _scope33 = nameScope;
		NameScope _scope34 = nameScope;
		NameScope _scope35 = nameScope;
		NameScope _scope36 = nameScope;
		NameScope _scope37 = nameScope;
		NameScope _scope38 = nameScope;
		NameScope _scope39 = nameScope;
		NameScope _scope40 = nameScope;
		NameScope _scope41 = nameScope;
		NameScope _scope42 = nameScope;
		NameScope _scope43 = nameScope;
		NameScope _scope44 = nameScope;
		NameScope _scope45 = nameScope;
		NameScope _scope46 = nameScope;
		NameScope _scope47 = nameScope;
		NameScope _scope48 = nameScope;
		NameScope _scope49 = nameScope;
		NameScope _scope50 = nameScope;
		object[] array2 = new object[0 + 4];
		array2[0] = dataTemplate;
		array2[1] = collectionView;
		array2[2] = grid2;
		array2[3] = terminalPage;
		object[] parentValues = array2;
		TerminalPage root = terminalPage;
		dataTemplate.LoadTemplate = () =>
		{
			NameScope nameScope2 = _scope0;
			NameScope nameScope3 = _scope1;
			NameScope nameScope4 = _scope2;
			NameScope nameScope5 = _scope3;
			NameScope nameScope6 = _scope4;
			NameScope nameScope7 = _scope5;
			NameScope nameScope8 = _scope6;
			NameScope nameScope9 = _scope7;
			NameScope nameScope10 = _scope8;
			NameScope nameScope11 = _scope9;
			NameScope nameScope12 = _scope10;
			NameScope nameScope13 = _scope11;
			NameScope nameScope14 = _scope12;
			NameScope nameScope15 = _scope13;
			NameScope nameScope16 = _scope14;
			NameScope nameScope17 = _scope15;
			NameScope nameScope18 = _scope16;
			NameScope nameScope19 = _scope17;
			NameScope nameScope20 = _scope18;
			NameScope nameScope21 = _scope19;
			NameScope nameScope22 = _scope20;
			NameScope nameScope23 = _scope21;
			NameScope nameScope24 = _scope22;
			NameScope nameScope25 = _scope23;
			NameScope nameScope26 = _scope24;
			NameScope nameScope27 = _scope25;
			NameScope nameScope28 = _scope26;
			NameScope nameScope29 = _scope27;
			NameScope nameScope30 = _scope28;
			NameScope nameScope31 = _scope29;
			NameScope nameScope32 = _scope30;
			NameScope nameScope33 = _scope31;
			NameScope nameScope34 = _scope32;
			NameScope nameScope35 = _scope33;
			NameScope nameScope36 = _scope34;
			NameScope nameScope37 = _scope35;
			NameScope nameScope38 = _scope36;
			NameScope nameScope39 = _scope37;
			NameScope nameScope40 = _scope38;
			NameScope nameScope41 = _scope39;
			NameScope nameScope42 = _scope40;
			NameScope nameScope43 = _scope41;
			NameScope nameScope44 = _scope42;
			NameScope nameScope45 = _scope43;
			NameScope nameScope46 = _scope44;
			NameScope nameScope47 = _scope45;
			NameScope nameScope48 = _scope46;
			NameScope nameScope49 = _scope47;
			NameScope nameScope50 = _scope48;
			NameScope nameScope51 = _scope49;
			NameScope nameScope52 = _scope50;
			StaticResourceExtension staticResourceExtension13 = new StaticResourceExtension();
			BindingExtension bindingExtension = new BindingExtension();
			BindingExtension bindingExtension2 = new BindingExtension();
			Label label = new Label();
			NameScope nameScope53 = new NameScope();
			NameScope.SetNameScope(label, nameScope53);
			staticResourceExtension13.Key = "NormalFontSize";
			StaticResourceExtension staticResourceExtension14 = new StaticResourceExtension
			{
				Key = "NormalFontSize"
			};
			XamlServiceProvider xamlServiceProvider8 = new XamlServiceProvider();
			Type? typeFromHandle7 = typeof(IProvideValueTarget);
			int length;
			object[] array8 = new object[(length = parentValues.Length) + 1];
			Array.Copy(parentValues, 0, array8, 1, length);
			array8[0] = label;
			object obj11;
			xamlServiceProvider8.Add(typeFromHandle7, obj11 = new SimpleValueTargetProvider(array8, Label.FontSizeProperty, new NameScope[6] { nameScope53, nameScope53, nameScope15, nameScope11, nameScope8, nameScope2 }, root));
			xamlServiceProvider8.Add(typeof(IReferenceProvider), obj11);
			xamlServiceProvider8.Add(typeof(IRootObjectProvider), obj11);
			xamlServiceProvider8.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(21, 25)));
			object obj12 = staticResourceExtension14.ProvideValue(xamlServiceProvider8);
			label.SetValue(Label.FontSizeProperty, (obj12 == null || !typeof(BindingBase).IsAssignableFrom(obj12.GetType())) ? ((object)(double)obj12) : obj12);
			bindingExtension.Mode = BindingMode.OneTime;
			bindingExtension.Path = "Text";
			bindingExtension.TypedBinding = new TypedBinding<TerminalElement, string>((TerminalElement P_0) => (P_0 != null) ? (P_0.Text, true) : default((string, bool)), null, null);
			bindingExtension.TypedBinding.Mode = bindingExtension.Mode;
			bindingExtension.TypedBinding.Converter = bindingExtension.Converter;
			bindingExtension.TypedBinding.ConverterParameter = bindingExtension.ConverterParameter;
			bindingExtension.TypedBinding.StringFormat = bindingExtension.StringFormat;
			bindingExtension.TypedBinding.Source = bindingExtension.Source;
			bindingExtension.TypedBinding.UpdateSourceEventName = bindingExtension.UpdateSourceEventName;
			bindingExtension.TypedBinding.FallbackValue = bindingExtension.FallbackValue;
			bindingExtension.TypedBinding.TargetNullValue = bindingExtension.TargetNullValue;
			BindingBase typedBinding = bindingExtension.TypedBinding;
			label.SetBinding(Label.TextProperty, typedBinding);
			bindingExtension2.Path = "Color";
			bindingExtension2.TypedBinding = new TypedBinding<TerminalElement, Color>((TerminalElement P_0) => (P_0 != null) ? (P_0.Color, true) : default((Color, bool)), null, new Tuple<Func<TerminalElement, object>, string>[1]
			{
				new Tuple<Func<TerminalElement, object>, string>((TerminalElement P_0) => P_0, "Color")
			});
			bindingExtension2.TypedBinding.Mode = bindingExtension2.Mode;
			bindingExtension2.TypedBinding.Converter = bindingExtension2.Converter;
			bindingExtension2.TypedBinding.ConverterParameter = bindingExtension2.ConverterParameter;
			bindingExtension2.TypedBinding.StringFormat = bindingExtension2.StringFormat;
			bindingExtension2.TypedBinding.Source = bindingExtension2.Source;
			bindingExtension2.TypedBinding.UpdateSourceEventName = bindingExtension2.UpdateSourceEventName;
			bindingExtension2.TypedBinding.FallbackValue = bindingExtension2.FallbackValue;
			bindingExtension2.TypedBinding.TargetNullValue = bindingExtension2.TargetNullValue;
			BindingBase typedBinding2 = bindingExtension2.TypedBinding;
			label.SetBinding(Label.TextColorProperty, typedBinding2);
			return label;
		};
		collectionView.SetValue(ItemsView.ItemTemplateProperty, dataTemplate);
		grid2.Children.Add(collectionView);
		grid.SetValue(Grid.RowProperty, 1);
		grid.SetValue(Grid.ColumnDefinitionsProperty, new ColumnDefinitionCollection(new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Auto)));
		grid.SetValue(Grid.ColumnSpacingProperty, 5.0);
		customEntry.SetValue(Grid.ColumnProperty, 0);
		staticResourceExtension2.Key = "DarkSurface";
		StaticResourceExtension staticResourceExtension8 = new StaticResourceExtension
		{
			Key = "DarkSurface"
		};
		XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
		Type? typeFromHandle2 = typeof(IProvideValueTarget);
		object[] array3 = new object[0 + 5];
		array3[0] = appThemeBindingExtension;
		array3[1] = customEntry;
		array3[2] = grid;
		array3[3] = grid2;
		array3[4] = terminalPage;
		object obj3;
		xamlServiceProvider2.Add(typeFromHandle2, obj3 = new SimpleValueTargetProvider(array3, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, terminalPage));
		xamlServiceProvider2.Add(typeof(IReferenceProvider), obj3);
		xamlServiceProvider2.Add(typeof(IRootObjectProvider), obj3);
		xamlServiceProvider2.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(34, 17)));
		object dark = staticResourceExtension8.ProvideValue(xamlServiceProvider2);
		appThemeBindingExtension.Dark = dark;
		staticResourceExtension3.Key = "LightSurface";
		StaticResourceExtension staticResourceExtension9 = new StaticResourceExtension
		{
			Key = "LightSurface"
		};
		XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
		Type? typeFromHandle3 = typeof(IProvideValueTarget);
		object[] array4 = new object[0 + 5];
		array4[0] = appThemeBindingExtension;
		array4[1] = customEntry;
		array4[2] = grid;
		array4[3] = grid2;
		array4[4] = terminalPage;
		object obj4;
		xamlServiceProvider3.Add(typeFromHandle3, obj4 = new SimpleValueTargetProvider(array4, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, terminalPage));
		xamlServiceProvider3.Add(typeof(IReferenceProvider), obj4);
		xamlServiceProvider3.Add(typeof(IRootObjectProvider), obj4);
		xamlServiceProvider3.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(34, 17)));
		object light = staticResourceExtension9.ProvideValue(xamlServiceProvider3);
		appThemeBindingExtension.Light = light;
		XamlServiceProvider xamlServiceProvider4 = new XamlServiceProvider();
		xamlServiceProvider4.Add(typeof(IProvideValueTarget), new ValueTargetProvider(customEntry, VisualElement.BackgroundProperty));
		xamlServiceProvider4.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(34, 17)));
		BindingBase binding2 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension).ProvideValue((IServiceProvider)xamlServiceProvider4);
		customEntry.SetBinding(VisualElement.BackgroundProperty, binding2);
		customEntry.Completed += terminalPage.entryCmd_Completed;
		staticResourceExtension4.Key = "NormalFontSize";
		StaticResourceExtension staticResourceExtension10 = new StaticResourceExtension
		{
			Key = "NormalFontSize"
		};
		XamlServiceProvider xamlServiceProvider5 = new XamlServiceProvider();
		Type? typeFromHandle4 = typeof(IProvideValueTarget);
		object[] array5 = new object[0 + 4];
		array5[0] = customEntry;
		array5[1] = grid;
		array5[2] = grid2;
		array5[3] = terminalPage;
		object obj5;
		xamlServiceProvider5.Add(typeFromHandle4, obj5 = new SimpleValueTargetProvider(array5, Entry.FontSizeProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, terminalPage));
		xamlServiceProvider5.Add(typeof(IReferenceProvider), obj5);
		xamlServiceProvider5.Add(typeof(IRootObjectProvider), obj5);
		xamlServiceProvider5.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(37, 17)));
		object obj6 = staticResourceExtension10.ProvideValue(xamlServiceProvider5);
		customEntry.SetValue(Entry.FontSizeProperty, (obj6 == null || !typeof(BindingBase).IsAssignableFrom(obj6.GetType())) ? ((object)(double)obj6) : obj6);
		customEntry.SetValue(Entry.ReturnTypeProperty, ReturnType.Send);
		grid.Children.Add(customEntry);
		button.SetValue(Grid.ColumnProperty, 1);
		button.Clicked += terminalPage.btnSend_Clicked;
		staticResourceExtension5.Key = "ConnectButtonStyle";
		StaticResourceExtension staticResourceExtension11 = new StaticResourceExtension
		{
			Key = "ConnectButtonStyle"
		};
		XamlServiceProvider xamlServiceProvider6 = new XamlServiceProvider();
		Type? typeFromHandle5 = typeof(IProvideValueTarget);
		object[] array6 = new object[0 + 4];
		array6[0] = button;
		array6[1] = grid;
		array6[2] = grid2;
		array6[3] = terminalPage;
		object obj7;
		xamlServiceProvider6.Add(typeFromHandle5, obj7 = new SimpleValueTargetProvider(array6, VisualElement.StyleProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, terminalPage));
		xamlServiceProvider6.Add(typeof(IReferenceProvider), obj7);
		xamlServiceProvider6.Add(typeof(IRootObjectProvider), obj7);
		xamlServiceProvider6.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(43, 17)));
		object obj8 = staticResourceExtension11.ProvideValue(xamlServiceProvider6);
		button.SetValue(VisualElement.StyleProperty, (obj8 == null || !typeof(BindingBase).IsAssignableFrom(obj8.GetType())) ? obj8 : obj8);
		translateExtension2.Text = "terminal_Send";
		BindingBase binding3 = ((IMarkupExtension<BindingBase>)translateExtension2).ProvideValue((IServiceProvider)null);
		button.SetBinding(Button.TextProperty, binding3);
		grid.Children.Add(button);
		button2.SetValue(Grid.ColumnProperty, 1);
		button2.Clicked += terminalPage.btnCancel_Clicked;
		button2.SetValue(VisualElement.IsVisibleProperty, new VisibilityConverter().ConvertFromInvariantString("False"));
		staticResourceExtension6.Key = "DangerButtonStyle";
		StaticResourceExtension staticResourceExtension12 = new StaticResourceExtension
		{
			Key = "DangerButtonStyle"
		};
		XamlServiceProvider xamlServiceProvider7 = new XamlServiceProvider();
		Type? typeFromHandle6 = typeof(IProvideValueTarget);
		object[] array7 = new object[0 + 4];
		array7[0] = button2;
		array7[1] = grid;
		array7[2] = grid2;
		array7[3] = terminalPage;
		object obj9;
		xamlServiceProvider7.Add(typeFromHandle6, obj9 = new SimpleValueTargetProvider(array7, VisualElement.StyleProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, terminalPage));
		xamlServiceProvider7.Add(typeof(IReferenceProvider), obj9);
		xamlServiceProvider7.Add(typeof(IRootObjectProvider), obj9);
		xamlServiceProvider7.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(50, 17)));
		object obj10 = staticResourceExtension12.ProvideValue(xamlServiceProvider7);
		button2.SetValue(VisualElement.StyleProperty, (obj10 == null || !typeof(BindingBase).IsAssignableFrom(obj10.GetType())) ? obj10 : obj10);
		translateExtension3.Text = "common_Cancel";
		BindingBase binding4 = ((IMarkupExtension<BindingBase>)translateExtension3).ProvideValue((IServiceProvider)null);
		button2.SetBinding(Button.TextProperty, binding4);
		grid.Children.Add(button2);
		grid2.Children.Add(grid);
		complexAdViewV.SetValue(Grid.RowProperty, 2);
		grid2.Children.Add(complexAdViewV);
		terminalPage.SetValue(ContentPage.ContentProperty, grid2);
	}
}
