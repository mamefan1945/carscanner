using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Xml.Linq;
using CarScannerMaui.Common;
using Microsoft.Maui.Storage;

namespace CarScannerMaui.Coding.DB.MQB;

internal class RKDSDatasetCoding : MQBParametrizeBase
{
	private RKDSEcu ecu;

	protected string EcuPartAndSW = "";

	public RKDSGenerator Model { get; private set; }

	public RKDSDatasetCoding()
	{
		Group = CodingGroup.TPMS;
		Name = Translate.GetString("codingDB_VagRKDS_Name");
		Description = Translate.GetString("codingDB_VagRKDS_Description");
		InnerDescription = Translate.GetString("codingDB_VagRKDS_InnerDescription");
		RequestHeader = VagUnitHelper.GetRequestHeaderForMQBUnit("65");
		ResponseHeader = VagUnitHelper.GetResponseHeaderForMQBUnit("65");
		Address = 8259584;
		DataLength = 2048;
		DataLengthFormatLength = 2;
		AddressFormatLength = 4;
		ValueType = AdaptationValueTypes.MQBRKDSGenerator;
		Password = "20103";
		PreReadCommands = "1003;1040;2704;22F182";
		PreWriteCommands = "700:1083;1003;1040;22F1A0;22F1A1;22F1A4;22F182;2704;2EF198;2EF199;31010300030100;31030300;";
		PostWriteCommands = "310102EF030100;310302EF;2EF1A0;2EF1A1;2EF1A4;1102;1003;14FFFFFF;";
		Model = new RKDSGenerator();
	}

	public override async Task<CodingRequestResult> UpdateCurrentState(string password, IProgress<string> progress = null)
	{
		ecu = null;
		EcuPartAndSW = "";
		CodingRequestResult codingRequestResult = await new MQBEasyCodingItem("F182", "65", "", "", (byte[] data, string value, MQBEasyCodingItem coding) => data, (byte[] data, MQBEasyCodingItem coding) =>
		{
			EcuPartAndSW = coding.Device;
			return "";
		}).UpdateCurrentState("", progress);
		if (codingRequestResult != CodingRequestResult.Success)
		{
			CurrentState = MQBAdaptationTemplate.UNSUPPORTED_TITLE;
			HasCurrentState = true;
			return codingRequestResult;
		}
		RKDSEcu rKDSEcu = RKDSEcu.GetECUs().FirstOrDefault((RKDSEcu rKDSEcu2) => rKDSEcu2.Name == EcuPartAndSW);
		if (rKDSEcu == null)
		{
			CurrentState = MQBAdaptationTemplate.UNSUPPORTED_TITLE;
			HasCurrentState = true;
			return codingRequestResult;
		}
		ecu = rKDSEcu;
		return CodingRequestResult.Success;
	}

	public override async Task<CodingRequestResult> Execute(string password, string value, string UserFriendlyValue, IProgress<string> progress, byte[] originalData = null, bool skipIfTheSameData = false)
	{
		if (ecu == null)
		{
			return CodingRequestResult.NotSupported;
		}
		string value2 = value;
		if (string.IsNullOrEmpty(value))
		{
			value2 = BitHelpers.ByteArrayToHexString(Model.Generate(ecu, Model.Tiresets.ToArray()));
		}
		return await base.Execute(password, value2, UserFriendlyValue, progress, null, skipIfTheSameData);
	}

	public async Task<string> PickFileAsync()
	{
		_ = 1;
		try
		{
			FileResult fileResult = await FilePicker.PickAsync();
			if (fileResult != null)
			{
				using (Stream stream = await fileResult.OpenReadAsync())
				{
					using StreamReader streamReader = new StreamReader(stream);
					return streamReader.ReadToEnd();
				}
			}
		}
		catch (Exception)
		{
		}
		return null;
	}

	public string ODISXmlToHex(string input)
	{
		try
		{
			foreach (XElement item in XDocument.Parse(input).Elements().First((XElement xElement) => xElement.Name.ToString().ToUpperInvariant() == "MESSAGE")
				.Element(XName.Get("RESULT"))
				.Element(XName.Get("RESPONSE"))
				.Element(XName.Get("DATA"))
				.Elements(XName.Get("PARAMETER_DATA")))
			{
				_ = item.Attribute(XName.Get("START_ADDRESS")).Value;
				string text = item.Value.Replace("0x", "").Replace(",", "").Replace(" ", "")
					.Replace("\r", "")
					.Replace("\n", "")
					.Trim();
				if (text.Length / 2 == 2048)
				{
					return text;
				}
			}
		}
		catch (Exception)
		{
			throw new ArgumentException();
		}
		return null;
	}

	public string VCPXmlToHex(string input)
	{
		try
		{
			string text = XDocument.Parse(input).Elements().First((XElement xElement) => xElement.Name.ToString().ToUpperInvariant() == "ZDC")
				.Element(XName.Get("DATENBEREICHE"))
				.Element(XName.Get("DATENBEREICH"))
				.Element(XName.Get("DATEN"))
				.Value.Replace("0x", "").Replace(",", "").Replace(" ", "")
				.Replace("\r", "")
				.Replace("\n", "")
				.Trim();
			if (text.Length / 2 == 2048)
			{
				return text;
			}
		}
		catch (Exception)
		{
			throw new ArgumentException();
		}
		return null;
	}
}
