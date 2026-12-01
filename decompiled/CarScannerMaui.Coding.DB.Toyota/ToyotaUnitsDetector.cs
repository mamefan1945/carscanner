using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CarScannerMaui.OBD2;

namespace CarScannerMaui.Coding.DB.Toyota;

internal class ToyotaUnitsDetector
{
	public async Task<List<CustomizableCodingTemplate>> CheckAvailableCodings(List<CustomizableCodingTemplate> codings, IProgress<string> progress)
	{
		List<CustomizableCodingTemplate> result = codings.ToList();
		try
		{
			List<KeyValuePair<string, string>> headers = GetHeaders(codings);
			List<OBDRequest> requests = new List<OBDRequest>(headers.Count);
			int progressCounter = 1;
			foreach (KeyValuePair<string, string> item in headers)
			{
				string key = item.Key;
				string extAddr = item.Value;
				OBDRequest oBDRequestForUnit = GetOBDRequestForUnit("3E", key, extAddr);
				oBDRequestForUnit.ResponseReceived += (OBDRequest req, string response) =>
				{
					progress?.Report($"1/2 ({progressCounter * 100 / headers.Count}%)");
					int num2 = progressCounter;
					progressCounter = num2 + 1;
					if (!response.Contains("7F3E") && !response.Contains("7E") && !response.Contains("7F 3E"))
					{
						result.RemoveAll((CustomizableCodingTemplate customizableCodingTemplate) => customizableCodingTemplate.GetRequestHeaderForELM327() == req.Header && customizableCodingTemplate.ExtendedAddress == extAddr);
					}
				};
				requests.Add(oBDRequestForUnit);
			}
			App.OBDReader.ReplaceQueue(requests);
			await App.OBDReader.WaitForCommandQueue();
			headers = GetHeaders(result);
			requests.Clear();
			List<ToyotaA8Item> A8items = new List<ToyotaA8Item>();
			progressCounter = 1;
			foreach (KeyValuePair<string, string> item2 in headers)
			{
				try
				{
					string key2 = item2.Key;
					string extAddr2 = item2.Value;
					string[] array = new string[2] { "A801", "A803" };
					for (int num = 0; num < array.Length; num++)
					{
						OBDRequest oBDRequestForUnit2 = GetOBDRequestForUnit(array[num], key2, extAddr2);
						oBDRequestForUnit2.ForceManualFlowControl = false;
						oBDRequestForUnit2.ResponseReceived += (OBDRequest req, string response) =>
						{
							progress?.Report($"2/2 ({progressCounter * 100 / (headers.Count * 2)}%)");
							int num2 = progressCounter;
							progressCounter = num2 + 1;
							List<ToyotaA8Item> collection = ToyotaA8Parser.ParseResponse(req, extAddr2, response);
							A8items.AddRange(collection);
						};
						requests.Add(oBDRequestForUnit2);
					}
				}
				catch (Exception)
				{
				}
			}
			App.OBDReader.ReplaceQueue(requests);
			await App.OBDReader.WaitForCommandQueue();
			foreach (CustomizableCodingTemplate coding in result)
			{
				try
				{
					string codingId = coding.WriteModeAndAddress.Substring(2);
					ToyotaA8Item toyotaA8Item = A8items.FirstOrDefault((ToyotaA8Item toyotaA8Item2) => toyotaA8Item2.Type == ToyotaA8Item.ItemTypes.WriteA803 && toyotaA8Item2.CanIdHex == coding.GetRequestHeaderForELM327() && toyotaA8Item2.ExtendedAddress == coding.ExtendedAddress && toyotaA8Item2.IdHex == codingId);
					if (toyotaA8Item != null)
					{
						coding.PreWriteDataProcessor = toyotaA8Item;
					}
				}
				catch (Exception)
				{
				}
			}
			List<CustomizableCodingTemplate> source = result.Where((CustomizableCodingTemplate customizableCodingTemplate) => customizableCodingTemplate.PreWriteDataProcessor != null && customizableCodingTemplate.PreWriteDataProcessor is ToyotaA8Item).ToList();
			result = source.Where((CustomizableCodingTemplate customizableCodingTemplate) => (customizableCodingTemplate.PreWriteDataProcessor as ToyotaA8Item).CheckIfCodingIsSupported(customizableCodingTemplate)).ToList();
		}
		catch (Exception ex3)
		{
			App.OBDReader.DebugWrite(ex3.ToString());
		}
		return result;
	}

	public async Task ReadAllUnits(IProgress<string> progress)
	{
		List<KeyValuePair<string, string>> headers = new List<KeyValuePair<string, string>>
		{
			new KeyValuePair<string, string>("700", ""),
			new KeyValuePair<string, string>("750", "B5"),
			new KeyValuePair<string, string>("7C0", ""),
			new KeyValuePair<string, string>("750", "40"),
			new KeyValuePair<string, string>("7C4", ""),
			new KeyValuePair<string, string>("750", "67"),
			new KeyValuePair<string, string>("750", "B6"),
			new KeyValuePair<string, string>("750", "41"),
			new KeyValuePair<string, string>("750", "E0"),
			new KeyValuePair<string, string>("750", "90"),
			new KeyValuePair<string, string>("750", "91"),
			new KeyValuePair<string, string>("750", "92"),
			new KeyValuePair<string, string>("750", "93"),
			new KeyValuePair<string, string>("750", "B9"),
			new KeyValuePair<string, string>("750", "A1"),
			new KeyValuePair<string, string>("750", "A2"),
			new KeyValuePair<string, string>("750", "A4"),
			new KeyValuePair<string, string>("750", "A7"),
			new KeyValuePair<string, string>("750", "B8"),
			new KeyValuePair<string, string>("750", "AB"),
			new KeyValuePair<string, string>("750", "80"),
			new KeyValuePair<string, string>("750", "83"),
			new KeyValuePair<string, string>("750", "85"),
			new KeyValuePair<string, string>("750", "8A"),
			new KeyValuePair<string, string>("750", "8B"),
			new KeyValuePair<string, string>("750", "8C"),
			new KeyValuePair<string, string>("750", "8D"),
			new KeyValuePair<string, string>("750", "DC"),
			new KeyValuePair<string, string>("750", "C7"),
			new KeyValuePair<string, string>("750", "70"),
			new KeyValuePair<string, string>("750", "36"),
			new KeyValuePair<string, string>("750", "44"),
			new KeyValuePair<string, string>("791", ""),
			new KeyValuePair<string, string>("799", ""),
			new KeyValuePair<string, string>("781", ""),
			new KeyValuePair<string, string>("789", ""),
			new KeyValuePair<string, string>("750", "A8"),
			new KeyValuePair<string, string>("750", "4F"),
			new KeyValuePair<string, string>("750", "B0"),
			new KeyValuePair<string, string>("750", "AE"),
			new KeyValuePair<string, string>("750", "69"),
			new KeyValuePair<string, string>("750", "D3"),
			new KeyValuePair<string, string>("750", "F3"),
			new KeyValuePair<string, string>("7B0", ""),
			new KeyValuePair<string, string>("7E0", ""),
			new KeyValuePair<string, string>("750", "2A")
		};
		List<OBDRequest> list = new List<OBDRequest>(headers.Count * 3);
		List<ToyotaA8Item> A8items = new List<ToyotaA8Item>();
		int progressCounter = 1;
		foreach (KeyValuePair<string, string> item in headers)
		{
			try
			{
				string key = item.Key;
				string extAddr = item.Value;
				string[] array = new string[3] { "A801", "A803", "222000" };
				for (int num = 0; num < array.Length; num++)
				{
					OBDRequest oBDRequestForUnit = GetOBDRequestForUnit(array[num], key, extAddr);
					oBDRequestForUnit.ForceManualFlowControl = false;
					oBDRequestForUnit.ResponseReceived += (OBDRequest req, string response) =>
					{
						progress?.Report($"{progressCounter * 100 / (headers.Count * 3)}%");
						int num2 = progressCounter;
						progressCounter = num2 + 1;
						List<ToyotaA8Item> collection = ToyotaA8Parser.ParseResponse(req, extAddr, response);
						A8items.AddRange(collection);
					};
					list.Add(oBDRequestForUnit);
				}
			}
			catch (Exception)
			{
			}
		}
		App.OBDReader.ReplaceQueue(list);
		await App.OBDReader.WaitForCommandQueue();
	}

	private List<KeyValuePair<string, string>> GetHeaders(List<CustomizableCodingTemplate> codings)
	{
		List<KeyValuePair<string, string>> list = new List<KeyValuePair<string, string>>();
		foreach (CustomizableCodingTemplate coding in codings)
		{
			string requestHeaderForELM = coding.GetRequestHeaderForELM327();
			string extendedAddress = coding.ExtendedAddress;
			KeyValuePair<string, string> kvp = new KeyValuePair<string, string>(requestHeaderForELM, extendedAddress);
			if (!list.Any((KeyValuePair<string, string> keyValuePair) => keyValuePair.Key == kvp.Key && keyValuePair.Value == kvp.Value))
			{
				list.Add(kvp);
			}
		}
		return list;
	}

	internal static OBDRequest GetOBDRequestForUnit(string cmd, string requestHeader, string extenededAddress)
	{
		string possibleResponseHeader = CAN11bitHelper.GetPossibleResponseHeader(requestHeader, "Toyota", null);
		string text = "";
		string text2 = "";
		if (string.IsNullOrEmpty(extenededAddress))
		{
			text = "ATFCSH" + requestHeader + ";ATFCSD300010;ATFCSM1;ATAL;ATCRA" + possibleResponseHeader;
			text2 = "ATFCSM0;ATD;ATSP6;ATE0;ATH1;ATS0;ATSTDEF";
		}
		else
		{
			text = $"ATFCSH{requestHeader};ATFCSD{extenededAddress}300010;ATFCSM1;ATAL;ATCRA{possibleResponseHeader};ATCEA{extenededAddress};ATTA{extenededAddress}";
			text2 = "ATFCSM0;ATD;ATSP6;ATE0;ATH1;ATS0;ATSTDEF";
		}
		return new OBDRequest(cmd, requestHeader, text, text2, Repeat: false)
		{
			ELMFormat = ELMFormat.CAN11bit
		};
	}
}
