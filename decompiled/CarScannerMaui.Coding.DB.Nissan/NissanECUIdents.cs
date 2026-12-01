using System;
using CarScannerMaui.Common;

namespace CarScannerMaui.Coding.DB.Nissan;

internal class NissanECUIdents
{
	public string RequestHeader { get; set; }

	public string N_SparePartsNumber { get; set; } = "";

	public string N_DiagnosticIdentificationCode { get; set; } = "";

	public string N1_SupplierNumber1 { get; set; } = "";

	public string N1_SupplierNumber2 { get; set; } = "";

	public string N_HardwareNumber { get; set; } = "";

	public string N_SoftwareNumber { get; set; } = "";

	public string N_EditionNumber { get; set; } = "";

	public string N_CalibrationNumber { get; set; } = "";

	public string N_OtherSystemFeatures { get; set; } = "";

	public string N_ManufacturerIdentificationCode { get; set; } = "";

	public bool IsEmpty
	{
		get
		{
			if (N_SparePartsNumber == "" && N_DiagnosticIdentificationCode == "" && N1_SupplierNumber1 == "" && N1_SupplierNumber2 == "" && N_HardwareNumber == "" && N_SoftwareNumber == "" && N_ManufacturerIdentificationCode == "")
			{
				return true;
			}
			return false;
		}
	}

	public static NissanECUIdents From2183(string requestHeader, byte[] data)
	{
		NissanECUIdents nissanECUIdents = new NissanECUIdents();
		try
		{
			nissanECUIdents.RequestHeader = requestHeader;
			nissanECUIdents.N_SparePartsNumber = BitHelpers.ByteArrayToHexString(new byte[5]
			{
				data[0],
				data[1],
				data[2],
				data[3],
				data[4]
			});
			nissanECUIdents.N_DiagnosticIdentificationCode = data[5].ToString("X2");
			nissanECUIdents.N1_SupplierNumber1 = data[7].ToString("X2");
			nissanECUIdents.N1_SupplierNumber2 = data[8].ToString("X2") + data[9].ToString("X2");
			nissanECUIdents.N_HardwareNumber = data[9].ToString("X2") + data[10].ToString("X2") + data[11].ToString("X2") + data[12].ToString("X2") + data[13].ToString("X2");
			nissanECUIdents.N_SoftwareNumber = data[14].ToString("X2") + data[15].ToString("X2");
			nissanECUIdents.N_EditionNumber = data[16].ToString("X2") + data[17].ToString("X2");
			nissanECUIdents.N_CalibrationNumber = data[18].ToString("X2") + data[19].ToString("X2");
			nissanECUIdents.N_OtherSystemFeatures = data[20].ToString("X2") + data[21].ToString("X2") + data[22].ToString("X2");
			nissanECUIdents.N_ManufacturerIdentificationCode = data[23].ToString("X2");
		}
		catch (Exception)
		{
		}
		return nissanECUIdents;
	}

	public override bool Equals(object obj)
	{
		if (obj == null)
		{
			return false;
		}
		if (!(obj is NissanECUIdents))
		{
			return false;
		}
		NissanECUIdents nissanECUIdents = (NissanECUIdents)obj;
		if (N_SparePartsNumber == nissanECUIdents.N_SparePartsNumber && N_DiagnosticIdentificationCode == nissanECUIdents.N_DiagnosticIdentificationCode && N1_SupplierNumber1 == nissanECUIdents.N1_SupplierNumber1 && N1_SupplierNumber2 == nissanECUIdents.N1_SupplierNumber2 && N_HardwareNumber == nissanECUIdents.N_HardwareNumber && N_SoftwareNumber == nissanECUIdents.N_SoftwareNumber && N_EditionNumber == nissanECUIdents.N_EditionNumber && N_CalibrationNumber == nissanECUIdents.N_CalibrationNumber && N_OtherSystemFeatures == nissanECUIdents.N_OtherSystemFeatures && N_ManufacturerIdentificationCode == nissanECUIdents.N_ManufacturerIdentificationCode)
		{
			return true;
		}
		return false;
	}
}
