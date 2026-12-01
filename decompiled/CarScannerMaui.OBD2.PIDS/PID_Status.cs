using System;
using System.Collections.Generic;
using CarScannerMaui.Common;

namespace CarScannerMaui.OBD2.PIDS;

public class PID_Status : PID
{
	public PID0101DataItem Value { get; set; }

	public PID_Status(string Name, string Command)
		: base(Name, Command)
	{
		Value = new PID0101DataItem();
	}

	public override string ToString()
	{
		return Name;
	}

	public override void Decode(byte[] data, TimeSpan timeStamp, string response_header)
	{
		TimeStamp = timeStamp;
		new BitArrayReverse(data);
		Value = new PID0101DataItem();
		Value.MIL_ON = data[0] >> 7 == 1;
		byte b = (byte)(data[0] << 1);
		b >>= 1;
		Value.DTCs = b;
		if (data.Length > 1)
		{
			bool bit_1_ = BitHelpers.GetBit_1_8(data[1], 4);
			Value.VehicleType = (bit_1_ ? PID0101DataItem.VehicleTypes.CompressionIgnition : PID0101DataItem.VehicleTypes.SparkIgnition);
			List<ECUTest> list = new List<ECUTest>(11);
			ECUTest eCUTest = new ECUTest(PID.GetResourceString("PID_Status_Misfire"));
			eCUTest.Available = BitHelpers.GetBit_1_8(data[1], 1);
			eCUTest.Complete = !BitHelpers.GetBit_1_8(data[1], 5);
			list.Add(eCUTest);
			eCUTest = new ECUTest(PID.GetResourceString("PID_Status_FuelSystem"));
			eCUTest.Available = BitHelpers.GetBit_1_8(data[1], 2);
			eCUTest.Complete = !BitHelpers.GetBit_1_8(data[1], 6);
			list.Add(eCUTest);
			eCUTest = new ECUTest(PID.GetResourceString("PID_Status_Components"));
			eCUTest.Available = BitHelpers.GetBit_1_8(data[1], 3);
			eCUTest.Complete = !BitHelpers.GetBit_1_8(data[1], 7);
			list.Add(eCUTest);
			if (bit_1_)
			{
				eCUTest = new ECUTest(PID.GetResourceString("PID_Status_NMHC_Catalyst"));
				eCUTest.Available = BitHelpers.GetBit_1_8(data[2], 1);
				eCUTest.Complete = !BitHelpers.GetBit_1_8(data[3], 1);
				list.Add(eCUTest);
				eCUTest = new ECUTest(PID.GetResourceString("PID_Status_NOxSCRMonitor"));
				eCUTest.Available = BitHelpers.GetBit_1_8(data[2], 2);
				eCUTest.Complete = !BitHelpers.GetBit_1_8(data[3], 2);
				list.Add(eCUTest);
				eCUTest = new ECUTest(PID.GetResourceString("PID_Status_BoostPressure"));
				eCUTest.Available = BitHelpers.GetBit_1_8(data[2], 4);
				eCUTest.Complete = !BitHelpers.GetBit_1_8(data[3], 4);
				list.Add(eCUTest);
				eCUTest = new ECUTest(PID.GetResourceString("PID_Status_ExhaustGasSensor"));
				eCUTest.Available = BitHelpers.GetBit_1_8(data[2], 5);
				eCUTest.Complete = !BitHelpers.GetBit_1_8(data[3], 5);
				list.Add(eCUTest);
				eCUTest = new ECUTest(PID.GetResourceString("PID_Status_PMFilterMonitoring"));
				eCUTest.Available = BitHelpers.GetBit_1_8(data[2], 6);
				eCUTest.Complete = !BitHelpers.GetBit_1_8(data[3], 6);
				list.Add(eCUTest);
				eCUTest = new ECUTest(PID.GetResourceString("PID_Status_EGRandorVTTSystem"));
				eCUTest.Available = BitHelpers.GetBit_1_8(data[2], 7);
				eCUTest.Complete = !BitHelpers.GetBit_1_8(data[3], 7);
				list.Add(eCUTest);
			}
			else
			{
				eCUTest = new ECUTest(PID.GetResourceString("PID_Status_Catalyst"));
				eCUTest.Available = BitHelpers.GetBit_1_8(data[2], 1);
				eCUTest.Complete = !BitHelpers.GetBit_1_8(data[3], 1);
				list.Add(eCUTest);
				eCUTest = new ECUTest(PID.GetResourceString("PID_Status_HeatedCatalyst"));
				eCUTest.Available = BitHelpers.GetBit_1_8(data[2], 2);
				eCUTest.Complete = !BitHelpers.GetBit_1_8(data[3], 2);
				list.Add(eCUTest);
				eCUTest = new ECUTest(PID.GetResourceString("PID_Status_EvapSystem"));
				eCUTest.Available = BitHelpers.GetBit_1_8(data[2], 3);
				eCUTest.Complete = !BitHelpers.GetBit_1_8(data[3], 3);
				list.Add(eCUTest);
				eCUTest = new ECUTest(PID.GetResourceString("PID_Status_SecondaryAirSystem"));
				eCUTest.Available = BitHelpers.GetBit_1_8(data[2], 4);
				eCUTest.Complete = !BitHelpers.GetBit_1_8(data[3], 4);
				list.Add(eCUTest);
				eCUTest = new ECUTest(PID.GetResourceString("PID_Status_ACRefrigerant"));
				eCUTest.Available = BitHelpers.GetBit_1_8(data[2], 5);
				eCUTest.Complete = !BitHelpers.GetBit_1_8(data[3], 5);
				list.Add(eCUTest);
				eCUTest = new ECUTest(PID.GetResourceString("PID_Status_OxygenSensor"));
				eCUTest.Available = BitHelpers.GetBit_1_8(data[2], 6);
				eCUTest.Complete = !BitHelpers.GetBit_1_8(data[3], 6);
				list.Add(eCUTest);
				eCUTest = new ECUTest(PID.GetResourceString("PID_Status_OxygenSensorHeater"));
				eCUTest.Available = BitHelpers.GetBit_1_8(data[2], 7);
				eCUTest.Complete = !BitHelpers.GetBit_1_8(data[3], 7);
				list.Add(eCUTest);
				eCUTest = new ECUTest(PID.GetResourceString("PID_Status_EGRHeater"));
				eCUTest.Available = BitHelpers.GetBit_1_8(data[2], 8);
				eCUTest.Complete = !BitHelpers.GetBit_1_8(data[3], 8);
				list.Add(eCUTest);
			}
			if (Id == 2)
			{
				foreach (ECUTest item in list)
				{
					item.Cycle = TestPidCycle.SinceDTCCleared;
				}
			}
			else if (Id == 89)
			{
				foreach (ECUTest item2 in list)
				{
					item2.Cycle = TestPidCycle.SinceDTCCleared;
				}
			}
			Value.ECUTests = list.ToArray();
		}
		else
		{
			Value.ECUTests = new ECUTest[0];
		}
		OnValueChanged();
	}
}
