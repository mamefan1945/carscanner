using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CarScannerMaui.Common;
using CarScannerMaui.OBD2;
using CarScannerMaui.Settings;

namespace CarScannerMaui.Coding.DB.Renault;

internal class RenaultUnitsDetector
{
	private List<RenaultCodingECU> ECUs;

	public RenaultUnitsDetector()
	{
		LoadECUCollection();
	}

	private void LoadECUCollection()
	{
		ECUs = PackageFileReader.DeserilzeFromEmbeddedFileUsingStream<List<RenaultCodingECU>>("Renault.renault.db");
	}

	private Dictionary<string, string> GetCANIdDictionary(List<RenaultCodingECU> ecus)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		foreach (RenaultCodingECU ecu in ecus)
		{
			dictionary[ecu.RequestHeader] = ecu.ResponseHeader;
		}
		return dictionary;
	}

	public async Task<string[]> GetFileNames(IProgress<string> progress)
	{
		List<RenaultCodingECU> found_ecus = new List<RenaultCodingECU>();
		RenaultECUIdents[] array = await GetECUIdents(progress);
		foreach (RenaultECUIdents ident in array)
		{
			ident.RequestHeader = ident.RequestHeader.ToUpper();
			ident.soft = ident.soft.ToUpper();
			ident.supplier = ident.supplier.ToUpper();
			ident.version = ident.version.ToUpper();
			List<RenaultCodingECU> list = (from ecu in ECUs.Where((RenaultCodingECU renaultCodingECU3) => renaultCodingECU3.RequestHeader == ident.RequestHeader).ToList()
				where ecu.Idents.Any((RenaultECUIdents renaultECUIdents) => renaultECUIdents.PartiallyEquals(ident))
				select ecu).ToList();
			if (ident.RequestHeader == "7E0")
			{
				RenaultCodingECU renaultCodingECU = list.FirstOrDefault((RenaultCodingECU renaultCodingECU3) => renaultCodingECU3.Filename == "RenaultFapVer1");
				if (renaultCodingECU != null)
				{
					found_ecus.Add(renaultCodingECU);
					list.Remove(renaultCodingECU);
				}
				renaultCodingECU = list.FirstOrDefault((RenaultCodingECU renaultCodingECU3) => renaultCodingECU3.Filename == "RenaultFapVer2");
				if (renaultCodingECU != null)
				{
					found_ecus.Add(renaultCodingECU);
					list.Remove(renaultCodingECU);
				}
				renaultCodingECU = list.FirstOrDefault((RenaultCodingECU renaultCodingECU3) => renaultCodingECU3.Filename == "RenaultFapVer3");
				if (renaultCodingECU != null)
				{
					found_ecus.Add(renaultCodingECU);
					list.Remove(renaultCodingECU);
				}
			}
			RenaultCodingECU renaultCodingECU2 = list.FirstOrDefault();
			if (renaultCodingECU2 == null)
			{
				continue;
			}
			if (list.Count > 1)
			{
				int num2 = renaultCodingECU2.Idents.Max((RenaultECUIdents renaultECUIdents) => renaultECUIdents.PartiallyEqualsPoints(ident));
				for (int num3 = 1; num3 < list.Count; num3++)
				{
					int num4 = list[num3].Idents.Max((RenaultECUIdents renaultECUIdents) => renaultECUIdents.PartiallyEqualsPoints(ident));
					if (num4 > num2)
					{
						num2 = num4;
						renaultCodingECU2 = list[num3];
					}
				}
			}
			found_ecus.Add(renaultCodingECU2);
		}
		return found_ecus.Select((RenaultCodingECU renaultCodingECU3) => renaultCodingECU3.Filename).ToArray();
	}

	private async Task<RenaultECUIdents[]> GetECUIdents(IProgress<string> progress)
	{
		Dictionary<string, string> headers = GetCANIdDictionary(ECUs);
		headers["7E0"] = "7E8";
		headers["7E1"] = "7E9";
		List<RenaultECUIdents> idents = new List<RenaultECUIdents>();
		int total = headers.Keys.Count;
		int current = 0;
		foreach (string key in headers.Keys)
		{
			string requestHeader = key;
			current++;
			progress.Report($"[{current}/{total}]");
			string responseHeader = headers[requestHeader];
			string text = "ATFCSH" + requestHeader + ";ATFCSD300000;ATFCSM1;ATCRA" + responseHeader;
			string text2 = "ATAR;ATFCSM0";
			if (requestHeader == "740" || requestHeader == "744")
			{
				text = $"ATFCSH{requestHeader};ATFCSD300000;ATFCSM1;ATCRA{responseHeader};ATSTFF";
				text2 = "ATAR;ATFCSM0;ATSTDEF";
			}
			if (requestHeader != null && requestHeader.StartsWith("7E"))
			{
				text = "ATFCSM0;ATCRA" + responseHeader;
			}
			if (requestHeader.Length == 3)
			{
				text = "ATSP6;" + text;
				text2 += ";ATSPDEF;";
			}
			if (requestHeader.Length == 8 || (requestHeader.Length == 6 && requestHeader.StartsWith("DA")))
			{
				text = "ATSP7;" + text;
				text2 += ";ATSPDEF;";
			}
			if (requestHeader.Length == 8)
			{
				string text3 = ";ATCP" + requestHeader.Substring(0, 2) + ";";
				requestHeader = requestHeader.Substring(2);
				text += text3;
			}
			RenaultECUIdents currentIdent = new RenaultECUIdents();
			OBDRequest oBDRequest = new OBDRequest("220121", requestHeader, text, text2, Repeat: false);
			oBDRequest.ResponseDecoded += (OBDRequest request, byte[] data, bool decodeResult, string decodedResponseHeader) =>
			{
				if (data != null && data.Length != 0)
				{
					currentIdent = RenaultECUIdents.FromLada220121(requestHeader, data);
				}
			};
			OBDRequest oBDRequest2 = new OBDRequest("220125", requestHeader, text, text2, Repeat: false);
			oBDRequest2.ResponseDecoded += (OBDRequest request, byte[] data, bool decodeResult, string decodedResponseHeader) =>
			{
				if (data != null && data.Length != 0)
				{
					currentIdent.soft = RenaultECUIdents.GetSoftFromLada220125(data);
				}
			};
			OBDRequest oBDRequest3 = new OBDRequest("22F1A0", requestHeader, text, text2, Repeat: false);
			oBDRequest3.ResponseDecoded += (OBDRequest request, byte[] data, bool decodeResult, string decodedResponseHeader) =>
			{
				if (data != null && data.Length != 0)
				{
					currentIdent.diagversion = data[0];
				}
			};
			OBDRequest oBDRequest4 = new OBDRequest("22F18A", requestHeader, text, text2, Repeat: false);
			oBDRequest4.ResponseDecoded += (OBDRequest request, byte[] data, bool decodeResult, string decodedResponseHeader) =>
			{
				if (data != null && data.Length != 0)
				{
					currentIdent.supplier = Encoding.ASCII.GetString(data).Trim();
				}
			};
			OBDRequest oBDRequest5 = new OBDRequest("22F194", requestHeader, text, text2, Repeat: false);
			oBDRequest5.ResponseDecoded += (OBDRequest request, byte[] data, bool decodeResult, string decodedResponseHeader) =>
			{
				if (data != null && data.Length != 0)
				{
					currentIdent.soft = Encoding.ASCII.GetString(data).Trim();
				}
			};
			OBDRequest oBDRequest6 = new OBDRequest("22F195", requestHeader, text, text2, Repeat: false);
			oBDRequest6.ResponseDecoded += (OBDRequest request, byte[] data, bool decodeResult, string decodedResponseHeader) =>
			{
				if (data != null && data.Length != 0)
				{
					currentIdent.version = Encoding.ASCII.GetString(data).Trim();
				}
			};
			OBDRequest oBDRequest7 = new OBDRequest("2180", requestHeader, text, text2, Repeat: false)
			{
				ELMFormat = ELMFormat.CAN11bit,
				ForceManualFlowControl = SharedSettings.Current.ForceUseManualFlowControlForCodingOperations
			};
			oBDRequest7.ResponseDecoded += (OBDRequest request, byte[] data, bool decodeResult, string decodedResponseHeader) =>
			{
				if (data != null && data.Length != 0)
				{
					RenaultECUIdents renaultECUIdents = RenaultECUIdents.From2180(requestHeader, data);
					if (renaultECUIdents != null && !renaultECUIdents.IsEmpty)
					{
						currentIdent = renaultECUIdents;
						App.OBDReader.RemoveFromQueue((OBDRequest oBDRequest9) => oBDRequest9.Header == request.Header);
					}
				}
			};
			OBDRequest oBDRequest8 = new OBDRequest("10C0", requestHeader, text, text2, Repeat: false);
			oBDRequest8.ResponseReceived += (OBDRequest request, string data) =>
			{
				if (request.Command == "10C0" && data != null && data.Contains("NO DATA") && (request.Header == "744" || request.Header == "74D" || request.Header == "742" || request.Header == "7E0" || request.Header == "DAF115" || request.Header == "18DAF115"))
				{
					request.Command = "1003";
					App.OBDReader.InsertRequestInQueue(request);
				}
				else if (string.IsNullOrEmpty(data) || data.Contains("NO DATA") || data.Contains("ERROR") || !data.Contains(responseHeader))
				{
					App.OBDReader.RemoveFromQueue((OBDRequest oBDRequest9) => oBDRequest9.Header == request.Header);
				}
			};
			List<OBDRequest> requests = new List<OBDRequest> { oBDRequest8, oBDRequest7, oBDRequest3, oBDRequest4, oBDRequest5, oBDRequest6 };
			if (requestHeader == "743")
			{
				switch (SharedSettings.Current.SelectedBrand)
				{
				case "Lada":
				case "VAZ":
				case "Лада":
				case "ВАЗ":
					requests.Add(oBDRequest);
					requests.Add(oBDRequest2);
					break;
				}
			}
			foreach (OBDRequest item2 in requests)
			{
				item2.ELMFormat = ELMFormat.CAN11bit;
				item2.ForceManualFlowControl = false;
			}
			App.OBDReader.ReplaceQueue(requests);
			await App.OBDReader.WaitForCommandQueue();
			if (!currentIdent.IsEmpty)
			{
				currentIdent.RequestHeader = requestHeader;
				idents.Add(currentIdent);
				continue;
			}
			foreach (OBDRequest item3 in requests)
			{
				item3.ELMFormat = ELMFormat.CAN11bit;
				item3.ForceManualFlowControl = true;
			}
			OBDRequest item = ((!string.IsNullOrEmpty(SharedSettings.Current.DetectECUConnectionPID)) ? new OBDRequest(SharedSettings.Current.DetectECUConnectionPID, Repeat: false) : App.OBDReader.GetDefaultPidRequest());
			requests.Insert(0, item);
			App.OBDReader.ReplaceQueue(requests);
			await App.OBDReader.WaitForCommandQueue();
			if (!currentIdent.IsEmpty)
			{
				currentIdent.RequestHeader = requestHeader;
				idents.Add(currentIdent);
			}
		}
		return idents.ToArray();
	}
}
