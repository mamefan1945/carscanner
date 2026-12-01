using System;
using System.Collections.Generic;
using System.Linq;
using CarScannerMaui.ECUModels;

namespace CarScannerMaui.Coding.DB.MQB;

internal static class SFDBuilder
{
	public static IEnumerable<ICodingContainer> BuildSFD()
	{
		List<IECU> list = VAGECU.ECUs.Where((IECU iECU) => !string.IsNullOrEmpty(iECU.RequestHeader) && (iECU is VAGECU || iECU is VAG29bitECU)).ToList();
		List<CustomizableCodingTemplate> list2 = new List<CustomizableCodingTemplate>(list.Count * 3);
		foreach (IECU item4 in list)
		{
			try
			{
				item4.Protocol.ToString();
				string requestHeader = item4.RequestHeader;
				if (item4 is VAG29bitECU vAG29bitECU)
				{
					requestHeader = vAG29bitECU.CANPriority + vAG29bitECU.RequestHeader;
				}
				string name = item4.Name;
				SFDActivationRequestReadVar2 item = new SFDActivationRequestReadVar2(name + ": Get activation request", requestHeader, item4.ResponseHeader, item4.Protocol.ToString());
				SFDActivationWriteToken item2 = new SFDActivationWriteToken(name + ": Write access token", requestHeader, item4.ResponseHeader, item4.Protocol.ToString());
				SFDActivationWriteToken item3 = new SFDActivationWriteToken(name + ": Lock unit", requestHeader, item4.ResponseHeader, item4.Protocol.ToString());
				list2.Add(item);
				list2.Add(item2);
				list2.Add(item3);
			}
			catch (Exception)
			{
			}
		}
		return list2;
	}
}
