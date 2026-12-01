using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using CarScannerMaui.Coding.DB;
using CarScannerMaui.Common;
using CarScannerMaui.OBD2;
using CarScannerMaui.OBD2.PIDS;
using CarScannerMaui.Settings;
using CarScannerMaui.ViewModels;
using Microsoft.Maui.ApplicationModel;

namespace CarScannerMaui.DTC;

internal static class DTCWorker
{
	internal static string[] OBD_DTC = new string[5] { "_03", "_03", "_07", "_07", "_0A" };

	internal static readonly string[] NC2_DTC = new string[1] { "_A3" };

	internal static string[] OBD_CLEAR = new string[3] { "04", "04", "04" };

	internal static string[] DTC_PIDS = new string[17]
	{
		"_1800FF00", "_1802FF00", "_1802FFFF", "_1800FFFF", "_18FF00", "_17FF00", "_13FF00", "_1902AF", "_1902AC", "_19028D",
		"_190223", "_190278", "_190208", "_190FAC", "_190F8D", "_190F23", "_19D2FF00"
	};

	internal static string[] CLEAR_DTC = new string[4] { "14", "14FF00", "14FFFF", "14FFFFFF" };

	public static OBDRequest[] GetRequestsFromStringSequence(IEnumerable<string> sequence)
	{
		List<string> list = new List<string>(sequence);
		List<PID> pids = new List<PID>();
		List<OBDRequest> list2 = new List<OBDRequest>(sequence.Count());
		for (int num = 0; num < list.Count; num++)
		{
			bool flag = false;
			string text = list[num];
			string command = text;
			if (text.StartsWith("_", StringComparison.Ordinal))
			{
				command = text.Substring(1);
				flag = true;
			}
			OBDRequest oBDRequest = new OBDRequest(command, Repeat: false, pids);
			oBDRequest.DoNotDecode = !flag;
			list2.Add(oBDRequest);
		}
		return list2.ToArray();
	}

	public static async Task Start(IEnumerable<OBDRequest> sequence, bool do_decode, IProgress<string> progress)
	{
		await Task.Run(() =>
		{
			DescriptionLoader.ResetCache();
			DescriptionLoader.PreloadDescriptionsForBrand(string.IsNullOrEmpty(SharedSettings.Current.BrandForDTC) ? SharedSettings.Current.SelectedBrand : SharedSettings.Current.BrandForDTC);
		});
		progress.Report("Clearing queue...");
		await App.OBDReader.ClearRequestQueue();
		progress.Report("Checking connection to ECU...");
		App.OBDReader.CurrentMode = OBDDataReader.OBDModes.Universal;
		if (!(await App.OBDReader.CheckECUConnectionWhileRunning()))
		{
			await App.OBDReader.Stop("DTCWorker Start, No ECU connection");
			progress.Report("No ECU connection, trying to reconnect...");
			await App.OBDReader.ReinitializeConnectionToECU("DTCWorker:Start #65");
			progress.Report("ECU connected...");
		}
		App.OBDReader.CurrentMode = OBDDataReader.OBDModes.ReadDTC;
		progress.Report("Replacing queue...");
		SetCheckLengthForRequests(sequence);
		App.OBDReader.ReplaceQueue(sequence);
		progress.Report("Replaced queue...");
		await Task.Delay(300);
	}

	private static void SetCheckLengthForRequests(IEnumerable<OBDRequest> sequence)
	{
		foreach (OBDRequest item in sequence)
		{
			if (item.Command != null && !item.Command.ToUpperInvariant().StartsWith("AT"))
			{
				item.CheckLength = true;
			}
		}
	}

	public static OBDRequest[] GetProfileSequence(string sequence, bool read)
	{
		if (string.IsNullOrEmpty(sequence))
		{
			return GetBrandSequence(read);
		}
		try
		{
			if (App.OBDReader.CurrentELMFormat == ELMFormat.CAN11bit && sequence.Contains("[CAN11]") && sequence.Contains("[/CAN11]"))
			{
				sequence = GetSubstringBetweenTwoStrings(sequence, "[CAN11]", "[/CAN11]");
			}
			else if (App.OBDReader.CurrentELMFormat == ELMFormat.CAN29bit && sequence.Contains("[CAN29]") && sequence.Contains("[/CAN29]"))
			{
				sequence = GetSubstringBetweenTwoStrings(sequence, "[CAN29START]", "[CAN29END]");
			}
			else if (App.OBDReader.CurrentELMFormat == ELMFormat.KWP && sequence.Contains("[KWP]") && sequence.Contains("[/KWP]"))
			{
				sequence = GetSubstringBetweenTwoStrings(sequence, "[KWP]", "[/KWP]");
			}
			else if (sequence.Contains("[CAN11]") || sequence.Contains("[CAN29]") || sequence.Contains("[KWP]"))
			{
				sequence = "";
			}
			return GetRequestsFromStringSequence(sequence.Split(new char[2] { ';', '\\' }, StringSplitOptions.RemoveEmptyEntries));
		}
		catch (Exception)
		{
			return new OBDRequest[0];
		}
	}

	private static OBDRequest[] GetRequestsFromPattern(string before_pattern, string after_pattern, string[] commands, string[] headers, bool do_decode)
	{
		List<PID> pids = new List<PID>(0);
		string[] array = new string[0];
		List<OBDRequest> list = new List<OBDRequest>();
		foreach (string text in headers)
		{
			string[] array2 = null;
			if (string.IsNullOrEmpty(before_pattern))
			{
				array2 = new string[0];
			}
			else
			{
				array2 = ((!before_pattern.Contains("{0}")) ? before_pattern.Split(new char[2] { ';', '\\' }, StringSplitOptions.RemoveEmptyEntries) : string.Format(before_pattern, text).Split(new char[2] { ';', '\\' }, StringSplitOptions.RemoveEmptyEntries));
			}
			string[] array3 = null;
			if (string.IsNullOrEmpty(after_pattern))
			{
				array3 = new string[0];
			}
			else
			{
				array3 = ((!after_pattern.Contains("{0}")) ? after_pattern.Split(new char[2] { ';', '\\' }, StringSplitOptions.RemoveEmptyEntries) : string.Format(after_pattern, text).Split(new char[2] { ';', '\\' }, StringSplitOptions.RemoveEmptyEntries));
			}
			for (int num2 = 0; num2 < commands.Length; num2++)
			{
				if (num2 == 0 && commands.Length == 1)
				{
					OBDRequest item = new OBDRequest(commands[num2], text, array2, array3, Repeat: false, pids)
					{
						DoNotDecode = !do_decode
					};
					list.Add(item);
				}
				else if (num2 == 0)
				{
					OBDRequest item2 = new OBDRequest(commands[num2], text, array2, array, Repeat: false, pids)
					{
						DoNotDecode = !do_decode
					};
					list.Add(item2);
				}
				else if (num2 == commands.Length - 1)
				{
					OBDRequest item3 = new OBDRequest(commands[num2], text, array, array3, Repeat: false, pids)
					{
						DoNotDecode = !do_decode
					};
					list.Add(item3);
				}
				else
				{
					OBDRequest item4 = new OBDRequest(commands[num2], text, array, array, Repeat: false, pids)
					{
						DoNotDecode = !do_decode
					};
					list.Add(item4);
				}
			}
		}
		return list.ToArray();
	}

	private static OBDRequest[] GetRequestsFromPatternWithCRA(string before_pattern, string after_pattern, string[] commands, string[] headers, bool do_decode, Func<string, string> responseHeaderFunction)
	{
		List<PID> pids = new List<PID>(0);
		_ = new string[0];
		List<OBDRequest> list = new List<OBDRequest>();
		foreach (string text in headers)
		{
			string arg = responseHeaderFunction(text);
			string[] array = null;
			if (string.IsNullOrEmpty(before_pattern))
			{
				array = new string[0];
			}
			else if (before_pattern.Contains("{0}") && before_pattern.Contains("{1}"))
			{
				array = string.Format(before_pattern, text, arg).Split(new char[2] { ';', '\\' }, StringSplitOptions.RemoveEmptyEntries);
			}
			else
			{
				array = ((!before_pattern.Contains("{0}")) ? before_pattern.Split(new char[2] { ';', '\\' }, StringSplitOptions.RemoveEmptyEntries) : string.Format(before_pattern, text).Split(new char[2] { ';', '\\' }, StringSplitOptions.RemoveEmptyEntries));
			}
			string[] array2 = null;
			if (string.IsNullOrEmpty(after_pattern))
			{
				array2 = new string[0];
			}
			else if (before_pattern.Contains("{0}") && before_pattern.Contains("{1}"))
			{
				array2 = string.Format(after_pattern, text, arg).Split(new char[2] { ';', '\\' }, StringSplitOptions.RemoveEmptyEntries);
			}
			else
			{
				array2 = ((!after_pattern.Contains("{0}")) ? after_pattern.Split(new char[2] { ';', '\\' }, StringSplitOptions.RemoveEmptyEntries) : string.Format(after_pattern, text).Split(new char[2] { ';', '\\' }, StringSplitOptions.RemoveEmptyEntries));
			}
			for (int num2 = 0; num2 < commands.Length; num2++)
			{
				OBDRequest item = new OBDRequest(commands[num2], text, array, array2, Repeat: false, pids)
				{
					DoNotDecode = !do_decode,
					ELMFormat = ELMFormat.CAN11bit
				};
				list.Add(item);
			}
		}
		return list.ToArray();
	}

	public static void Request_ResponseReceivedCheckForNR78(OBDRequest request, string data)
	{
		try
		{
			string value = "7F" + request.Command.Substring(0, 2) + "78";
			if (data.IndexOf(value) < 0)
			{
				return;
			}
			data = OBDDataReader.FilterHexAndNewLineOnly(data);
			if (data.Split(new char[2] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries).Length == 1)
			{
				string[] array = new string[request.BeforeCommands.Length + 2];
				Array.Copy(request.BeforeCommands, array, request.BeforeCommands.Length);
				array[^2] = "ATAT0";
				array[^1] = "ATSTFF";
				string[] array2 = new string[request.AfterCommands.Length + 2];
				Array.Copy(request.AfterCommands, array2, request.AfterCommands.Length);
				array2[^2] = "ATAT" + SharedSettings.Current.AdaptiveTimings;
				string text = SharedSettings.Current.GetATST();
				if (string.IsNullOrEmpty(text))
				{
					text = "32";
				}
				array2[^1] = "ATST" + text;
				OBDRequest item = new OBDRequest(request.Command, request.Header, array, array2, Repeat: false)
				{
					DoNotDecode = request.DoNotDecode,
					ELMFormat = request.ELMFormat,
					Payload = request.Payload,
					FailCounter = request.FailCounter,
					OBDMode = OBDDataReader.OBDModes.ReadDTC
				};
				List<OBDRequest> queueCopy = App.OBDReader.GetQueueCopy();
				queueCopy.Insert(0, item);
				App.OBDReader.ReplaceQueue(queueCopy);
			}
		}
		catch (Exception)
		{
		}
	}

	private static OBDRequest[] GetBrandSequence(bool read)
	{
		try
		{
			List<PID> empty_pids = new List<PID>(0);
			switch (SharedSettings.Current.SelectedBrand)
			{
			case "Mitsubishi":
			{
				if (App.OBDReader.CurrentELMFormat != ELMFormat.CAN11bit)
				{
					break;
				}
				if (read)
				{
					string before_pattern13 = "ATFCSH{0};ATFCSD300005;ATFCSM1;1092";
					string before_pattern14 = "ATFCSH{0};ATFCSD300005;ATFCSM1;ATCRA{1};1092";
					string after_pattern13 = "1081";
					string[] headers13 = new string[23]
					{
						"718", "71A", "724", "72A", "73A", "773", "784", "786", "78A", "78C",
						"790", "792", "79E", "7A0", "7A2", "7A4", "7A6", "7AA", "7B5", "7B6",
						"688", "6A0", "773"
					};
					string[] headers14 = new string[2] { "7E0", "7E1" };
					string[] array12 = new string[1] { "1800FF00" };
					OBDRequest[] requestsFromPattern7 = GetRequestsFromPattern(before_pattern13, after_pattern13, array12, headers14, read);
					OBDRequest[] requestsFromPatternWithCRA7 = GetRequestsFromPatternWithCRA(before_pattern14, after_pattern13, array12, headers13, read, (string req_header) => int.TryParse(req_header, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var result) ? (result + 1).ToString("X3") : "");
					List<OBDRequest> list17 = new List<OBDRequest>();
					list17.Add(new OBDRequest("ATSH7DF", false, (PID)null)
					{
						DoNotDecode = !read
					});
					list17.AddRange(OBD_DTC.Select((string text5) => new OBDRequest(text5.Substring(1), Repeat: false)
					{
						DoNotDecode = !read
					}));
					list17.AddRange(array12.Select((string command) => new OBDRequest(command, Repeat: false, empty_pids)
					{
						DoNotDecode = !read
					}));
					list17.AddRange(requestsFromPattern7);
					list17.Add(ATFCTestRequest());
					list17.AddRange(requestsFromPatternWithCRA7);
					list17.AddRange(GetRestoreConnectionCommands());
					return list17.ToArray();
				}
				string before_pattern15 = "ATFCSH{0};ATFCSD300005;ATFCSM1;ATCRA{1};1092";
				string after_pattern14 = "1081";
				string[] headers15 = new string[22]
				{
					"7E0", "7E1", "718", "71A", "724", "72A", "73A", "773", "784", "786",
					"78A", "78C", "790", "792", "79E", "7A0", "7A2", "7A4", "7A6", "7AA",
					"7B5", "7B6"
				};
				string[] commands8 = new string[3] { "14FF00", "14FFFF", "14FFFFFF" };
				OBDRequest[] requestsFromPatternWithCRA8 = GetRequestsFromPatternWithCRA(before_pattern15, after_pattern14, commands8, headers15, read, (string requestHeader) => CAN11bitHelper.GetPossibleResponseHeader(requestHeader, SharedSettings.Current.SelectedBrand, null));
				List<OBDRequest> list18 = new List<OBDRequest>();
				list18.Add(new OBDRequest("ATSH7DF", Repeat: false, empty_pids)
				{
					DoNotDecode = !read
				});
				list18.Add(new OBDRequest("04", Repeat: false, empty_pids)
				{
					DoNotDecode = !read
				});
				list18.Add(new OBDRequest("04", Repeat: false, empty_pids)
				{
					DoNotDecode = !read
				});
				list18.Add(new OBDRequest("04", Repeat: false, empty_pids)
				{
					DoNotDecode = !read
				});
				list18.Add(new OBDRequest("14", Repeat: false, empty_pids)
				{
					DoNotDecode = !read
				});
				list18.Add(new OBDRequest("14FF00", Repeat: false, empty_pids)
				{
					DoNotDecode = !read
				});
				list18.Add(new OBDRequest("14FFFF", Repeat: false, empty_pids)
				{
					DoNotDecode = !read
				});
				list18.Add(new OBDRequest("14FFFFFF", Repeat: false, empty_pids)
				{
					DoNotDecode = !read
				});
				list18.AddRange(requestsFromPatternWithCRA8);
				list18.AddRange(GetRestoreConnectionCommands());
				return list18.ToArray();
			}
			case "Hyundai":
			case "Genesis":
			case "Kia":
			{
				if (App.OBDReader.CurrentELMFormat != ELMFormat.CAN11bit)
				{
					break;
				}
				if (read)
				{
					string before_pattern11 = "ATFCSH{0};ATFCSD300000;ATFCSM1;ATCRA{1};1003;1090";
					string after_pattern11 = "20";
					string[] headers11 = new string[29]
					{
						"7E0", "7E1", "7E3", "7E4", "7E5", "7E7", "740", "7D0", "7D1", "7D2",
						"7D3", "7D4", "7D5", "7D6", "7D7", "7A0", "7A1", "7A2", "7A3", "7A4",
						"7A5", "7A6", "7A7", "7B3", "7B7", "7C4", "7C6", "7C7", "771"
					};
					string[] array11 = new string[6] { "1800FF00", "1800FF00", "1802FF00", "190208", "1902AC", "1902AF" };
					OBDRequest[] requestsFromPatternWithCRA5 = GetRequestsFromPatternWithCRA(before_pattern11, after_pattern11, array11, headers11, read, (string requestHeader) => CAN11bitHelper.GetPossibleResponseHeader(requestHeader, SharedSettings.Current.SelectedBrand, null));
					List<OBDRequest> list15 = new List<OBDRequest>();
					list15.Add(new OBDRequest("ATSH7DF", Repeat: false, empty_pids)
					{
						DoNotDecode = true
					});
					list15.AddRange(OBD_DTC.Select((string text5) => new OBDRequest(text5.Substring(1), Repeat: false)
					{
						DoNotDecode = !read
					}));
					list15.AddRange(array11.Select((string command) => new OBDRequest(command, Repeat: false, empty_pids)
					{
						DoNotDecode = !read
					}));
					list15.Add(ATSHTest());
					list15.AddRange(requestsFromPatternWithCRA5);
					list15.AddRange(GetRestoreConnectionCommands());
					return list15.ToArray();
				}
				string before_pattern12 = "ATFCSH{0};ATFCSD300000;ATFCSM1;ATCRA{1};1003;1090";
				string after_pattern12 = "20";
				string[] headers12 = new string[10] { "7E0", "7E1", "7E3", "7E4", "7E5", "7E7", "740", "7D6", "7A0", "7D1" };
				string[] commands7 = new string[4] { "14", "14FF00", "14FFFF", "14FFFFFF" };
				OBDRequest[] requestsFromPatternWithCRA6 = GetRequestsFromPatternWithCRA(before_pattern12, after_pattern12, commands7, headers12, read, (string requestHeader) => CAN11bitHelper.GetPossibleResponseHeader(requestHeader, SharedSettings.Current.SelectedBrand, null));
				List<OBDRequest> list16 = new List<OBDRequest>();
				list16.Add(new OBDRequest("ATSH7DF", Repeat: false, empty_pids));
				list16.Add(new OBDRequest("04", Repeat: false, empty_pids)
				{
					DoNotDecode = !read
				});
				list16.Add(new OBDRequest("04", Repeat: false, empty_pids)
				{
					DoNotDecode = !read
				});
				list16.Add(new OBDRequest("04", Repeat: false, empty_pids)
				{
					DoNotDecode = !read
				});
				list16.Add(new OBDRequest("14", Repeat: false, empty_pids)
				{
					DoNotDecode = !read
				});
				list16.Add(new OBDRequest("14FF00", Repeat: false, empty_pids)
				{
					DoNotDecode = !read
				});
				list16.Add(new OBDRequest("14FFFF", Repeat: false, empty_pids)
				{
					DoNotDecode = !read
				});
				list16.Add(new OBDRequest("14FFFFFF", Repeat: false, empty_pids)
				{
					DoNotDecode = !read
				});
				list16.Add(ATSHTest());
				list16.AddRange(requestsFromPatternWithCRA6);
				list16.AddRange(GetRestoreConnectionCommands());
				return list16.ToArray();
			}
			case "Toyota":
			case "Lexus":
			{
				if (App.OBDReader.CurrentELMFormat != ELMFormat.CAN11bit)
				{
					break;
				}
				string[] array13 = new string[69]
				{
					"40", "2A", "B5", "AD", "67", "E9", "B6", "41", "42", "E0",
					"90", "91", "93", "B9", "A1", "A2", "A4", "A7", "B8", "AB",
					"80", "83", "85", "8A", "8B", "8C", "8D", "DC", "DD", "DE",
					"C7", "70", "7C", "38", "36", "39", "3A", "2A", "44", "EC",
					"A5", "A6", "A8", "DB", "DA", "3B", "60", "02", "2C", "51",
					"4F", "B0", "5B", "52", "C8", "7A", "AE", "7B", "AC", "69",
					"26", "5F", "D3", "EB", "6D", "0F", "79", "F3", "0C"
				};
				string[] array4;
				if (read)
				{
					string before_pattern18 = "ATFCSH{0};ATFCSD300000;ATFCSM1;ATCRA{1}";
					string after_pattern17 = "";
					string[] headers18 = new string[30]
					{
						"7E0", "7E1", "7E2", "7E3", "760", "720", "700", "7D2", "7C0", "724",
						"726", "705", "747", "745", "703", "781", "790", "791", "7A1", "7B0",
						"7C0", "7B1", "7C4", "741", "780", "792", "7A2", "7A3", "7B4", "7D0"
					};
					string[] array14 = new string[13]
					{
						"3E", "1800FF00", "1802FF00", "18FF00", "17FF00", "13FF00", "13FFFF", "13", "1381", "1902AC",
						"190278", "190208", "190FAC"
					};
					OBDRequest[] requestsFromPatternWithCRA11 = GetRequestsFromPatternWithCRA(before_pattern18, after_pattern17, array14, headers18, read, (string requestHeader) => CAN11bitHelper.GetPossibleResponseHeader(requestHeader, SharedSettings.Current.SelectedBrand, null));
					foreach (OBDRequest item7 in requestsFromPatternWithCRA11.Where((OBDRequest oBDRequest5) => oBDRequest5.Command == "3E" && !oBDRequest5.Header.StartsWith("7E")).ToList())
					{
						item7.DoNotDecode = true;
						item7.ResponseReceived += (OBDRequest req, string data) =>
						{
							if (data == null || !data.Contains("7E"))
							{
								List<OBDRequest> queueCopy = App.OBDReader.GetQueueCopy();
								queueCopy.RemoveAll((OBDRequest oBDRequest5) => oBDRequest5.Header == req.Header);
								App.OBDReader.ReplaceQueue(queueCopy);
							}
						};
					}
					string[] array15 = new string[4] { "13FF00", "13FFFF", "13", "1381" };
					List<OBDRequest> list21 = new List<OBDRequest>(array13.Length * (array15.Length + 1));
					List<PID> pids = new List<PID>(0);
					array4 = array13;
					foreach (string text3 in array4)
					{
						List<OBDRequest> gate_header_requests = new List<OBDRequest>(array15.Length);
						string[] array5 = array15;
						for (int num2 = 0; num2 < array5.Length; num2++)
						{
							OBDRequest oBDRequest = new OBDRequest(array5[num2], "750", "ATCRA758;ATCEA" + text3 + ";ATTA" + text3 + ";ATFCSH750;ATFCSD" + text3 + "300005;ATFCSM1", "ATFCSM0;ATCEA;ATAR", Repeat: false, pids);
							oBDRequest.Payload = text3;
							gate_header_requests.Add(oBDRequest);
						}
						OBDRequest oBDRequest2 = new OBDRequest("3E", "750", "ATCRA758;ATCEA" + text3 + ";ATTA" + text3 + ";ATFCSH750;ATFCSD" + text3 + "300005;ATFCSM1", "ATFCSM0;ATCEA;ATAR", Repeat: false, pids);
						oBDRequest2.DoNotDecode = true;
						oBDRequest2.ResponseReceived += (OBDRequest request, string data) =>
						{
							if (data == null || !data.Contains("7E"))
							{
								List<OBDRequest> queueCopy = App.OBDReader.GetQueueCopy();
								foreach (OBDRequest item8 in gate_header_requests)
								{
									queueCopy.Remove(item8);
								}
								App.OBDReader.ReplaceQueue(queueCopy);
							}
						};
						list21.Add(oBDRequest2);
						list21.AddRange(gate_header_requests);
					}
					List<OBDRequest> list22 = new List<OBDRequest>();
					list22.Add(new OBDRequest("ATSH7DF", Repeat: false, empty_pids));
					list22.AddRange(OBD_DTC.Select((string text5) => new OBDRequest(text5.Substring(1), Repeat: false)
					{
						DoNotDecode = !read
					}));
					list22.AddRange(array14.Select((string command) => new OBDRequest(command, Repeat: false, empty_pids)
					{
						DoNotDecode = !read
					}));
					list22.Add(ATSHTest());
					list22.Add(ATFCTestRequest());
					list22.AddRange(requestsFromPatternWithCRA11);
					list22.AddRange(list21);
					list22.AddRange(GetRestoreConnectionCommands());
					return list22.ToArray();
				}
				string before_pattern19 = "ATFCSH{0};ATFCSD300000;ATFCSM1;ATCRA{1}";
				string after_pattern18 = "";
				string[] headers19 = new string[9] { "7E0", "7E1", "7E2", "7E3", "760", "720", "705", "747", "7B0" };
				string[] array16 = new string[5] { "3E", "14", "14FF00", "14FFFF", "14FFFFFF" };
				OBDRequest[] requestsFromPatternWithCRA12 = GetRequestsFromPatternWithCRA(before_pattern19, after_pattern18, array16, headers19, read, (string requestHeader) => CAN11bitHelper.GetPossibleResponseHeader(requestHeader, SharedSettings.Current.SelectedBrand, null));
				foreach (OBDRequest item9 in requestsFromPatternWithCRA12.Where((OBDRequest oBDRequest5) => oBDRequest5.Command == "3E" && !oBDRequest5.Header.StartsWith("7E")).ToList())
				{
					item9.DoNotDecode = true;
					item9.ResponseReceived += (OBDRequest req, string data) =>
					{
						if (data == null || !data.Contains("7E"))
						{
							List<OBDRequest> queueCopy = App.OBDReader.GetQueueCopy();
							queueCopy.RemoveAll((OBDRequest oBDRequest5) => oBDRequest5.Header == req.Header);
							App.OBDReader.ReplaceQueue(queueCopy);
						}
					};
				}
				List<OBDRequest> list23 = new List<OBDRequest>(array13.Length * array16.Length);
				List<PID> pids2 = new List<PID>(0);
				array4 = array13;
				foreach (string text4 in array4)
				{
					List<OBDRequest> gate_header_requests2 = new List<OBDRequest>(array16.Length);
					for (int num3 = 1; num3 < array16.Length; num3++)
					{
						OBDRequest oBDRequest3 = new OBDRequest(array16[num3], "750", "ATCRA758;ATCEA" + text4 + ";ATTA" + text4 + ";ATFCSH750;ATFCSD" + text4 + "300005;ATFCSM1", "ATFCSM0;ATCEA;ATAR", Repeat: false, pids2);
						oBDRequest3.Payload = text4;
						gate_header_requests2.Add(oBDRequest3);
					}
					OBDRequest oBDRequest4 = new OBDRequest("3E", "750", "ATCRA758;ATCEA" + text4 + ";ATTA" + text4 + ";ATFCSH750;ATFCSD" + text4 + "300005;ATFCSM1", "ATFCSM0;ATCEA;ATAR", Repeat: false, pids2);
					oBDRequest4.DoNotDecode = true;
					oBDRequest4.ResponseReceived += (OBDRequest request, string data) =>
					{
						if (data == null || !data.Contains("7E"))
						{
							List<OBDRequest> queueCopy = App.OBDReader.GetQueueCopy();
							foreach (OBDRequest item10 in gate_header_requests2)
							{
								queueCopy.Remove(item10);
							}
							App.OBDReader.ReplaceQueue(queueCopy);
						}
					};
					list23.Add(oBDRequest4);
					list23.AddRange(gate_header_requests2);
				}
				List<OBDRequest> list24 = new List<OBDRequest>();
				list24.Add(new OBDRequest("ATSH7DF", Repeat: false, empty_pids));
				list24.Add(new OBDRequest("04", Repeat: false, empty_pids)
				{
					DoNotDecode = !read
				});
				list24.Add(new OBDRequest("04", Repeat: false, empty_pids)
				{
					DoNotDecode = !read
				});
				list24.Add(new OBDRequest("04", Repeat: false, empty_pids)
				{
					DoNotDecode = !read
				});
				list24.Add(new OBDRequest("14", Repeat: false, empty_pids)
				{
					DoNotDecode = !read
				});
				list24.Add(new OBDRequest("14FF00", Repeat: false, empty_pids)
				{
					DoNotDecode = !read
				});
				list24.Add(new OBDRequest("14FFFF", Repeat: false, empty_pids)
				{
					DoNotDecode = !read
				});
				list24.Add(new OBDRequest("14FFFFFF", Repeat: false, empty_pids)
				{
					DoNotDecode = !read
				});
				list24.Add(ATSHTest());
				list24.AddRange(requestsFromPatternWithCRA12);
				list24.AddRange(list23);
				list24.AddRange(GetRestoreConnectionCommands());
				return list24.ToArray();
			}
			case "Volvo":
			{
				if (App.OBDReader.CurrentELMFormat != ELMFormat.CAN11bit)
				{
					break;
				}
				if (read)
				{
					string before_pattern24 = "ATFCSH{0};ATFCSD300000;ATFCSM1;ATCRA{1}";
					string after_pattern23 = "";
					string[] headers24 = new string[29]
					{
						"7E0", "7E1", "7E3", "7D6", "7C6", "7C4", "7C1", "7A4", "797", "794",
						"793", "791", "784", "764", "760", "756", "754", "744", "741", "740",
						"737", "736", "733", "731", "730", "727", "726", "720", "707"
					};
					string[] array19 = new string[5] { "1902AC", "19028D", "190220", "190208", "190FAC" };
					OBDRequest[] requestsFromPatternWithCRA17 = GetRequestsFromPatternWithCRA(before_pattern24, after_pattern23, array19, headers24, read, (string requestHeader) => CAN11bitHelper.GetPossibleResponseHeader(requestHeader, SharedSettings.Current.SelectedBrand, null));
					List<OBDRequest> list29 = new List<OBDRequest>();
					list29.Add(new OBDRequest("ATSH7DF", Repeat: false, empty_pids));
					list29.AddRange(OBD_DTC.Select((string text5) => new OBDRequest(text5.Substring(1), Repeat: false)
					{
						DoNotDecode = !read
					}));
					list29.AddRange(array19.Select((string command) => new OBDRequest(command, Repeat: false, empty_pids)
					{
						DoNotDecode = !read
					}));
					list29.Add(ATSHTest());
					list29.AddRange(requestsFromPatternWithCRA17);
					list29.AddRange(GetRestoreConnectionCommands());
					return list29.ToArray();
				}
				string before_pattern25 = "ATFCSH{0};ATFCSD300000;ATFCSM1;ATCRA{1}";
				string after_pattern24 = "";
				string[] headers25 = new string[29]
				{
					"7E0", "7E1", "7E3", "7D6", "7C6", "7C4", "7C1", "7A4", "797", "794",
					"793", "791", "784", "764", "760", "756", "754", "744", "741", "740",
					"737", "736", "733", "731", "730", "727", "726", "720", "707"
				};
				string[] commands13 = new string[2] { "14FFFFFF", "14FF00" };
				OBDRequest[] requestsFromPatternWithCRA18 = GetRequestsFromPatternWithCRA(before_pattern25, after_pattern24, commands13, headers25, read, (string requestHeader) => CAN11bitHelper.GetPossibleResponseHeader(requestHeader, SharedSettings.Current.SelectedBrand, null));
				List<OBDRequest> list30 = new List<OBDRequest>();
				list30.Add(new OBDRequest("ATSH7DF", Repeat: false, empty_pids));
				list30.Add(new OBDRequest("04", Repeat: false, empty_pids)
				{
					DoNotDecode = !read
				});
				list30.Add(new OBDRequest("04", Repeat: false, empty_pids)
				{
					DoNotDecode = !read
				});
				list30.Add(new OBDRequest("04", Repeat: false, empty_pids)
				{
					DoNotDecode = !read
				});
				list30.Add(new OBDRequest("14", Repeat: false, empty_pids)
				{
					DoNotDecode = !read
				});
				list30.Add(new OBDRequest("14FFFFFF", Repeat: false, empty_pids)
				{
					DoNotDecode = !read
				});
				list30.Add(ATSHTest());
				list30.AddRange(requestsFromPatternWithCRA18);
				list30.AddRange(GetRestoreConnectionCommands());
				return list30.ToArray();
			}
			case "Renault":
			case "Dacia":
				if (App.OBDReader.CurrentELMFormat == ELMFormat.CAN11bit)
				{
					return GetRenaultCANRequests(read);
				}
				if (App.OBDReader.CurrentELMFormat == ELMFormat.KWP)
				{
					OBDRequest[] classicCommands = GetClassicCommands(3, read);
					List<OBDRequest> list5 = GetRenaultCANRequests(read).ToList();
					list5.RemoveAll((OBDRequest oBDRequest5) => oBDRequest5.Command == "03" || oBDRequest5.Command == "07" || oBDRequest5.Command == "0A" || oBDRequest5.Command == "04" || oBDRequest5.Header == "");
					List<OBDRequest> list6 = new List<OBDRequest>(classicCommands.Length + 2 + list5.Count);
					list6.AddRange(classicCommands);
					if (read)
					{
						list6.Add(ATFCTestRequest());
					}
					else
					{
						list6.Add(ATSHTest());
					}
					list6.AddRange(list5);
					return list6.ToArray();
				}
				break;
			case "Citroen":
			case "Peugeot":
			case "DS":
			{
				if (App.OBDReader.CurrentELMFormat != ELMFormat.CAN11bit)
				{
					break;
				}
				if (read)
				{
					string before_pattern7 = "ATFCSH{0};ATFCSD300005;ATFCSM1;81;10C0";
					string after_pattern7 = "";
					string[] headers7 = new string[4] { "7E0", "7E1", "6A8", "6A9" };
					string[] array9 = new string[3] { "17FF00", "1902AF", "1902AF" };
					OBDRequest[] requestsFromPatternWithCRA3 = GetRequestsFromPatternWithCRA(before_pattern7, after_pattern7, array9, headers7, read, (string requestHeader) => CAN11bitHelper.GetPossibleResponseHeader(requestHeader, SharedSettings.Current.SelectedBrand, null));
					List<OBDRequest> list11 = new List<OBDRequest>();
					list11.Add(new OBDRequest("ATSH7DF", Repeat: false, empty_pids));
					list11.AddRange(OBD_DTC.Select((string text5) => new OBDRequest(text5.Substring(1), Repeat: false)
					{
						DoNotDecode = !read
					}));
					list11.AddRange(array9.Select((string command) => new OBDRequest(command, Repeat: false, empty_pids)
					{
						DoNotDecode = !read
					}));
					list11.Add(ATFCTestRequest());
					list11.AddRange(requestsFromPatternWithCRA3);
					list11.AddRange(GetRestoreConnectionCommands());
					return list11.ToArray();
				}
				string before_pattern8 = "ATFCSH{0};ATFCSD300005;ATFCSM1;81;10C0";
				string after_pattern8 = "";
				string[] headers8 = new string[4] { "7E0", "7E1", "6A8", "6A9" };
				string[] commands5 = new string[2] { "14FFFFFF", "14FF00" };
				OBDRequest[] requestsFromPatternWithCRA4 = GetRequestsFromPatternWithCRA(before_pattern8, after_pattern8, commands5, headers8, read, (string requestHeader) => CAN11bitHelper.GetPossibleResponseHeader(requestHeader, SharedSettings.Current.SelectedBrand, null));
				List<OBDRequest> list12 = new List<OBDRequest>();
				list12.Add(new OBDRequest("ATSH7DF", Repeat: false, empty_pids));
				list12.Add(new OBDRequest("04", Repeat: false, empty_pids)
				{
					DoNotDecode = !read
				});
				list12.Add(new OBDRequest("04", Repeat: false, empty_pids)
				{
					DoNotDecode = !read
				});
				list12.Add(new OBDRequest("04", Repeat: false, empty_pids)
				{
					DoNotDecode = !read
				});
				list12.Add(new OBDRequest("14", Repeat: false, empty_pids)
				{
					DoNotDecode = !read
				});
				list12.Add(new OBDRequest("14FF00", Repeat: false, empty_pids)
				{
					DoNotDecode = !read
				});
				list12.Add(new OBDRequest("14FFFFFF", Repeat: false, empty_pids)
				{
					DoNotDecode = !read
				});
				list12.Add(ATSHTest());
				list12.AddRange(requestsFromPatternWithCRA4);
				list12.AddRange(GetRestoreConnectionCommands());
				return list12.ToArray();
			}
			case "Volkswagen":
			case "Porsche":
			case "Skoda":
			case "Cupra":
			case "Audi":
			case "Seat":
				if (App.OBDReader.CurrentELMFormat == ELMFormat.KWP)
				{
					OBDRequest[] vAGKWPRequests = GetVAGKWPRequests(read);
					List<OBDRequest> can_requests = GetVAGCanRequests(read).ToList();
					can_requests.RemoveAll((OBDRequest oBDRequest5) => oBDRequest5.Command == "03" || oBDRequest5.Command == "07" || oBDRequest5.Command == "0A" || oBDRequest5.Command == "04" || oBDRequest5.Header == "" || oBDRequest5.Header == "7E0" || oBDRequest5.Header == "7E1");
					foreach (OBDRequest item11 in can_requests)
					{
						item11.ELMFormat = ELMFormat.CAN11bit;
						item11.ResponseReceived += (OBDRequest request, string data) =>
						{
							if (data.Contains("CAN ERROR"))
							{
								List<OBDRequest> queueCopy = App.OBDReader.GetQueueCopy();
								queueCopy.RemoveAll((OBDRequest item7) => can_requests.Contains(item7));
								App.OBDReader.ReplaceQueue(queueCopy);
							}
						};
					}
					List<OBDRequest> list33 = new List<OBDRequest>(vAGKWPRequests.Length + can_requests.Count + 3);
					list33.AddRange(vAGKWPRequests);
					list33.Add(new OBDRequest("ATSP6", Repeat: false)
					{
						DoNotDecode = true
					});
					list33.AddRange(can_requests);
					return list33.ToArray();
				}
				if (App.OBDReader.CurrentELMFormat == ELMFormat.CAN11bit)
				{
					return GetVAGCanRequests(read);
				}
				break;
			case "Lincoln":
			case "Mercury":
			case "Ford":
			{
				if (App.OBDReader.CurrentELMFormat != ELMFormat.CAN11bit)
				{
					break;
				}
				if (read)
				{
					string before_pattern26 = "ATFCSH{0};ATFCSD300000;ATFCSM1;ATCRA{1}";
					string after_pattern25 = "";
					string[] headers26 = new string[6] { "7E0", "7E1", "7E2", "7E3", "760", "720" };
					string[] commands14 = new string[14]
					{
						"1800FF00", "1802FF00", "18FF00", "17FF00", "13FF00", "1902AF", "1902AC", "19028D", "190223", "190278",
						"190208", "190FAC", "190F8D", "190F23"
					};
					OBDRequest[] requestsFromPatternWithCRA19 = GetRequestsFromPatternWithCRA(before_pattern26, after_pattern25, commands14, headers26, read, (string requestHeader) => CAN11bitHelper.GetPossibleResponseHeader(requestHeader, SharedSettings.Current.SelectedBrand, null));
					List<OBDRequest> list31 = new List<OBDRequest>();
					list31.Add(new OBDRequest("ATSH7DF", Repeat: false, empty_pids));
					list31.AddRange(OBD_DTC.Select((string text5) => new OBDRequest(text5.Substring(1), Repeat: false, empty_pids)
					{
						DoNotDecode = !read
					}));
					list31.AddRange(DTC_PIDS.Select((string text5) => new OBDRequest(text5.Substring(1), Repeat: false, empty_pids)
					{
						DoNotDecode = !read
					}));
					list31.Add(ATSHTest());
					list31.AddRange(requestsFromPatternWithCRA19);
					list31.AddRange(GetRestoreConnectionCommands());
					return list31.ToArray();
				}
				string before_pattern27 = "ATFCSH{0};ATFCSD300000;ATFCSM1;ATCRA{1}";
				string after_pattern26 = "";
				string[] headers27 = new string[5] { "7E0", "7E1", "7E2", "7E3", "720" };
				string[] commands15 = new string[4] { "14", "14FF00", "14FFFF", "14FFFFFF" };
				OBDRequest[] requestsFromPatternWithCRA20 = GetRequestsFromPatternWithCRA(before_pattern27, after_pattern26, commands15, headers27, read, (string requestHeader) => CAN11bitHelper.GetPossibleResponseHeader(requestHeader, SharedSettings.Current.SelectedBrand, null));
				List<OBDRequest> list32 = new List<OBDRequest>();
				list32.Add(new OBDRequest("ATSH7DF", Repeat: false, empty_pids));
				list32.Add(new OBDRequest("04", Repeat: false, empty_pids)
				{
					DoNotDecode = !read
				});
				list32.Add(new OBDRequest("04", Repeat: false, empty_pids)
				{
					DoNotDecode = !read
				});
				list32.Add(new OBDRequest("04", Repeat: false, empty_pids)
				{
					DoNotDecode = !read
				});
				list32.Add(new OBDRequest("14", Repeat: false, empty_pids)
				{
					DoNotDecode = !read
				});
				list32.Add(new OBDRequest("14FF00", Repeat: false, empty_pids)
				{
					DoNotDecode = !read
				});
				list32.Add(new OBDRequest("14FFFF", Repeat: false, empty_pids)
				{
					DoNotDecode = !read
				});
				list32.Add(new OBDRequest("14FFFFFF", Repeat: false, empty_pids)
				{
					DoNotDecode = !read
				});
				list32.Add(ATSHTest());
				list32.AddRange(requestsFromPatternWithCRA20);
				list32.AddRange(GetRestoreConnectionCommands());
				return list32.ToArray();
			}
			case "Mazda":
			{
				if (App.OBDReader.CurrentELMFormat != ELMFormat.CAN11bit)
				{
					break;
				}
				if (read)
				{
					string before_pattern16 = "ATFCSH{0};ATFCSD300000;ATFCSM1;ATCRA{1}";
					string after_pattern15 = "";
					string[] headers16 = new string[19]
					{
						"7E0", "7E1", "7E2", "7E3", "720", "726", "730", "731", "734", "737",
						"744", "754", "756", "760", "761", "775", "784", "7A4", "7D2"
					};
					string[] commands9 = new string[4] { "1800FF00", "1802FF00", "19028F", "1902AC" };
					OBDRequest[] requestsFromPatternWithCRA9 = GetRequestsFromPatternWithCRA(before_pattern16, after_pattern15, commands9, headers16, read, (string requestHeader) => CAN11bitHelper.GetPossibleResponseHeader(requestHeader, SharedSettings.Current.SelectedBrand, null));
					List<OBDRequest> list19 = new List<OBDRequest>();
					list19.Add(new OBDRequest("ATSH7DF", Repeat: false, empty_pids));
					list19.AddRange(OBD_DTC.Select((string text5) => new OBDRequest(text5.Substring(1), Repeat: false, empty_pids)
					{
						DoNotDecode = !read
					}));
					list19.AddRange(DTC_PIDS.Select((string text5) => new OBDRequest(text5.Substring(1), Repeat: false, empty_pids)
					{
						DoNotDecode = !read
					}));
					list19.Add(ATSHTest());
					list19.AddRange(requestsFromPatternWithCRA9);
					list19.AddRange(GetRestoreConnectionCommands());
					return list19.ToArray();
				}
				string before_pattern17 = "ATFCSH{0};ATFCSD300000;ATFCSM1;ATCRA{1}";
				string after_pattern16 = "";
				string[] headers17 = new string[3] { "7E0", "7E1", "7E2" };
				string[] commands10 = new string[4] { "14", "14FF00", "14FFFF", "14FFFFFF" };
				OBDRequest[] requestsFromPatternWithCRA10 = GetRequestsFromPatternWithCRA(before_pattern17, after_pattern16, commands10, headers17, read, (string requestHeader) => CAN11bitHelper.GetPossibleResponseHeader(requestHeader, SharedSettings.Current.SelectedBrand, null));
				List<OBDRequest> list20 = new List<OBDRequest>();
				list20.Add(new OBDRequest("ATSH7DF", Repeat: false, empty_pids));
				list20.Add(new OBDRequest("04", Repeat: false, empty_pids)
				{
					DoNotDecode = !read
				});
				list20.Add(new OBDRequest("04", Repeat: false, empty_pids)
				{
					DoNotDecode = !read
				});
				list20.Add(new OBDRequest("04", Repeat: false, empty_pids)
				{
					DoNotDecode = !read
				});
				list20.Add(new OBDRequest("14", Repeat: false, empty_pids)
				{
					DoNotDecode = !read
				});
				list20.Add(new OBDRequest("14FF00", Repeat: false, empty_pids)
				{
					DoNotDecode = !read
				});
				list20.Add(new OBDRequest("14FFFF", Repeat: false, empty_pids)
				{
					DoNotDecode = !read
				});
				list20.Add(new OBDRequest("14FFFFFF", Repeat: false, empty_pids)
				{
					DoNotDecode = !read
				});
				list20.Add(ATSHTest());
				list20.AddRange(requestsFromPatternWithCRA10);
				list20.AddRange(GetRestoreConnectionCommands());
				return list20.ToArray();
			}
			case "Dodge":
			case "Jeep":
			case "Chrysler":
			{
				if (App.OBDReader.CurrentELMFormat != ELMFormat.CAN11bit)
				{
					break;
				}
				if (read)
				{
					string before_pattern3 = "";
					string after_pattern3 = "";
					string[] headers3 = new string[2] { "7E0", "7E1" };
					string[] array = new string[3] { "1800FF00", "190208", "1902AC" };
					OBDRequest[] requestsFromPattern3 = GetRequestsFromPattern(before_pattern3, after_pattern3, array, headers3, read);
					List<OBDRequest> list3 = new List<OBDRequest>();
					list3.Add(new OBDRequest("ATSH7DF", Repeat: false, empty_pids)
					{
						DoNotDecode = true
					});
					list3.AddRange(OBD_DTC.Select((string text5) => new OBDRequest(text5.Substring(1), Repeat: false)
					{
						DoNotDecode = !read
					}));
					list3.AddRange(array.Select((string command) => new OBDRequest(command, Repeat: false, empty_pids)
					{
						DoNotDecode = !read
					}));
					list3.Add(ATSHTest());
					list3.AddRange(requestsFromPattern3);
					list3.AddRange(GetRestoreConnectionCommands());
					return list3.ToArray();
				}
				string before_pattern4 = "";
				string after_pattern4 = "";
				string[] headers4 = new string[2] { "7E0", "7E1" };
				string[] commands3 = new string[4] { "14", "14FF00", "14FFFF", "14FFFFFF" };
				OBDRequest[] requestsFromPattern4 = GetRequestsFromPattern(before_pattern4, after_pattern4, commands3, headers4, read);
				List<OBDRequest> list4 = new List<OBDRequest>();
				list4.Add(new OBDRequest("ATSH7DF", Repeat: false, empty_pids));
				list4.Add(new OBDRequest("04", Repeat: false, empty_pids)
				{
					DoNotDecode = !read
				});
				list4.Add(new OBDRequest("04", Repeat: false, empty_pids)
				{
					DoNotDecode = !read
				});
				list4.Add(new OBDRequest("04", Repeat: false, empty_pids)
				{
					DoNotDecode = !read
				});
				list4.Add(new OBDRequest("14", Repeat: false, empty_pids)
				{
					DoNotDecode = !read
				});
				list4.Add(new OBDRequest("14FF00", Repeat: false, empty_pids)
				{
					DoNotDecode = !read
				});
				list4.Add(new OBDRequest("14FFFF", Repeat: false, empty_pids)
				{
					DoNotDecode = !read
				});
				list4.Add(new OBDRequest("14FFFFFF", Repeat: false, empty_pids)
				{
					DoNotDecode = !read
				});
				list4.Add(ATSHTest());
				list4.AddRange(requestsFromPattern4);
				list4.AddRange(GetRestoreConnectionCommands());
				return list4.ToArray();
			}
			case "BMW":
			case "Mini":
			{
				if (App.OBDReader.CurrentELMFormat != ELMFormat.CAN11bit)
				{
					break;
				}
				string[] array4;
				if (read)
				{
					string[] array2 = new int[85]
					{
						0, 1, 6, 8, 11, 13, 15, 16, 18, 19,
						22, 24, 25, 27, 30, 28, 32, 33, 34, 36,
						38, 39, 41, 42, 44, 43, 48, 49, 50, 53,
						54, 55, 56, 58, 59, 60, 61, 63, 64, 66,
						67, 68, 69, 71, 72, 73, 74, 75, 78, 77,
						83, 84, 85, 86, 87, 89, 90, 91, 92, 93,
						94, 95, 96, 97, 98, 99, 100, 104, 105, 106,
						107, 109, 110, 114, 115, 116, 117, 118, 120, 121,
						146, 160, 173, 174, 239
					}.Select((int num4) => num4.ToString("X2")).ToArray();
					List<OBDRequest> list7 = new List<OBDRequest>();
					list7.Add(new OBDRequest("03", Repeat: false));
					list7.Add(new OBDRequest("07", Repeat: false));
					list7.Add(new OBDRequest("0A", Repeat: false));
					list7.AddRange(DTC_PIDS.Select((string text5) => new OBDRequest(text5.Substring(1), Repeat: false)).ToArray());
					list7.Add(new OBDRequest("ATTAF1", Repeat: false)
					{
						DoNotDecode = true
					});
					list7.Add(new OBDRequest("ATFCSH6F1", Repeat: false)
					{
						DoNotDecode = true
					});
					list7.Add(new OBDRequest("ATFCSD00300010", Repeat: false)
					{
						DoNotDecode = true
					});
					list7.Add(new OBDRequest("ATFCSM1", Repeat: false)
					{
						DoNotDecode = true
					});
					OBDRequest item = new OBDRequest("ATCEA", Repeat: false)
					{
						DoNotDecode = true
					};
					OBDRequest item2 = ATFCTestRequest();
					list7.Add(item2);
					string[] array3 = new string[4] { "1902AC", "1902AF", "1800FFFF", "1802FFFF" };
					array4 = array2;
					foreach (string text in array4)
					{
						string[] beforeCommands = new string[7]
						{
							"ATPBC101",
							"ATSPB",
							"ATCRA6" + text,
							"ATCEA" + text,
							"ATFCSD" + text + "300010",
							"ATFCSH6F1",
							"ATFCSM1"
						};
						string[] array5 = array3;
						for (int num2 = 0; num2 < array5.Length; num2++)
						{
							OBDRequest item3 = new OBDRequest(array5[num2], "6F1", beforeCommands, new string[0], Repeat: false, null);
							list7.Add(item3);
						}
					}
					list7.Add(new OBDRequest("ATFCSM0", "", "ATSTDEF", "ATSTDEF", Repeat: false)
					{
						DoNotDecode = true
					});
					list7.Add(item);
					return list7.ToArray();
				}
				string[] array6 = new int[10] { 11, 18, 24, 25, 27, 30, 28, 32, 41, 42 }.Select((int num4) => num4.ToString("X2")).ToArray();
				List<OBDRequest> list8 = new List<OBDRequest>();
				list8.Add(new OBDRequest("04", Repeat: false));
				list8.Add(new OBDRequest("04", Repeat: false));
				list8.Add(new OBDRequest("04", Repeat: false));
				list8.AddRange(CLEAR_DTC.Select((string command) => new OBDRequest(command, Repeat: false)).ToArray());
				list8.Add(new OBDRequest("ATTAF1", Repeat: false)
				{
					DoNotDecode = true
				});
				list8.Add(new OBDRequest("ATFCSH6F1", Repeat: false)
				{
					DoNotDecode = true
				});
				list8.Add(new OBDRequest("ATFCSD00300010", Repeat: false)
				{
					DoNotDecode = true
				});
				list8.Add(new OBDRequest("ATFCSM1", Repeat: false)
				{
					DoNotDecode = true
				});
				OBDRequest item4 = new OBDRequest("ATCEA", Repeat: false)
				{
					DoNotDecode = true
				};
				OBDRequest item5 = ATFCTestRequest();
				list8.Add(item5);
				string[] array7 = new string[1] { "14FFFFFF" };
				array4 = array6;
				foreach (string text2 in array4)
				{
					string[] beforeCommands2 = new string[5]
					{
						"ATCRA6" + text2,
						"ATCEA" + text2,
						"ATFCSD" + text2 + "300010",
						"ATFCSH6F1",
						"ATFCSM1"
					};
					string[] array5 = array7;
					for (int num2 = 0; num2 < array5.Length; num2++)
					{
						OBDRequest item6 = new OBDRequest(array5[num2], "6F1", beforeCommands2, new string[0], Repeat: false, null);
						list8.Add(item6);
					}
				}
				list8.Add(new OBDRequest("ATFCSM0", Repeat: false)
				{
					DoNotDecode = true
				});
				list8.Add(item4);
				list8.AddRange(GetRestoreConnectionCommands());
				return list8.ToArray();
			}
			case "Subaru":
			{
				if (App.OBDReader.CurrentELMFormat != ELMFormat.CAN11bit)
				{
					break;
				}
				if (read)
				{
					string before_pattern20 = "ATFCSH{0};ATFCSD300000;ATFCSM1;ATCRA{1}";
					string after_pattern19 = "";
					string[] headers20 = new string[9] { "7E0", "7E1", "7B0", "752", "780", "7C4", "783", "7D5", "782" };
					string[] array17 = new string[4] { "1902AF", "1902AF", "1800FF00", "1802FF00" };
					OBDRequest[] requestsFromPatternWithCRA13 = GetRequestsFromPatternWithCRA(before_pattern20, after_pattern19, array17, headers20, read, (string requestHeader) => CAN11bitHelper.GetPossibleResponseHeader(requestHeader, SharedSettings.Current.SelectedBrand, null));
					List<OBDRequest> list25 = new List<OBDRequest>();
					list25.Add(new OBDRequest("ATSH7DF", Repeat: false, empty_pids));
					list25.AddRange(OBD_DTC.Select((string text5) => new OBDRequest(text5.Substring(1), Repeat: false)
					{
						DoNotDecode = !read
					}));
					list25.AddRange(array17.Select((string command) => new OBDRequest(command, Repeat: false, empty_pids)
					{
						DoNotDecode = !read
					}));
					list25.Add(ATSHTest());
					list25.AddRange(requestsFromPatternWithCRA13);
					list25.AddRange(GetRestoreConnectionCommands());
					return list25.ToArray();
				}
				string before_pattern21 = "ATFCSH{0};ATFCSD300000;ATFCSM1;ATCRA{1}";
				string after_pattern20 = "";
				string[] headers21 = new string[3] { "7E0", "7E1", "7B0" };
				string[] commands11 = new string[2] { "14FFFFFF", "14FF00" };
				OBDRequest[] requestsFromPatternWithCRA14 = GetRequestsFromPatternWithCRA(before_pattern21, after_pattern20, commands11, headers21, read, (string requestHeader) => CAN11bitHelper.GetPossibleResponseHeader(requestHeader, SharedSettings.Current.SelectedBrand, null));
				List<OBDRequest> list26 = new List<OBDRequest>();
				list26.Add(new OBDRequest("ATSH7DF", Repeat: false, empty_pids));
				list26.Add(new OBDRequest("04", Repeat: false, empty_pids)
				{
					DoNotDecode = !read
				});
				list26.Add(new OBDRequest("04", Repeat: false, empty_pids)
				{
					DoNotDecode = !read
				});
				list26.Add(new OBDRequest("04", Repeat: false, empty_pids)
				{
					DoNotDecode = !read
				});
				list26.Add(new OBDRequest("14", Repeat: false, empty_pids)
				{
					DoNotDecode = !read
				});
				list26.Add(new OBDRequest("14FFFFFF", Repeat: false, empty_pids)
				{
					DoNotDecode = !read
				});
				list26.Add(ATSHTest());
				list26.AddRange(requestsFromPatternWithCRA14);
				list26.AddRange(GetRestoreConnectionCommands());
				return list26.ToArray();
			}
			case "VAZ":
			case "ВАЗ":
			case "Lada":
			case "Лада":
			{
				if (App.OBDReader.CurrentELMFormat != ELMFormat.CAN11bit)
				{
					break;
				}
				if (read)
				{
					string before_pattern9 = "ATFCSH{0};ATFCSD300000;ATFCSM1";
					string after_pattern9 = "";
					string[] headers9 = new string[11]
					{
						"7E0", "7E1", "7E2", "7E3", "7E4", "7E5", "7E6", "7E7", "752", "740",
						"748"
					};
					string[] array10 = new string[5] { "1902AF", "190209", "19020B", "1802FF00", "1800FF00" };
					OBDRequest[] requestsFromPattern5 = GetRequestsFromPattern(before_pattern9, after_pattern9, array10, headers9, read);
					List<OBDRequest> list13 = new List<OBDRequest>();
					list13.Add(new OBDRequest("ATSH7DF", Repeat: false, empty_pids));
					list13.AddRange(OBD_DTC.Select((string text5) => new OBDRequest(text5.Substring(1), Repeat: false)
					{
						DoNotDecode = !read
					}));
					list13.AddRange(array10.Select((string command) => new OBDRequest(command, Repeat: false, empty_pids)
					{
						DoNotDecode = !read
					}));
					list13.Add(ATSHTest());
					list13.AddRange(requestsFromPattern5);
					list13.AddRange(GetRestoreConnectionCommands());
					return list13.ToArray();
				}
				string before_pattern10 = "";
				string after_pattern10 = "";
				string[] headers10 = new string[7] { "7E0", "7E1", "7E3", "7E5", "752", "740", "748" };
				string[] commands6 = new string[2] { "14FFFFFF", "14FF00" };
				OBDRequest[] requestsFromPattern6 = GetRequestsFromPattern(before_pattern10, after_pattern10, commands6, headers10, read);
				List<OBDRequest> list14 = new List<OBDRequest>();
				list14.Add(new OBDRequest("ATSH7DF", Repeat: false, empty_pids));
				list14.Add(new OBDRequest("04", Repeat: false, empty_pids)
				{
					DoNotDecode = !read
				});
				list14.Add(new OBDRequest("04", Repeat: false, empty_pids)
				{
					DoNotDecode = !read
				});
				list14.Add(new OBDRequest("04", Repeat: false, empty_pids)
				{
					DoNotDecode = !read
				});
				list14.Add(new OBDRequest("14", Repeat: false, empty_pids)
				{
					DoNotDecode = !read
				});
				list14.Add(new OBDRequest("14FFFFFF", Repeat: false, empty_pids)
				{
					DoNotDecode = !read
				});
				list14.Add(ATSHTest());
				list14.AddRange(requestsFromPattern6);
				list14.AddRange(GetRestoreConnectionCommands());
				return list14.ToArray();
			}
			case "Nissan":
			case "Infiniti":
			case "Infinity":
			{
				if (App.OBDReader.CurrentELMFormat != ELMFormat.CAN11bit)
				{
					break;
				}
				if (read)
				{
					string before_pattern22 = "ATFCSH{0};ATFCSD300000;ATFCSM1;ATCRA{1};10C0";
					string after_pattern21 = "";
					string[] headers22 = new string[20]
					{
						"7E0", "7E1", "7E5", "7A4", "752", "759", "75F", "740", "742", "743",
						"744", "745", "747", "748", "74D", "74C", "74F", "70C", "758", "75B"
					};
					string[] array18 = new string[3] { "17FF00", "1902AF", "1902AF" };
					OBDRequest[] requestsFromPatternWithCRA15 = GetRequestsFromPatternWithCRA(before_pattern22, after_pattern21, array18, headers22, read, (string requestHeader) => CAN11bitHelper.GetPossibleResponseHeader(requestHeader, SharedSettings.Current.SelectedBrand, null));
					List<OBDRequest> list27 = new List<OBDRequest>();
					list27.Add(new OBDRequest("ATSH7DF", Repeat: false, empty_pids));
					list27.AddRange(OBD_DTC.Select((string text5) => new OBDRequest(text5.Substring(1), Repeat: false)
					{
						DoNotDecode = !read
					}));
					list27.AddRange(array18.Select((string command) => new OBDRequest(command, Repeat: false, empty_pids)
					{
						DoNotDecode = !read
					}));
					list27.Add(ATFCTestRequest());
					list27.AddRange(requestsFromPatternWithCRA15);
					list27.AddRange(GetRestoreConnectionCommands());
					return list27.ToArray();
				}
				string before_pattern23 = "ATFCSH{0};ATFCSD300000;ATFCSM1;ATCRA{1};10C0";
				string after_pattern22 = "";
				string[] headers23 = new string[15]
				{
					"7E0", "7E1", "7E5", "7A4", "752", "759", "75F", "740", "742", "747",
					"748", "74F", "70C", "758", "75B"
				};
				string[] commands12 = new string[3] { "14FFFFFF", "14FF00", "14" };
				OBDRequest[] requestsFromPatternWithCRA16 = GetRequestsFromPatternWithCRA(before_pattern23, after_pattern22, commands12, headers23, read, (string requestHeader) => CAN11bitHelper.GetPossibleResponseHeader(requestHeader, SharedSettings.Current.SelectedBrand, null));
				List<OBDRequest> list28 = new List<OBDRequest>();
				list28.Add(new OBDRequest("ATSH7DF", Repeat: false, empty_pids));
				list28.Add(new OBDRequest("04", Repeat: false, empty_pids)
				{
					DoNotDecode = !read
				});
				list28.Add(new OBDRequest("04", Repeat: false, empty_pids)
				{
					DoNotDecode = !read
				});
				list28.Add(new OBDRequest("04", Repeat: false, empty_pids)
				{
					DoNotDecode = !read
				});
				list28.Add(new OBDRequest("14", Repeat: false, empty_pids)
				{
					DoNotDecode = !read
				});
				list28.Add(new OBDRequest("14FFFFFF", Repeat: false, empty_pids)
				{
					DoNotDecode = !read
				});
				list28.Add(ATSHTest());
				list28.AddRange(requestsFromPatternWithCRA16);
				list28.AddRange(GetRestoreConnectionCommands());
				return list28.ToArray();
			}
			case "Land Rover":
			case "Range Rover":
			{
				if (App.OBDReader.CurrentELMFormat != ELMFormat.CAN11bit)
				{
					break;
				}
				if (read)
				{
					string before_pattern5 = "ATFCSH{0};ATFCSD300000;ATFCSM1;ATCRA{1}";
					string after_pattern5 = "";
					string[] headers5 = new string[7] { "7E0", "7E1", "795", "761", "760", "792", "7D3" };
					string[] array8 = new string[3] { "17FF00", "1902AF", "1902AF" };
					OBDRequest[] requestsFromPatternWithCRA = GetRequestsFromPatternWithCRA(before_pattern5, after_pattern5, array8, headers5, read, (string requestHeader) => CAN11bitHelper.GetPossibleResponseHeader(requestHeader, SharedSettings.Current.SelectedBrand, null));
					List<OBDRequest> list9 = new List<OBDRequest>();
					list9.Add(new OBDRequest("ATSH7DF", Repeat: false, empty_pids));
					list9.AddRange(OBD_DTC.Select((string text5) => new OBDRequest(text5.Substring(1), Repeat: false)
					{
						DoNotDecode = !read
					}));
					list9.AddRange(array8.Select((string command) => new OBDRequest(command, Repeat: false, empty_pids)
					{
						DoNotDecode = !read
					}));
					list9.Add(ATSHTest());
					list9.AddRange(requestsFromPatternWithCRA);
					list9.AddRange(GetRestoreConnectionCommands());
					return list9.ToArray();
				}
				string before_pattern6 = "ATFCSH{0};ATFCSD300000;ATFCSM1;ATCRA{1}";
				string after_pattern6 = "";
				string[] headers6 = new string[7] { "7E0", "7E1", "795", "761", "760", "792", "7D3" };
				string[] commands4 = new string[3] { "14FFFFFF", "14FF00", "14" };
				OBDRequest[] requestsFromPatternWithCRA2 = GetRequestsFromPatternWithCRA(before_pattern6, after_pattern6, commands4, headers6, read, (string requestHeader) => CAN11bitHelper.GetPossibleResponseHeader(requestHeader, SharedSettings.Current.SelectedBrand, null));
				List<OBDRequest> list10 = new List<OBDRequest>();
				list10.Add(new OBDRequest("ATSH7DF", Repeat: false, empty_pids));
				list10.Add(new OBDRequest("04", Repeat: false, empty_pids)
				{
					DoNotDecode = !read
				});
				list10.Add(new OBDRequest("04", Repeat: false, empty_pids)
				{
					DoNotDecode = !read
				});
				list10.Add(new OBDRequest("04", Repeat: false, empty_pids)
				{
					DoNotDecode = !read
				});
				list10.Add(new OBDRequest("14", Repeat: false, empty_pids)
				{
					DoNotDecode = !read
				});
				list10.Add(new OBDRequest("14FFFFFF", Repeat: false, empty_pids)
				{
					DoNotDecode = !read
				});
				list10.Add(ATSHTest());
				list10.AddRange(requestsFromPatternWithCRA2);
				list10.AddRange(GetRestoreConnectionCommands());
				return list10.ToArray();
			}
			default:
			{
				if (App.OBDReader.CurrentELMFormat != ELMFormat.CAN11bit)
				{
					break;
				}
				if (read)
				{
					string before_pattern = "ATFCSH{0};ATFCSD300000;ATFCSM1";
					string after_pattern = "";
					string[] headers = new string[6] { "7E0", "7E1", "7E2", "7E3", "760", "720" };
					string[] commands = new string[14]
					{
						"1800FF00", "1802FF00", "18FF00", "17FF00", "13FF00", "1902AF", "1902AC", "19028D", "190223", "190278",
						"190208", "190FAC", "190F8D", "190F23"
					};
					OBDRequest[] requestsFromPattern = GetRequestsFromPattern(before_pattern, after_pattern, commands, headers, read);
					List<OBDRequest> list = new List<OBDRequest>();
					list.Add(new OBDRequest("ATSH7DF", Repeat: false, empty_pids));
					list.AddRange(OBD_DTC.Select((string text5) => new OBDRequest(text5.Substring(1), Repeat: false, empty_pids)
					{
						DoNotDecode = !read
					}));
					list.AddRange(DTC_PIDS.Select((string text5) => new OBDRequest(text5.Substring(1), Repeat: false, empty_pids)
					{
						DoNotDecode = !read
					}));
					list.Add(new OBDRequest("03", "7E0", "", "", Repeat: false));
					list.Add(new OBDRequest("07", "7E0", "", "", Repeat: false));
					list.Add(new OBDRequest("03", "7E1", "", "", Repeat: false));
					list.Add(new OBDRequest("07", "7E1", "", "", Repeat: false));
					list.Add(new OBDRequest("03", "7E2", "", "", Repeat: false));
					list.Add(new OBDRequest("07", "7E2", "", "", Repeat: false));
					list.Add(ATSHTest());
					list.AddRange(requestsFromPattern);
					list.AddRange(GetRestoreConnectionCommands());
					return list.ToArray();
				}
				string before_pattern2 = "";
				string after_pattern2 = "";
				string[] headers2 = new string[6] { "7E0", "7E1", "7E2", "7E3", "760", "720" };
				string[] commands2 = new string[4] { "14", "14FF00", "14FFFF", "14FFFFFF" };
				OBDRequest[] requestsFromPattern2 = GetRequestsFromPattern(before_pattern2, after_pattern2, commands2, headers2, read);
				List<OBDRequest> list2 = new List<OBDRequest>();
				list2.Add(new OBDRequest("ATSH7DF", Repeat: false, empty_pids));
				list2.Add(new OBDRequest("04", Repeat: false, empty_pids)
				{
					DoNotDecode = !read
				});
				list2.Add(new OBDRequest("04", Repeat: false, empty_pids)
				{
					DoNotDecode = !read
				});
				list2.Add(new OBDRequest("04", Repeat: false, empty_pids)
				{
					DoNotDecode = !read
				});
				list2.Add(new OBDRequest("14", Repeat: false, empty_pids)
				{
					DoNotDecode = !read
				});
				list2.Add(new OBDRequest("14FF00", Repeat: false, empty_pids)
				{
					DoNotDecode = !read
				});
				list2.Add(new OBDRequest("14FFFF", Repeat: false, empty_pids)
				{
					DoNotDecode = !read
				});
				list2.Add(new OBDRequest("14FFFFFF", Repeat: false, empty_pids)
				{
					DoNotDecode = !read
				});
				list2.Add(ATSHTest());
				list2.AddRange(requestsFromPattern2);
				list2.AddRange(GetRestoreConnectionCommands());
				return list2.ToArray();
			}
			}
		}
		catch
		{
		}
		return new OBDRequest[0];
	}

	public static OBDRequest[] GetRestoreConnectionCommands()
	{
		return new OBDRequest[6]
		{
			new OBDRequest("ATSH" + App.OBDReader.GetDefaultHeader(), Repeat: false)
			{
				DoNotDecode = true
			},
			new OBDRequest("ATAR", Repeat: false)
			{
				DoNotDecode = true
			},
			new OBDRequest("ATFCSM0", Repeat: false)
			{
				DoNotDecode = true
			},
			new OBDRequest("ATCAF1", Repeat: false)
			{
				DoNotDecode = true
			},
			new OBDRequest("ATCEA", Repeat: false)
			{
				DoNotDecode = true
			},
			new OBDRequest("ATST" + SharedSettings.Current.GetATST(), Repeat: false)
			{
				DoNotDecode = true
			}
		};
	}

	private static OBDRequest[] GetRenaultCANRequests(bool read)
	{
		List<PID> empty_pids = new List<PID>(0);
		if (read)
		{
			string before_pattern = "ATFCSH{0};ATFCSD300000;ATFCSM1;ATCRA{1};10C0";
			string after_pattern = "";
			string[] headers = new string[5] { "7E0", "7E1", "752", "740", "748" };
			string[] array = new string[3] { "17FF00", "1902AF", "1902AF" };
			OBDRequest[] requestsFromPatternWithCRA = GetRequestsFromPatternWithCRA(before_pattern, after_pattern, array, headers, read, (string requestHeader) => CAN11bitHelper.GetPossibleResponseHeader(requestHeader, SharedSettings.Current.SelectedBrand, null));
			List<OBDRequest> list = new List<OBDRequest>();
			list.Add(new OBDRequest("ATSH7DF", Repeat: false, empty_pids));
			list.AddRange(OBD_DTC.Select((string text) => new OBDRequest(text.Substring(1), Repeat: false)
			{
				DoNotDecode = !read
			}));
			list.AddRange(array.Select((string command) => new OBDRequest(command, Repeat: false, empty_pids)
			{
				DoNotDecode = !read
			}));
			list.Add(ATFCTestRequest());
			list.AddRange(requestsFromPatternWithCRA);
			list.AddRange(GetRestoreConnectionCommands());
			return list.ToArray();
		}
		string before_pattern2 = "ATFCSH{0};ATFCSD300000;ATFCSM1;ATCRA{1};10C0";
		string after_pattern2 = "";
		string[] headers2 = new string[5] { "7E0", "7E1", "740", "748", "752" };
		string[] commands = new string[2] { "14FFFFFF", "14FF00" };
		OBDRequest[] requestsFromPatternWithCRA2 = GetRequestsFromPatternWithCRA(before_pattern2, after_pattern2, commands, headers2, read, (string requestHeader) => CAN11bitHelper.GetPossibleResponseHeader(requestHeader, SharedSettings.Current.SelectedBrand, null));
		List<OBDRequest> list2 = new List<OBDRequest>();
		list2.Add(new OBDRequest("ATSH7DF", Repeat: false, empty_pids));
		list2.Add(new OBDRequest("04", Repeat: false, empty_pids)
		{
			DoNotDecode = !read
		});
		list2.Add(new OBDRequest("04", Repeat: false, empty_pids)
		{
			DoNotDecode = !read
		});
		list2.Add(new OBDRequest("04", Repeat: false, empty_pids)
		{
			DoNotDecode = !read
		});
		list2.Add(new OBDRequest("14", Repeat: false, empty_pids)
		{
			DoNotDecode = !read
		});
		list2.Add(new OBDRequest("14FF00", Repeat: false, empty_pids)
		{
			DoNotDecode = !read
		});
		list2.Add(new OBDRequest("14FFFFFF", Repeat: false, empty_pids)
		{
			DoNotDecode = !read
		});
		list2.Add(ATSHTest());
		list2.AddRange(requestsFromPatternWithCRA2);
		list2.AddRange(GetRestoreConnectionCommands());
		return list2.ToArray();
	}

	private static OBDRequest[] GetVAGKWPRequests(bool read)
	{
		List<PID> pids = new List<PID>(0);
		string[] commonHeaders = GetCommonHeaders();
		string[] array = ((!read) ? new string[3] { "14", "14FF00", "14FFFF" } : new string[5] { "1800FF00", "1802FF00", "1802FFFF", "1800FFFF", "18FF00" });
		List<OBDRequest> list = new List<OBDRequest>();
		string[] array2 = commonHeaders;
		foreach (string text in array2)
		{
			if (text == "")
			{
				if (read)
				{
					list.Add(new OBDRequest("03", "", "", "", Repeat: false, pids));
					list.Add(new OBDRequest("03", "", "", "", Repeat: false, pids));
					list.Add(new OBDRequest("07", "", "", "", Repeat: false, pids));
					list.Add(new OBDRequest("07", "", "", "", Repeat: false, pids));
					list.Add(new OBDRequest("0A", "", "", "", Repeat: false, pids));
				}
				else
				{
					list.Add(new OBDRequest("04", "", "", "", Repeat: false, pids)
					{
						DoNotDecode = true
					});
					list.Add(new OBDRequest("04", "", "", "", Repeat: false, pids)
					{
						DoNotDecode = true
					});
					list.Add(new OBDRequest("04", "", "", "", Repeat: false, pids)
					{
						DoNotDecode = true
					});
				}
			}
			string[] array3 = array;
			foreach (string command in array3)
			{
				list.Add(new OBDRequest(command, text, "", "", Repeat: false, pids)
				{
					DoNotDecode = !read
				});
			}
		}
		return list.ToArray();
	}

	private static OBDRequest ATFCTestRequest(int protocol = 6)
	{
		OBDRequest oBDRequest = new OBDRequest("ATFCSH7E0", "", new string[1] { "ATSP" + protocol.ToString("X1") }, new string[0], Repeat: false);
		oBDRequest.DoNotDecode = true;
		oBDRequest.ResponseReceived += (OBDRequest request, string data) =>
		{
			if (data.Contains("?"))
			{
				List<OBDRequest> queueCopy = App.OBDReader.GetQueueCopy();
				queueCopy.RemoveAll((OBDRequest oBDRequest2) => oBDRequest2.BeforeCommands.Any((string cmd) => cmd.StartsWith("ATFCSH")));
				App.OBDReader.ReplaceQueue(queueCopy);
			}
		};
		return oBDRequest;
	}

	private static OBDRequest ATSHTest(int protocol = 6)
	{
		OBDRequest oBDRequest = new OBDRequest("ATSH" + App.OBDReader.GetDefaultHeader(), "", new string[1] { "ATSP" + protocol.ToString("X1") }, new string[0], Repeat: false);
		oBDRequest.DoNotDecode = true;
		oBDRequest.ResponseReceived += (OBDRequest request, string data) =>
		{
			if (data.Contains("?"))
			{
				List<OBDRequest> queueCopy = App.OBDReader.GetQueueCopy();
				queueCopy.RemoveAll((OBDRequest oBDRequest2) => oBDRequest2.Header != "");
				App.OBDReader.ReplaceQueue(queueCopy);
			}
		};
		return oBDRequest;
	}

	private static OBDRequest[] GetVAGCanRequests(bool read)
	{
		List<PID> empty_pids = new List<PID>(0);
		OBDRequest[] array2;
		if (read)
		{
			string text = "ATFCSH{0};ATFCSD300005;ATFCSM1;ATCRA{1};1003";
			if (App.OBDReader.CurrentELMFormat != ELMFormat.CAN11bit)
			{
				text = "ATSP6;" + text;
			}
			string[] headers = new string[57]
			{
				"7E0", "7E1", "713", "732", "74D", "746", "70E", "770", "70A", "7E2",
				"772", "715", "70C", "714", "76A", "716", "728", "70F", "73B", "711",
				"72D", "71A", "71E", "755", "74C", "76C", "74E", "72C", "74A", "712",
				"76F", "74B", "754", "76D", "7E6", "752", "773", "70B", "747", "769",
				"6B8", "723", "745", "71D", "767", "70A", "76B", "75A", "74F", "6BC",
				"784", "710", "757", "7E5", "762", "765", "744"
			};
			string[] array = null;
			array = ((!SharedSettings.Current.HideArchiveDTC) ? new string[7] { "3E", "1902AF", "1902AF", "190FAF", "190FAF", "1800FF00", "1800FFFF" } : new string[5] { "3E", "1902AF", "1902AF", "1800FF00", "1800FFFF" });
			OBDRequest[] requestsFromPatternWithCRA = GetRequestsFromPatternWithCRA(text, "", array, headers, read, (string req_header) =>
			{
				if (req_header.StartsWith("7E", StringComparison.OrdinalIgnoreCase))
				{
					if (int.TryParse(req_header, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var result))
					{
						return (result + 8).ToString("X3");
					}
					return "";
				}
				int result2;
				return int.TryParse(req_header, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out result2) ? (result2 + 106).ToString("X3") : "";
			});
			array2 = requestsFromPatternWithCRA;
			foreach (OBDRequest oBDRequest in array2)
			{
				if (oBDRequest.Command == "3E")
				{
					oBDRequest.ResponseReceived += (OBDRequest request, string data) =>
					{
						if (data == null || data.Contains("NO DATA"))
						{
							List<OBDRequest> queueCopy = App.OBDReader.GetQueueCopy();
							queueCopy.RemoveAll((OBDRequest oBDRequest3) => oBDRequest3.Header == request.Header);
							App.OBDReader.ReplaceQueue(queueCopy);
						}
					};
				}
				if (!oBDRequest.Command.StartsWith("19"))
				{
					continue;
				}
				oBDRequest.ResponseReceived += (OBDRequest request, string data) =>
				{
					if (data != null && data.Contains("59"))
					{
						List<OBDRequest> queueCopy = App.OBDReader.GetQueueCopy();
						queueCopy.RemoveAll((OBDRequest oBDRequest3) => oBDRequest3.Header == request.Header && oBDRequest3.Command.StartsWith("18"));
						App.OBDReader.ReplaceQueue(queueCopy);
					}
				};
			}
			List<OBDRequest> list = new List<OBDRequest>();
			list.Add(new OBDRequest("ATSH7DF", Repeat: false, empty_pids));
			list.AddRange(OBD_DTC.Select((string text2) => new OBDRequest(text2.Substring(1), Repeat: false)
			{
				DoNotDecode = !read
			}));
			list.AddRange(array.Select((string command) => new OBDRequest(command, Repeat: false, empty_pids)
			{
				DoNotDecode = !read
			}));
			list.Add(ATFCTestRequest());
			list.AddRange(requestsFromPatternWithCRA);
			list.AddRange(GetRestoreConnectionCommands());
			return list.ToArray();
		}
		string before_pattern = "ATFCSH{0};ATFCSD300010;ATFCSM1;ATCRA{1};1003";
		string[] headers2 = new string[7]
		{
			"7E0",
			"7E1",
			VagUnitHelper.GetRequestHeaderForMQBUnit("03"),
			VagUnitHelper.GetRequestHeaderForMQBUnit("5F"),
			VagUnitHelper.GetRequestHeaderForMQBUnit("08"),
			VagUnitHelper.GetRequestHeaderForMQBUnit("05"),
			VagUnitHelper.GetRequestHeaderForMQBUnit("17")
		};
		string[] commands = new string[3] { "3E", "14FFFFFF", "14FFFF" };
		OBDRequest[] requestsFromPatternWithCRA2 = GetRequestsFromPatternWithCRA(before_pattern, "", commands, headers2, read, (string requestHeader) => CAN11bitHelper.GetPossibleResponseHeader(requestHeader, SharedSettings.Current.SelectedBrand, null));
		array2 = requestsFromPatternWithCRA2;
		foreach (OBDRequest oBDRequest2 in array2)
		{
			if (oBDRequest2.Command == "3E")
			{
				oBDRequest2.ResponseReceived += (OBDRequest request, string data) =>
				{
					if (data == null || data.Contains("NO DATA"))
					{
						List<OBDRequest> queueCopy = App.OBDReader.GetQueueCopy();
						queueCopy.RemoveAll((OBDRequest oBDRequest3) => oBDRequest3.Header == request.Header);
						App.OBDReader.ReplaceQueue(queueCopy);
					}
				};
			}
			if (!(oBDRequest2.Command == "14FFFFFF"))
			{
				continue;
			}
			oBDRequest2.ResponseReceived += (OBDRequest request, string data) =>
			{
				if (data != null)
				{
					data = OBDDataReader.FilterHexAndNewLineOnly(data);
					if (data.Contains("7F1478") || data.Contains("54"))
					{
						List<OBDRequest> queueCopy = App.OBDReader.GetQueueCopy();
						queueCopy.RemoveAll((OBDRequest oBDRequest3) => oBDRequest3.Header == request.Header && oBDRequest3.Command.StartsWith("18"));
						App.OBDReader.ReplaceQueue(queueCopy);
					}
				}
			};
		}
		List<OBDRequest> list2 = new List<OBDRequest>();
		list2.Add(new OBDRequest("ATSH7DF", Repeat: false, empty_pids));
		list2.Add(new OBDRequest("04", Repeat: false, empty_pids)
		{
			DoNotDecode = !read
		});
		list2.Add(new OBDRequest("04", Repeat: false, empty_pids)
		{
			DoNotDecode = !read
		});
		list2.Add(new OBDRequest("04", Repeat: false, empty_pids)
		{
			DoNotDecode = !read
		});
		list2.Add(new OBDRequest("14", Repeat: false, empty_pids)
		{
			DoNotDecode = !read
		});
		list2.Add(new OBDRequest("14FF00", Repeat: false, empty_pids)
		{
			DoNotDecode = !read
		});
		list2.Add(new OBDRequest("14FFFFFF", Repeat: false, empty_pids)
		{
			DoNotDecode = !read
		});
		list2.Add(ATSHTest());
		list2.AddRange(requestsFromPatternWithCRA2);
		list2.Add(new OBDRequest("ATFCSM0", Repeat: false, empty_pids)
		{
			DoNotDecode = true
		});
		list2.Add(new OBDRequest("ATSH7DF", Repeat: false, empty_pids)
		{
			DoNotDecode = true
		});
		return list2.ToArray();
	}

	private static string GetSubstringBetweenTwoStrings(string input, string substring1, string substring2)
	{
		int num = input.IndexOf(substring1, StringComparison.Ordinal);
		int num2 = input.IndexOf(substring2, StringComparison.Ordinal);
		if (num < 0 || num2 < 0)
		{
			throw new ArgumentException("substring not found");
		}
		if (num2 < num)
		{
			int num3 = num;
			num = num2;
			num2 = num3;
		}
		string text = input.Substring(num + substring1.Length);
		return text[..text.IndexOf(substring2, StringComparison.Ordinal)];
	}

	public static string[] GetStartDiagnosticsCommands()
	{
		string text = SharedSettings.Current.SelectedBrand;
		if (string.IsNullOrEmpty(text))
		{
			text = SharedSettings.Current.BrandAndProfile;
		}
		text = text.ToLowerInvariant();
		if (text.Contains("hyundai") || text.Contains("kia"))
		{
			return new string[2] { "1003", "1090" };
		}
		if (text.Contains("mitsubishi"))
		{
			return new string[1] { "1092" };
		}
		if (text.Contains("nissan") || text.Contains("renault") || text.Contains("dacia") || text.Contains("samsung") || text.Contains("infinit"))
		{
			return new string[1] { "10C0" };
		}
		return new string[0];
	}

	public static string[] GetStopDiagnosticsCommand()
	{
		string selectedBrand = SharedSettings.Current.SelectedBrand;
		selectedBrand = selectedBrand.ToLowerInvariant();
		if (selectedBrand.Contains("hyundai") || selectedBrand.Contains("kia"))
		{
			return new string[1] { "20" };
		}
		return new string[0];
	}

	public static bool GetShouldSetFlowControl()
	{
		string selectedBrand = SharedSettings.Current.SelectedBrand;
		selectedBrand = selectedBrand.ToLowerInvariant();
		if (selectedBrand.Contains("nissan") || selectedBrand.Contains("renault") || selectedBrand.Contains("dacia") || selectedBrand.Contains("samsung") || selectedBrand.Contains("infinit") || selectedBrand.Contains("mitsubishi"))
		{
			return true;
		}
		return false;
	}

	public static string[] GetFlowControlCommandsForHeader(string header)
	{
		return new string[3]
		{
			"ATFCSH" + header,
			"ATFCSD300000",
			"ATFCSM1"
		};
	}

	private static string[] GetCommonHeaders()
	{
		string[] array = new string[1] { "" };
		if (SharedSettings.Current.ProtocolNumber <= 11)
		{
			switch (App.OBDReader.CurrentProtocolNumber)
			{
			case 1:
				array = new string[6] { "", "6158F1", "616AF1", "6110F1", "6118F1", "616AF1" };
				break;
			case 2:
				array = new string[10] { "", "6C10F1", "6C58F1", "6C40F1", "6C1AF1", "6818F1", "6810F1", "6858F1", "6828F1", "686AF1" };
				break;
			case 3:
				array = new string[7] { "", "6828F1", "6858F1", "6818F1", "686AF1", "6810F1", "6812F1" };
				break;
			case 4:
			case 5:
				array = new string[16]
				{
					"", "8110F1", "8111F1", "8112F1", "8113F1", "8114F1", "8658F1", "C241F1", "C218F1", "C230F1",
					"C258F1", "C228F1", "C233F1", "8116F1", "8118F1", "811AF1"
				};
				break;
			case 6:
			case 8:
			{
				string text = SharedSettings.Current.BrandAndProfile.ToLowerInvariant();
				if (!text.Contains("kia") && !text.Contains("hyundai"))
				{
					if (!text.Contains("toyota") && !text.Contains("lexus"))
					{
						if (text.Contains("nissan"))
						{
							array = new string[5] { "", "7E0", "7E1", "765", "764" };
						}
						else
						{
							array = ((!text.Contains("Mercedes")) ? new string[7] { "", "760", "720", "7E0", "7E1", "7E2", "7E3" } : new string[6] { "", "7E0", "7E1", "7E2", "7E3", "720" });
						}
					}
					else
					{
						array = new string[24]
						{
							"", "7E0", "7E1", "780", "7A1", "7B0", "7C0", "7C4", "7D0", "7E3",
							"7E5", "7A4", "75F", "759", "752", "74D", "74C", "748", "745", "744",
							"742", "740", "710", "70C"
						};
					}
				}
				else
				{
					array = new string[10] { "", "7E0", "7E1", "7A5", "7B3", "7C6", "7D1", "7D2", "7E5", "740" };
				}
				break;
			}
			case 7:
			case 9:
				array = new string[17]
				{
					"", "DB18F1", "DB10F1", "DB12F1", "DB14F1", "DB16F1", "DB18F1", "DB28F1", "DB33F1", "DA18F1",
					"DA10F1", "DA12F1", "DA14F1", "DA16F1", "DA18F1", "DA28F1", "DA33F1"
				};
				break;
			default:
				array = new string[1] { "" };
				break;
			}
		}
		else if (SharedSettings.Current.ProtocolNumber > 11)
		{
			switch (SharedSettings.Current.ProtocolNumber)
			{
			case 22:
			case 23:
			case 24:
			case 25:
			case 26:
			case 42:
				array = new string[5] { "", "6828F1", "6858F1", "6818F1", "686AF1" };
				break;
			case 12:
			case 13:
			case 14:
			case 15:
			case 16:
			case 17:
			case 18:
			case 19:
			case 20:
			case 21:
			case 27:
			case 28:
			case 29:
			case 30:
			case 31:
			case 32:
			case 33:
			case 34:
			case 35:
			case 36:
			case 37:
			case 38:
			case 39:
			case 40:
			case 41:
				array = new string[8] { "", "8658F1", "C241F1", "C218F1", "C230F1", "C258F1", "C228F1", "C233F1" };
				break;
			}
		}
		IEnumerable<string> enumerable = from customPID in CustomPIDViewModel.CurrentProfile.PidCollection
			where customPID != null && !string.IsNullOrEmpty(customPID.Header)
			select customPID.Header;
		List<string> list = new List<string>();
		foreach (string item in enumerable)
		{
			if (!array.Contains(item) && !list.Contains(item))
			{
				list.Add(item);
			}
		}
		foreach (string item2 in from customPID in CustomPIDViewModel.CurrentCustom.PidCollection
			where customPID != null && !string.IsNullOrEmpty(customPID.Header)
			select customPID.Header)
		{
			if (!array.Contains(item2) && !list.Contains(item2))
			{
				list.Add(item2);
			}
		}
		int currentProtocolNumber = App.OBDReader.CurrentProtocolNumber;
		if (currentProtocolNumber == 6 || currentProtocolNumber == 8)
		{
			foreach (ECUHeader eCUHeader in App.OBDReader.ECUHeaders)
			{
				int num = BitHelpers.ConvertHexToInt(eCUHeader.Id);
				string text2 = (num - 8).ToString("X3");
				if (!array.Contains(text2) && !list.Contains(text2))
				{
					list.Add(text2);
				}
			}
		}
		if (list.Count > 0)
		{
			array = array.Concat(list).Distinct().ToArray();
		}
		return array;
	}

	private static string[] GetExtendedHeadersList(bool FullRange)
	{
		List<string> list = new List<string>();
		list.Add("");
		switch (App.OBDReader.CurrentProtocolNumber)
		{
		case 6:
		case 8:
		{
			int num4;
			int num5;
			if (FullRange)
			{
				num4 = 2032;
				num5 = 0;
			}
			else
			{
				num4 = 2032;
				num5 = 1536;
			}
			for (int num6 = num4; num6 >= num5; num6 -= 16)
			{
				for (int num7 = num6; num7 <= num6 + 15; num7++)
				{
					list.Add(num7.ToString("X3"));
				}
			}
			break;
		}
		case 7:
		case 9:
		{
			int num;
			int num2;
			if (FullRange)
			{
				num = 0;
				num2 = 255;
			}
			else
			{
				num = 0;
				num2 = 50;
			}
			for (int num3 = num; num3 <= num2; num3++)
			{
				string item = "DA" + num3.ToString("X2") + "F1";
				list.Add(item);
			}
			break;
		}
		default:
		{
			int start;
			int end;
			if (FullRange)
			{
				start = 0;
				end = 255;
			}
			else
			{
				start = 0;
				end = 50;
			}
			string[] wideRangeHeadersForKWP = GetWideRangeHeadersForKWP(App.OBDReader.GetDefaultHeader(), start, end);
			list.AddRange(wideRangeHeadersForKWP);
			break;
		}
		}
		return list.ToArray();
	}

	private static string[] GetWideRangeHeadersForKWP(string default_header, int start, int end)
	{
		try
		{
			List<string> list = new List<string>();
			list.Add(default_header);
			string text = default_header.Substring(0, 2);
			default_header.Substring(2, 2);
			string text2 = default_header.Substring(4, 2);
			for (int num = start; num <= end; num++)
			{
				string item = text + num.ToString("X2") + text2;
				list.Add(item);
			}
			return list.ToArray();
		}
		catch (Exception ex)
		{
			App.OBDReader.DebugWriteSync("GetWideRangeHeadersForKWP:" + default_header + "," + start + "," + end + "\n" + ex.ToString());
			return GetCommonHeaders();
		}
	}

	private static string[] SkipHeaders(string[] headers)
	{
		if (SharedSettings.Current.ShowExperimental)
		{
			if (string.IsNullOrEmpty(SharedSettings.Current.SkipHeadersDTC.Trim()))
			{
				return headers;
			}
			string[] skip = SharedSettings.Current.SkipHeadersDTC.Split(new char[1] { ';' });
			if (skip.Length == 0)
			{
				return headers;
			}
			List<string> list = headers.ToList();
			int num;
			for (num = 0; num < skip.Length; num++)
			{
				skip[num] = skip[num].ToUpperInvariant();
				int num2 = list.FindIndex((string text) => text == skip[num]);
				if (num2 >= 0)
				{
					list.RemoveAt(num2);
				}
			}
			return list.ToArray();
		}
		return headers;
	}

	public static OBDRequest[] GetClassicCommands(int mode, bool IsReading)
	{
		bool flag = false;
		string[] array = new string[0];
		string[] headers = new string[0];
		switch (mode)
		{
		case 0:
			if (App.OBDReader.IsNissanConsult2Protocol && App.OBDReader.CurrentELMFormat == ELMFormat.KWP)
			{
				flag = false;
				array = ((!IsReading) ? new string[1] { "14" } : new string[1] { "_A3" });
				headers = new string[1] { "" };
			}
			else
			{
				flag = false;
				array = ((!IsReading) ? OBD_CLEAR : OBD_DTC);
				headers = new string[1] { "" };
			}
			break;
		case 1:
			flag = false;
			array = ((!IsReading) ? CLEAR_DTC : DTC_PIDS);
			headers = new string[1] { "" };
			break;
		case 2:
			flag = true;
			array = ((!IsReading) ? CLEAR_DTC : DTC_PIDS);
			headers = new string[1] { "" };
			break;
		case 3:
			flag = false;
			array = ((!IsReading) ? CLEAR_DTC : DTC_PIDS);
			headers = GetCommonHeaders();
			break;
		case 4:
			flag = true;
			array = ((!IsReading) ? CLEAR_DTC : DTC_PIDS);
			headers = GetCommonHeaders();
			break;
		case 5:
			flag = false;
			array = ((!IsReading) ? CLEAR_DTC : DTC_PIDS);
			headers = GetExtendedHeadersList(FullRange: false);
			break;
		case 6:
			flag = true;
			array = ((!IsReading) ? CLEAR_DTC : DTC_PIDS);
			headers = GetExtendedHeadersList(FullRange: false);
			break;
		case 7:
			flag = false;
			array = ((!IsReading) ? CLEAR_DTC : DTC_PIDS);
			headers = GetExtendedHeadersList(FullRange: true);
			break;
		case 8:
			flag = true;
			array = ((!IsReading) ? CLEAR_DTC : DTC_PIDS);
			headers = GetExtendedHeadersList(FullRange: true);
			break;
		}
		switch (SharedSettings.Current.SelectedBrand)
		{
		case "Buick":
		case "Ravon":
		case "Cadillac":
		case "Vauxhall":
		case "Hummer":
		case "Saturn":
		case "Daewoo":
		case "Holden":
		case "Opel":
		case "Saab":
		case "Chevrolet":
		case "General Motors":
		case "GMC":
		case "Pontiac":
			if (array == DTC_PIDS)
			{
				array = new string[1] { "1201" }.Concat(DTC_PIDS).ToArray();
			}
			break;
		}
		headers = SkipHeaders(headers);
		string[] startDiagnosticsCommands = GetStartDiagnosticsCommands();
		string[] stopDiagnosticsCommand = GetStopDiagnosticsCommand();
		bool flag2 = false;
		flag2 = true;
		List<string> list = new List<string>(headers.Length * array.Length);
		if (SharedSettings.Current.UseOBD2)
		{
			if (IsReading)
			{
				list.AddRange(OBD_DTC);
			}
			else
			{
				list.AddRange(OBD_CLEAR);
			}
		}
		string[] array2 = headers;
		foreach (string text in array2)
		{
			if (text != "")
			{
				list.Add("ATSH" + text);
				if ((App.OBDReader.CurrentELMFormat == ELMFormat.CAN11bit) & flag2)
				{
					string[] flowControlCommandsForHeader = GetFlowControlCommandsForHeader(text);
					list.AddRange(flowControlCommandsForHeader);
				}
				if (flag)
				{
					list.AddRange(startDiagnosticsCommands);
				}
				if (App.OBDReader.CurrentELMFormat == ELMFormat.CAN11bit && (text == "7E0" || text == "7E1"))
				{
					if (IsReading)
					{
						list.Add("03");
						list.Add("07");
					}
					else
					{
						list.Add("04");
					}
				}
				list.AddRange(array);
				if (flag)
				{
					list.AddRange(stopDiagnosticsCommand);
				}
				if ((App.OBDReader.CurrentELMFormat == ELMFormat.CAN11bit) & flag2)
				{
					list.Add("ATFCSM0");
				}
			}
			else
			{
				list.AddRange(array);
			}
		}
		return GetRequestsFromStringSequence(list);
	}

	public static async void GoogleForDTC(string code)
	{
		if (code.Length == 7)
		{
			code = code.Substring(0, 5);
		}
		string selectedBrand = SharedSettings.Current.SelectedBrand;
		if (!string.IsNullOrEmpty(selectedBrand) && selectedBrand != Translate.GetString("profile_OtherBrand"))
		{
			try
			{
				string query = "DTC " + code + " " + selectedBrand;
				await Launcher.OpenAsync(BuildSearchUrl(SharedSettings.Current.DTCSearchEngine, query));
				return;
			}
			catch
			{
				return;
			}
		}
		try
		{
			string query2 = "DTC " + code;
			await Launcher.OpenAsync(BuildSearchUrl(SharedSettings.Current.DTCSearchEngine, query2));
		}
		catch
		{
		}
	}

	private static string BuildSearchUrl(DTCSearchEngines engine, string query)
	{
		string text = Uri.EscapeDataString(query);
		return engine switch
		{
			DTCSearchEngines.Google => "https://www.google.com/search?q=" + text, 
			DTCSearchEngines.Bing => "https://www.bing.com/search?q=" + text, 
			DTCSearchEngines.DuckDuckGo => "https://duckduckgo.com/?q=" + text, 
			DTCSearchEngines.Yandex => "https://yandex.com/search/?text=" + text, 
			DTCSearchEngines.Brave => "https://search.brave.com/search?q=" + text, 
			_ => "https://www.google.com/search?q=" + text, 
		};
	}
}
