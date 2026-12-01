using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using CarScannerMaui.Common;
using CarScannerMaui.OBD2;

namespace CarScannerMaui.Coding.DB.MQB;

internal class MIB2PowerManagement : VIM_MIB2
{
	protected int byteId;

	protected int parameterLengthBytes;

	public MIB2PowerManagement(string name, string description, int byteId, int dataLength)
	{
		Address = 1088;
		DataLength = 18;
		DataLengthFormatLength = 3;
		AddressFormatLength = 3;
		Group = CodingGroup.Multimedia;
		Name = name;
		Description = description;
		InnerDescription = "This item makes changes to power management dataset in MIB2";
		this.byteId = byteId;
		parameterLengthBytes = dataLength;
	}

	public override async Task<CodingRequestResult> UpdateCurrentState(string password, IProgress<string> progress = null)
	{
		if (string.IsNullOrEmpty(password))
		{
			password = Password;
		}
		Tuple<byte[], CodingRequestResult> tuple = await GetCurrentStateRawData(password, progress);
		CodingRequestResult item = tuple.Item2;
		byte[] item2 = tuple.Item1;
		if (item != CodingRequestResult.Success)
		{
			CurrentState = MQBAdaptationTemplate.CodingRequestResultToString(item);
			return item;
		}
		LastReadData = item2;
		if (item2 != null)
		{
			if (parameterLengthBytes == 1)
			{
				byte b2 = item2[byteId];
				CurrentState = b2.ToString(CultureInfo.InvariantCulture);
			}
			else if (parameterLengthBytes == 2)
			{
				CurrentState = (item2[byteId] * 256 + item2[byteId + 1]).ToString(CultureInfo.InvariantCulture);
			}
		}
		return item;
	}

	public override async Task<CodingRequestResult> Execute(string password, string value, string UserFriendlyValue, IProgress<string> progress, byte[] originalData = null, bool skipIfTheSameData = false)
	{
		if (LastReadData == null)
		{
			return CodingRequestResult.NotSupported;
		}
		int userInput = 0;
		if (!int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out userInput))
		{
			return CodingRequestResult.WrongInputValue;
		}
		OBDRequest oBDRequest = new OBDRequest("010C", Repeat: false);
		bool engineIsRunning = false;
		oBDRequest.ResponseDecoded += (OBDRequest rpm_req2, byte[] data, bool decodeResult, string responseHeader) =>
		{
			if (data != null && data.Length >= 2 && (data[0] * 256 + data[1]) / 4 > 0)
			{
				engineIsRunning = true;
			}
		};
		App.OBDReader.ReplaceQueue(new OBDRequest[1] { oBDRequest });
		await App.OBDReader.WaitForCommandQueue();
		if (engineIsRunning)
		{
			return CodingRequestResult.WrongConditions;
		}
		byte[] array = new byte[LastReadData.Length - 2];
		Array.Copy(LastReadData, 0, array, 0, array.Length);
		if (parameterLengthBytes == 1)
		{
			array[byteId] = (byte)userInput;
		}
		else if (parameterLengthBytes == 2)
		{
			int num = (userInput >> 8) & 0xFF;
			int num2 = userInput & 0xFF;
			array[byteId] = (byte)num;
			array[byteId + 1] = (byte)num2;
		}
		byte[] second = new Crc16Ccitt(InitialCrcValue.NonZero1).ComputeChecksumBytes(array);
		string checked_value = BitHelpers.ByteArrayToHexString(array.Concat(second).ToArray());
		return await WriteDataToECU(password, value, progress, LastReadData, checked_value);
	}

	public static List<ICodingContainer> GetMIB2PowerManagementCollection()
	{
		string text = "MIB2 power management: ";
		return new List<ICodingContainer>
		{
			new MIB2PowerManagement(text + "t_mmi_off_1", "0-254", 0, 1),
			new MIB2PowerManagement(text + "t_mmi_off_2", "0-254", 1, 1),
			new MIB2PowerManagement(text + "t_mmi_standby", "0-254", 2, 1),
			new MIB2PowerManagement(text + "t_pdd", "0-254", 3, 1),
			new MIB2PowerManagement(text + "t_mmi_on_customer_swdl", "0-254", 4, 1),
			new MIB2PowerManagement(text + "t_mmi_standby_pwr_save", "0-254", 5, 1),
			new MIB2PowerManagement(text + "t_bem_shutdown_suspend", "60-300", 6, 2),
			new MIB2PowerManagement(text + "t_sleep", "0-720", 8, 2),
			new MIB2PowerManagement(text + "t_mmi_on_tel", "0-120", 10, 2)
		};
	}
}
