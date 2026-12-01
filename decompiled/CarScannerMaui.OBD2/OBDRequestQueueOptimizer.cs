using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CarScannerMaui.OBD2.PIDS;
using CarScannerMaui.OBD2.RequestProducers;
using CarScannerMaui.Settings;
using CarScannerMaui.ViewModels;
using Newtonsoft.Json;

namespace CarScannerMaui.OBD2;

public static class OBDRequestQueueOptimizer
{
	private static object record_lock_object = new object();

	private static Dictionary<string, Dictionary<string, short>> _OptimizationDictionary = null;

	private static Dictionary<string, Dictionary<string, (short, short)>> TemporaryOptimizationDictionary = new Dictionary<string, Dictionary<string, (short, short)>>();

	private static Dictionary<string, Dictionary<string, int>> _KWPResponseCountDictionary = null;

	private static bool ELMSupportExpectedResponseCount = true;

	private static object record_kwp_lock_object = new object();

	public const string REOPTIMIZATION_PASSED = "REOPTIMIZATION_PASSED";

	public static HashSet<string> MainECUSupportedItems { get; private set; } = new HashSet<string>();

	private static Dictionary<string, Dictionary<string, short>> OptimizationDictionary
	{
		get
		{
			if (_OptimizationDictionary == null)
			{
				LoadOptimizationDictionary();
			}
			return _OptimizationDictionary;
		}
	}

	public static Dictionary<string, Dictionary<string, int>> KWPResponseCountDictionary
	{
		get
		{
			if (_KWPResponseCountDictionary == null)
			{
				_KWPResponseCountDictionary = new Dictionary<string, Dictionary<string, int>>();
			}
			return _KWPResponseCountDictionary;
		}
	}

	public static void RecordDataLength(string header, string pid, short length)
	{
		if (header == null)
		{
			header = "";
		}
		lock (record_lock_object)
		{
			if (!OptimizationDictionary.ContainsKey(header))
			{
				OptimizationDictionary.TryAdd(header, new Dictionary<string, short>());
			}
			OptimizationDictionary[header][pid] = length;
			Dictionary<string, Dictionary<string, short>> dictionary = new Dictionary<string, Dictionary<string, short>>();
			foreach (string key in OptimizationDictionary.Keys)
			{
				if (key == "")
				{
					Dictionary<string, short> dictionary2 = BuildOBD2Dictionary();
					Dictionary<string, short> dictionary3 = OptimizationDictionary[key];
					Dictionary<string, short> dictionary4 = new Dictionary<string, short>();
					foreach (string key2 in dictionary3.Keys)
					{
						if (!dictionary2.ContainsKey(key2))
						{
							dictionary4[key2] = dictionary3[key2];
						}
					}
					dictionary[""] = dictionary4;
				}
				else
				{
					dictionary[key] = OptimizationDictionary[key];
				}
			}
			SharedSettings.Current.CANOptimizeMode22DataLengthDictionary = JsonConvert.SerializeObject(dictionary);
		}
	}

	public static void RefreshOBD2Dictionary()
	{
		Dictionary<string, short> dictionary = BuildOBD2Dictionary();
		foreach (string key in dictionary.Keys)
		{
			OptimizationDictionary[""][key] = dictionary[key];
		}
	}

	public static IEnumerable<OBDRequest> Optimize(IEnumerable<OBDRequest> queue)
	{
		if (SharedSettings.Current.CANOptimizeRequests && (App.OBDReader.CurrentELMFormat == ELMFormat.CAN11bit || App.OBDReader.CurrentELMFormat == ELMFormat.CAN29bit))
		{
			try
			{
				return OptimizeV2(queue);
			}
			catch (Exception)
			{
				return queue;
			}
		}
		if (queue.Any((OBDRequest oBDRequest) => oBDRequest is OBDMultiRequest))
		{
			List<OBDRequest> list = new List<OBDRequest>();
			{
				foreach (OBDRequest item in queue)
				{
					if (item is OBDMultiRequest)
					{
						OBDMultiRequest mreq = item as OBDMultiRequest;
						list.AddRange(OBDMultiRequest.Disassemble(mreq));
					}
					else
					{
						list.Add(item);
					}
				}
				return list;
			}
		}
		return queue;
	}

	private static IEnumerable<OBDRequest> OptimizeV2(IEnumerable<OBDRequest> queue)
	{
		List<OBDRequest> list = new List<OBDRequest>();
		List<OBDRequest> list2 = new List<OBDRequest>();
		List<OBDRequest> list3 = new List<OBDRequest>();
		new Dictionary<string, int>();
		foreach (OBDRequest item in queue)
		{
			if (!item.Repeat)
			{
				list2.Add(item);
			}
			else if (item is OBDMultiRequest)
			{
				OBDMultiRequest mreq = (OBDMultiRequest)item;
				list.AddRange(OBDMultiRequest.Disassemble(mreq));
			}
			else if (IsOptimizable(item.Header, item.Command))
			{
				list.Add(item);
			}
			else
			{
				list2.Add(item);
			}
		}
		List<string> list4 = new List<string>();
		foreach (OBDRequest item2 in list)
		{
			if (!list4.Contains(item2.Header))
			{
				list4.Add(item2.Header);
			}
		}
		int num = SharedSettings.Current.CANOptimizeMaxInRequest;
		if (num > 6 && (!SharedSettings.Current.CANRequestSegmentationSTNLevel || !App.OBDReader.STCommandsStupported))
		{
			num = 6;
		}
		int num2 = SharedSettings.Current.CANOptimizeMode22MaxInRequest;
		if (num2 > 3 && (!SharedSettings.Current.CANRequestSegmentationSTNLevel || !App.OBDReader.STCommandsStupported))
		{
			num2 = 3;
		}
		foreach (string header in list4)
		{
			List<OBDRequest> list5 = (from oBDRequest in list.Where((OBDRequest oBDRequest) => oBDRequest.Header == header).DistinctBy((OBDRequest oBDRequest) => oBDRequest.Command)
				orderby oBDRequest.Command
				select oBDRequest).ToList();
			if (header == "")
			{
				List<OBDRequest> reqs_of_header = list5.Where((OBDRequest oBDRequest) => oBDRequest.Command.StartsWith("01")).ToList();
				List<OBDRequest> reqs_of_header2 = list5.Where((OBDRequest oBDRequest) => oBDRequest.Command.StartsWith("22")).ToList();
				OptimizeRequestsOfHeader(list3, reqs_of_header, num);
				OptimizeRequestsOfHeader(list3, reqs_of_header2, num2);
			}
			else
			{
				OptimizeRequestsOfHeader(list3, list5, num2);
			}
		}
		return (from oBDRequest in list3.Concat(list2)
			orderby oBDRequest.Header == "" descending, oBDRequest.Header == "7E0" descending, oBDRequest.Header == "7E1" descending, oBDRequest.Header
			select oBDRequest).ToList();
	}

	private static void OptimizeRequestsOfHeader(List<OBDRequest> optimized, List<OBDRequest> reqs_of_header, int max_requests, int skipTarget = 0)
	{
		if (reqs_of_header == null || reqs_of_header.Count == 0)
		{
			return;
		}
		if (reqs_of_header.Count > max_requests)
		{
			int firstRequestSkipTarget = reqs_of_header[0].SkipCyclesTarget;
			if (!reqs_of_header.All((OBDRequest oBDRequest) => oBDRequest.SkipCyclesTarget == firstRequestSkipTarget))
			{
				int[] array = (from result in reqs_of_header.Select((OBDRequest oBDRequest) => oBDRequest.SkipCyclesTarget).Distinct()
					orderby result
					select result).ToArray();
				Dictionary<int, List<OBDRequest>> dictionary = new Dictionary<int, List<OBDRequest>>(array.Length);
				for (int num = array.Length - 1; num >= 0; num--)
				{
					int skip_target = array[num];
					List<OBDRequest> list = reqs_of_header.Where((OBDRequest oBDRequest) => oBDRequest.SkipCyclesTarget == skip_target).ToList();
					if (num < array.Length - 1 && list.Count < max_requests)
					{
						int num2 = max_requests - list.Count;
						int key = array[num + 1];
						List<OBDRequest> list2 = dictionary[key];
						if (list2.Count <= num2)
						{
							list.AddRange(list2);
							dictionary.Remove(key);
						}
						else
						{
							IEnumerable<OBDRequest> items_to_transfer = list2.Take(num2);
							list.AddRange(items_to_transfer);
							list2.RemoveAll((OBDRequest value) => items_to_transfer.Contains(value));
						}
					}
					dictionary[skip_target] = list;
				}
				{
					foreach (int key2 in dictionary.Keys)
					{
						List<OBDRequest> reqs_of_header2 = dictionary[key2];
						OptimizeRequestsOfHeader(optimized, reqs_of_header2, max_requests, key2);
					}
					return;
				}
			}
		}
		while (reqs_of_header.Count > 0)
		{
			int num3 = reqs_of_header.Count;
			if (num3 == 1)
			{
				optimized.Add(reqs_of_header[0]);
				reqs_of_header.Clear();
				continue;
			}
			if (num3 > max_requests)
			{
				num3 = max_requests;
			}
			if (num3 > reqs_of_header.Count)
			{
				num3 = reqs_of_header.Count;
			}
			List<OBDRequest> list3 = reqs_of_header.Take(num3).ToList();
			int num4 = 1;
			foreach (OBDRequest item in list3)
			{
				short dataLength = GetDataLength(item.Command, item.Header);
				num4 = num4 + dataLength + item.Command.Length / 2 - 1;
			}
			OBDMultiRequest oBDMultiRequest = new OBDMultiRequest(list3, repeat: true, num4);
			oBDMultiRequest.SkipCyclesTarget = skipTarget;
			optimized.Add(oBDMultiRequest);
			reqs_of_header.RemoveRange(0, num3);
		}
	}

	private static bool IsOptimizable(string header, string command)
	{
		if (command.StartsWith("01") && header == "" && MainECUSupportedItems.Contains(command) && GetDataLength(command, header) > 0)
		{
			return true;
		}
		if (command.StartsWith("22") && GetDataLength(command, header) > 0)
		{
			return true;
		}
		return false;
	}

	public static short GetDataLength(string command, string header = "")
	{
		if ((command.StartsWith("01") || (SharedSettings.Current.CANOptimizeMode22 && command.StartsWith("22"))) && OptimizationDictionary.ContainsKey(header) && OptimizationDictionary[header].TryGetValue(command, out var value))
		{
			return value;
		}
		return -1;
	}

	private static void LoadOptimizationDictionary(bool forceReload = false)
	{
		if (!((_OptimizationDictionary == null) | forceReload))
		{
			return;
		}
		_OptimizationDictionary = new Dictionary<string, Dictionary<string, short>>();
		Dictionary<string, short> value = BuildOBD2Dictionary();
		_OptimizationDictionary.Add("", value);
		try
		{
			Dictionary<string, Dictionary<string, short>> dictionary = JsonConvert.DeserializeObject<Dictionary<string, Dictionary<string, short>>>(SharedSettings.Current.CANOptimizeMode22DataLengthDictionary);
			if (dictionary == null)
			{
				return;
			}
			foreach (string key in dictionary.Keys)
			{
				if (_OptimizationDictionary.ContainsKey(key))
				{
					foreach (string key2 in dictionary[key].Keys)
					{
						_OptimizationDictionary[key][key2] = dictionary[key][key2];
					}
				}
				else
				{
					_OptimizationDictionary.Add(key, dictionary[key]);
				}
			}
		}
		catch (Exception)
		{
			_OptimizationDictionary = new Dictionary<string, Dictionary<string, short>>();
		}
	}

	private static Dictionary<string, short> BuildOBD2Dictionary()
	{
		Dictionary<string, short> dictionary = new Dictionary<string, short>();
		dictionary.Add("0100", 4);
		dictionary.Add("0101", 4);
		dictionary.Add("0102", 2);
		dictionary.Add("0103", 2);
		dictionary.Add("0104", 1);
		dictionary.Add("0105", 1);
		dictionary.Add("010A", 1);
		dictionary.Add("010B", 1);
		dictionary.Add("010C", 2);
		if (SharedSettings.Current.SpeedPID2Bytes)
		{
			dictionary.Add("010D", 2);
		}
		else
		{
			dictionary.Add("010D", 1);
		}
		dictionary.Add("010E", 1);
		dictionary.Add("010F", 1);
		dictionary.Add("0110", 2);
		dictionary.Add("0111", 1);
		dictionary.Add("0112", 1);
		dictionary.Add("0113", 1);
		dictionary.Add("0114", 2);
		dictionary.Add("0115", 2);
		dictionary.Add("0116", 2);
		dictionary.Add("0117", 2);
		dictionary.Add("0118", 2);
		dictionary.Add("0119", 2);
		dictionary.Add("011A", 2);
		dictionary.Add("011B", 2);
		dictionary.Add("011C", 1);
		dictionary.Add("011D", 1);
		dictionary.Add("011E", 1);
		dictionary.Add("011F", 2);
		dictionary.Add("0120", 1);
		dictionary.Add("0121", 2);
		dictionary.Add("0122", 2);
		dictionary.Add("0123", 2);
		dictionary.Add("0124", 4);
		dictionary.Add("0125", 4);
		dictionary.Add("0126", 4);
		dictionary.Add("0127", 4);
		dictionary.Add("0128", 4);
		dictionary.Add("0129", 4);
		dictionary.Add("012A", 4);
		dictionary.Add("012B", 4);
		dictionary.Add("012C", 1);
		dictionary.Add("012D", 1);
		dictionary.Add("012E", 1);
		dictionary.Add("012F", 1);
		dictionary.Add("0130", 1);
		dictionary.Add("0131", 2);
		dictionary.Add("0132", 2);
		dictionary.Add("0133", 1);
		dictionary.Add("0134", 4);
		dictionary.Add("0135", 4);
		dictionary.Add("0136", 4);
		dictionary.Add("0137", 4);
		dictionary.Add("0138", 4);
		dictionary.Add("0139", 4);
		dictionary.Add("013A", 4);
		dictionary.Add("013B", 4);
		dictionary.Add("013C", 2);
		dictionary.Add("013D", 2);
		dictionary.Add("013E", 2);
		dictionary.Add("013F", 2);
		dictionary.Add("0140", 1);
		dictionary.Add("0141", 4);
		dictionary.Add("0142", 2);
		dictionary.Add("0143", 2);
		dictionary.Add("0144", 2);
		dictionary.Add("0145", 1);
		dictionary.Add("0146", 1);
		dictionary.Add("0147", 1);
		dictionary.Add("0148", 1);
		dictionary.Add("0149", 1);
		dictionary.Add("014A", 1);
		dictionary.Add("014B", 1);
		dictionary.Add("014C", 1);
		dictionary.Add("014D", 2);
		dictionary.Add("014E", 2);
		dictionary.Add("014F", 4);
		dictionary.Add("0150", 4);
		dictionary.Add("0151", 1);
		dictionary.Add("0152", 1);
		dictionary.Add("0153", 2);
		dictionary.Add("0154", 2);
		dictionary.Add("0159", 2);
		dictionary.Add("015A", 1);
		dictionary.Add("015B", 1);
		dictionary.Add("015C", 1);
		dictionary.Add("015D", 2);
		dictionary.Add("015E", 2);
		dictionary.Add("015F", 1);
		dictionary.Add("0160", 1);
		dictionary.Add("0161", 1);
		dictionary.Add("0162", 1);
		dictionary.Add("0163", 2);
		dictionary.Add("0164", 5);
		dictionary.Add("0165", 2);
		dictionary.Add("017D", 1);
		dictionary.Add("017E", 1);
		dictionary.Add("0180", 1);
		dictionary.Add("0184", 1);
		return dictionary;
	}

	public static async Task ForceLearnOptimizationDictionary()
	{
		PID[] second = LiveDataPIDModel.PIDCollection.Where((PID pID) => pID != null && pID.Command.StartsWith("22", StringComparison.OrdinalIgnoreCase) && pID.Command.Length == 6).ToArray();
		List<PID> list = LiveDataPIDModel.PIDCollection.Where((PID pID) => pID != null && pID.Command.StartsWith("01", StringComparison.OrdinalIgnoreCase) && pID.Command.Length == 4 && !IsOptimizable("", pID.Command)).ToArray().Concat(second)
			.ToList();
		List<OBDRequest> list2 = new List<OBDRequest>();
		foreach (PID item in list)
		{
			LiveDataPIDModel.GetRequests(item, list2);
		}
		bool flag = !SharedSettings.Current.CANOptimizeMode22SelfLearningMode;
		foreach (OBDRequest item2 in list2)
		{
			if (flag)
			{
				item2.ResponseDecoded += Req_ResponseDecoded;
			}
			item2.Repeat = false;
		}
		App.OBDReader.ReplaceQueue(list2);
		await Task.Delay(1000);
		await App.OBDReader.WaitForCommandQueue();
		OBDRequestProducerStatic.UpdateOBDReaderRequests();
	}

	public static void ClearOptimizationDictionary()
	{
		SharedSettings.Current.CANOptimizeMode22DataLengthDictionary = "";
		LoadOptimizationDictionary(forceReload: true);
		ClearResponseCounterDictionary();
	}

	public static void ClearResponseCounterDictionary()
	{
		_KWPResponseCountDictionary = new Dictionary<string, Dictionary<string, int>>();
	}

	private static void Req_ResponseDecoded(OBDRequest request, byte[] data, bool decodeResult, string responseHeader)
	{
		if (decodeResult && data.Length != 0)
		{
			if ((request.Header == "6F1" && SharedSettings.Current.SelectedBrand == "BMW") || SharedSettings.Current.SelectedBrand == "Mini")
			{
				RecordDataLength(request.Header, request.Command, -1);
			}
			else
			{
				RecordDataLength(request.Header, request.Command, (short)data.Length);
			}
		}
		request.ResponseDecoded -= Req_ResponseDecoded;
	}

	public static void SetupRequestForLearning(OBDRequest request)
	{
		if (request != null && !(request is OBDMultiRequest))
		{
			if (request.Command.StartsWith("22") && request.Command.Length == 6)
			{
				request.ResponseDecoded += Req_ResponseDecoded;
			}
			else if (request.Command.StartsWith("01") && request.Command.Length == 4 && !IsOptimizable(request.Header, request.Command))
			{
				request.ResponseDecoded += Req_ResponseDecoded;
			}
			else if (request.Command.StartsWith("10") && request.Command.Length == 4)
			{
				request.ResponseDecoded += Req_ResponseDecoded;
			}
		}
	}

	public static string SetExpectedCounterForRequestCommand(OBDRequest request)
	{
		try
		{
			if (request == null)
			{
				return "";
			}
			if (!ELMSupportExpectedResponseCount)
			{
				return request.Command;
			}
			if (!SharedSettings.Current.ExpectedResponseCountOptimization)
			{
				return request.Command;
			}
			if (SharedSettings.Current.LongResponsesSafeMode)
			{
				return request.Command;
			}
			if (string.IsNullOrEmpty(request.Command))
			{
				return "";
			}
			if (request.Command.Length < 4)
			{
				return request.Command;
			}
			if (!request.Repeat)
			{
				return request.Command;
			}
			if (request.ELMFormat == ELMFormat.KWP || request.ELMFormat == ELMFormat.CAN11bit || request.ELMFormat == ELMFormat.CAN29bit)
			{
				string text = request.Command.Substring(0, 2);
				switch (text)
				{
				case "01":
				case "21":
				case "22":
				case "10":
					if (request.ELMFormat == ELMFormat.KWP && text == "01" && SharedSettings.Current.ExpectedResponseCountOptimizationAlways1ForKWPMode01)
					{
						return request.Command + "1";
					}
					if (KWPResponseCountDictionary.ContainsKey(request.Header))
					{
						if (KWPResponseCountDictionary[request.Header].TryGetValue(request.Command, out var value))
						{
							if (value >= 1 && value <= 15)
							{
								request.ResponseReceived += ExpectedLengthOptimizedRequestResponseReceived;
								return request.Command + value.ToString("X1");
							}
							return request.Command;
						}
						request.ResponseReceived -= KWPRequest_ResponseReceived;
						request.ResponseReceived += KWPRequest_ResponseReceived;
					}
					else
					{
						KWPResponseCountDictionary.Add(request.Header, new Dictionary<string, int>());
						request.ResponseReceived -= KWPRequest_ResponseReceived;
						request.ResponseReceived += KWPRequest_ResponseReceived;
					}
					break;
				}
			}
		}
		catch (Exception)
		{
		}
		return request.Command;
	}

	private static void ExpectedLengthOptimizedRequestResponseReceived(OBDRequest request, string data)
	{
		request.ResponseReceived -= ExpectedLengthOptimizedRequestResponseReceived;
		if (data.Contains('?'))
		{
			ELMSupportExpectedResponseCount = false;
			if (KWPResponseCountDictionary.TryGetValue(request.Header, out Dictionary<string, int> value) && value.ContainsKey(request.Command))
			{
				value.Remove(request.Command);
			}
		}
	}

	private static void KWPRequest_ResponseReceived(OBDRequest request, string data)
	{
		if (!string.IsNullOrEmpty(data))
		{
			if (data.Contains("NO DATA") || data.Contains("ERROR"))
			{
				request.ResponseReceived -= KWPRequest_ResponseReceived;
				request.ResponseDecoded -= Request_ExpectedDaResponseDecoded;
				return;
			}
			string[] array = OBDDataReader.FilterHexAndNewLineOnly(data).Split(new char[2] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
			RecordKWPResponsesCounter(request.Header, request.Command, array.Length);
			request.ResponseReceived -= KWPRequest_ResponseReceived;
			request.ResponseDecoded -= Request_ExpectedDaResponseDecoded;
			request.ResponseDecoded += Request_ExpectedDaResponseDecoded;
		}
	}

	private static void Request_ExpectedDaResponseDecoded(OBDRequest request, byte[] data, bool decodeResult, string responseHeader)
	{
		if (!decodeResult && KWPResponseCountDictionary.ContainsKey(request.Header) && KWPResponseCountDictionary[request.Header].ContainsKey(request.Command))
		{
			KWPResponseCountDictionary[request.Header].Remove(request.Command);
		}
		request.ResponseDecoded -= Request_ExpectedDaResponseDecoded;
	}

	public static void RecordKWPResponsesCounter(string header, string pid, int length)
	{
		if (header == null)
		{
			header = "";
		}
		lock (record_kwp_lock_object)
		{
			if (!KWPResponseCountDictionary.ContainsKey(header))
			{
				KWPResponseCountDictionary.TryAdd(header, new Dictionary<string, int>());
			}
			KWPResponseCountDictionary[header][pid] = length;
		}
	}

	public static void SetQueueReoptimize(IEnumerable<OBDRequest> queue)
	{
		if (SharedSettings.Current.AutomaticReoptimization && queue != null)
		{
			OBDRequest oBDRequest = queue.LastOrDefault();
			if (oBDRequest != null && !queue.All((OBDRequest oBDRequest2) => oBDRequest2 is OBDMultiRequest) && !queue.Any((OBDRequest oBDRequest2) => !oBDRequest2.Repeat) && !oBDRequest.Keys.ContainsKey("REOPTIMIZATION_PASSED"))
			{
				oBDRequest.ResponseDecoded -= Last_ResponseDecoded;
				oBDRequest.ResponseDecoded += Last_ResponseDecoded;
			}
		}
	}

	private static void Last_ResponseDecoded(OBDRequest request, byte[] data, bool decodeResult, string responseHeader)
	{
		request.ResponseDecoded -= Last_ResponseDecoded;
		request.Keys["REOPTIMIZATION_PASSED"] = "1";
		IEnumerable<OBDRequest> enumerable = Optimize(App.OBDReader.GetQueueCopy());
		OBDRequest oBDRequest = enumerable.LastOrDefault();
		if (oBDRequest != null)
		{
			oBDRequest.Keys["REOPTIMIZATION_PASSED"] = "1";
		}
		App.OBDReader.ReplaceQueue(enumerable);
	}
}
