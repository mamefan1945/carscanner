using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using CarScannerMaui.Common;
using CarScannerMaui.ECUModels;
using CarScannerMaui.OBD2;
using CarScannerMaui.OBD2.VWTP20;

namespace CarScannerMaui.DTCv2;

internal class VagUDSSupportedUnitsDetector : ISupportedUnitsDetector
{
	public async Task<List<IECU>> DetectSupported(IEnumerable<IECU> allUnits)
	{
		if (await CheckForVWTPGate())
		{
			return new List<IECU>(0);
		}
		List<IECU> result = new List<IECU>();
		result.AddRange(allUnits.Where((IECU iECU) => iECU is OBD2Can11bitECU || iECU is OBD2Can29bitECU));
		List<IECU> list = await DetectSupportedFrom222A2A(allUnits);
		result.AddRange(list.Distinct());
		if (list.Count > 0)
		{
			foreach (IECU item in list)
			{
				if (item is IVagECU vagECU)
				{
					vagECU.IsDetectedAsExisting = true;
				}
			}
			return list;
		}
		result.AddRange((await DetectSupportedMQB(allUnits)).Distinct());
		result = ((App.OBDReader.CurrentELMFormat != ELMFormat.CAN29bit) ? (from iECU in result
			orderby iECU is OBD2Can11bitECU || iECU is OBD2Can29bitECU descending, iECU is VAGECU descending, iECU.Name
			select iECU).ToList() : (from iECU in result
			orderby iECU is OBD2Can11bitECU || iECU is OBD2Can29bitECU descending, iECU is VAG29bitECU descending, iECU.Name
			select iECU).ToList());
		foreach (IECU item2 in result)
		{
			if (item2 is IVagECU vagECU2)
			{
				vagECU2.IsDetectedAsExisting = true;
			}
		}
		return result;
	}

	public async Task<List<IECU>> DetectSupportedFrom222A2A(IEnumerable<IECU> allUnits)
	{
		List<IECU> result = new List<IECU>();
		OBDRequest oBDRequest = new OBDRequest("222A2A", "710", "ATSP6;ATFCSH710;ATFCSD300000;ATFCSM1;ATCRA77A", "ATAR;ATFCSM0;ATSPDEF", Repeat: false);
		oBDRequest.ResponseDecoded += (OBDRequest request, byte[] data, bool decodeResult, string responseHeader) =>
		{
			if (data != null && data.Length != 0)
			{
				foreach (byte b2 in data)
				{
					string ident = b2.ToString("X2") + ".";
					IEnumerable<IECU> enumerable = allUnits.Where((IECU iECU) => iECU.Name.StartsWith(ident, StringComparison.OrdinalIgnoreCase));
					if (enumerable != null)
					{
						result.AddRange(enumerable);
					}
				}
			}
		};
		App.OBDReader.ReplaceQueue(oBDRequest);
		await App.OBDReader.WaitForCommandQueue();
		await Task.Delay(200);
		result = (from iECU in result.Distinct()
			orderby iECU is VAGECU descending, iECU.Name
			select iECU).ToList();
		return result;
	}

	public async Task<List<IECU>> DetectSupportedMQB(IEnumerable<IECU> allUnits)
	{
		List<IECU> result = new List<IECU>();
		byte[] installedUnitsRawData = null;
		byte[] codedUnitsRawData = null;
		byte[] eventsUnitsRawData = null;
		byte[] mebUnitsRawData = null;
		OBDRequest oBDRequest = new OBDRequest("222A26", "710", "ATSP6;ATFCSH710;ATFCSD300000;ATFCSM1;ATCRA77A", "ATAR;ATFCSM0;ATSPDEF", Repeat: false);
		oBDRequest.ResponseDecoded += (OBDRequest request, byte[] data, bool decodeResult, string responseHeader) =>
		{
			if (data != null && data.Length != 0)
			{
				installedUnitsRawData = data;
				IECU iECU = allUnits.FirstOrDefault((IECU iECU2) => iECU2.RequestHeader == "710");
				if (iECU != null)
				{
					result.Add(iECU);
				}
			}
		};
		OBDRequest oBDRequest2 = new OBDRequest("2204A3", "710", "ATSP6;ATFCSH710;ATFCSD300000;ATFCSM1;ATCRA77A", "ATAR;ATFCSM0;ATSPDEF", Repeat: false);
		oBDRequest2.ResponseDecoded += (OBDRequest request, byte[] data, bool decodeResult, string responseHeader) =>
		{
			if (data != null && data.Length != 0)
			{
				codedUnitsRawData = data;
				IECU iECU = allUnits.FirstOrDefault((IECU iECU2) => iECU2.RequestHeader == "710");
				if (iECU != null)
				{
					result.Add(iECU);
				}
			}
		};
		OBDRequest oBDRequest3 = new OBDRequest("222A28", "710", "ATSP6;ATFCSH710;ATFCSD300000;ATFCSM1;ATCRA77A", "ATAR;ATFCSM0;ATSPDEF", Repeat: false);
		oBDRequest3.ResponseDecoded += (OBDRequest request, byte[] data, bool decodeResult, string responseHeader) =>
		{
			if (data != null && data.Length != 0)
			{
				eventsUnitsRawData = data;
				IECU iECU = allUnits.FirstOrDefault((IECU iECU2) => iECU2.RequestHeader == "710");
				if (iECU != null)
				{
					result.Add(iECU);
				}
			}
		};
		OBDRequest oBDRequest4 = new OBDRequest("22F1B7", "710", "ATSP6;ATFCSH710;ATFCSD300000;ATFCSM1;ATCRA77A", "ATAR;ATFCSM0;ATSPDEF", Repeat: false);
		oBDRequest4.ResponseDecoded += (OBDRequest request, byte[] data, bool decodeResult, string responseHeader) =>
		{
			if (data != null && data.Length != 0)
			{
				mebUnitsRawData = data;
				IECU iECU = allUnits.FirstOrDefault((IECU iECU2) => iECU2.RequestHeader == "710");
				if (iECU != null)
				{
					result.Add(iECU);
				}
			}
		};
		App.OBDReader.ReplaceQueue(new OBDRequest[4] { oBDRequest, oBDRequest2, oBDRequest3, oBDRequest4 });
		await App.OBDReader.WaitForCommandQueue();
		await Task.Delay(200);
		if (installedUnitsRawData == null && codedUnitsRawData == null && mebUnitsRawData == null)
		{
			return result;
		}
		if (mebUnitsRawData != null)
		{
			using MemoryStream memoryStream = new MemoryStream(mebUnitsRawData);
			while (memoryStream.Position < memoryStream.Length)
			{
				int num = memoryStream.ReadByte() * 256 + memoryStream.ReadByte();
				string address11bit = (1792 + num).ToString("X3");
				string address29bit = (16515072 + num).ToString("X6");
				IEnumerable<IECU> enumerable = allUnits.Where((IECU iECU) => iECU.RequestHeader == address11bit || iECU.RequestHeader == address29bit);
				if (enumerable == null)
				{
					continue;
				}
				foreach (IECU item in enumerable)
				{
					if (!result.Contains(item))
					{
						result.Add(item);
					}
				}
			}
		}
		foreach (byte[] item2 in new List<byte[]>(3) { installedUnitsRawData, codedUnitsRawData, eventsUnitsRawData })
		{
			if (item2 == null)
			{
				continue;
			}
			List<bool> list = new List<bool>();
			foreach (byte b2 in item2)
			{
				for (int num3 = 0; num3 < 8; num3++)
				{
					list.Add(BitHelpers.GetBit_0_7(b2, num3));
				}
			}
			for (int num4 = 0; num4 < list.Count; num4++)
			{
				if (!list[num4])
				{
					continue;
				}
				string address11bit2 = (1792 + num4).ToString("X3");
				string address29bit2 = (16515072 + num4).ToString("X6");
				if (num4 == 118)
				{
					address11bit2 = "7E0";
				}
				if (num4 == 119)
				{
					address11bit2 = "7E1";
				}
				if (num4 == 0)
				{
					address11bit2 = "710";
				}
				IEnumerable<IECU> enumerable2 = allUnits.Where((IECU iECU) => iECU.RequestHeader == address11bit2 || iECU.RequestHeader == address29bit2);
				if (enumerable2 == null)
				{
					continue;
				}
				foreach (IECU item3 in enumerable2)
				{
					if (!result.Contains(item3))
					{
						result.Add(item3);
					}
					if (item2 == eventsUnitsRawData)
					{
						item3.Highlighted = true;
					}
				}
			}
		}
		return result;
	}

	private async Task<bool> CheckForVWTPGate()
	{
		bool result = false;
		OBDRequest oBDRequest = VWTPManager.BuildRequest("1089", "19", repeat: false);
		oBDRequest.ResponseReceived += (OBDRequest request, string data) =>
		{
			if ((data != null && data.Contains("5089")) || data.Contains("7F10"))
			{
				result = true;
			}
		};
		App.OBDReader.ReplaceQueue(oBDRequest);
		await App.OBDReader.WaitForCommandQueue();
		await Task.Delay(100);
		return result;
	}
}
