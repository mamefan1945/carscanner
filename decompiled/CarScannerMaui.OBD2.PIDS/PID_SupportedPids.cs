using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using CarScannerMaui.Common;
using CarScannerMaui.Settings;

namespace CarScannerMaui.OBD2.PIDS;

public class PID_SupportedPids : PID
{
	public bool ShouldIgnoreCustomPIDs = true;

	private int start_value;

	private int end_value;

	private IEnumerable<PID> PIDList;

	public new string Header { get; set; }

	public bool[] Value { get; set; }

	public PID_SupportedPids(string Command, IEnumerable<PID> PIDList, string Header = "")
		: base("Supported PIDS", Command)
	{
		UpdateInterval();
		this.Header = Header;
		this.PIDList = PIDList;
	}

	public void UpdateInterval()
	{
		Value = new bool[32];
		if (SharedSettings.Current.DaihatsuKLine)
		{
			start_value = BitHelpers.ConvertHexToInt(Command) + 256;
			end_value = start_value + 7936;
		}
		else
		{
			start_value = BitHelpers.ConvertHexToInt(Command) + 1;
			end_value = start_value + 31;
		}
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder(Name + " [" + Command.Substring(0, 2) + start_value.ToString("X2", CultureInfo.InvariantCulture) + ".." + Command.Substring(0, 2) + end_value.ToString("X2", CultureInfo.InvariantCulture) + "]\n");
		bool[] value = Value;
		for (int num = 0; num < value.Length; num++)
		{
			if (value[num])
			{
				stringBuilder.Append("1");
			}
			else
			{
				stringBuilder.Append("0");
			}
		}
		return stringBuilder.ToString();
	}

	public override void Decode(byte[] data, TimeSpan timeStamp, string response_header)
	{
		TimeStamp = timeStamp;
		if (data.Length >= 4)
		{
			IsAvailable = true;
		}
		bool[] array = new bool[32];
		for (int num = 0; num < 4; num++)
		{
			BitArrayReverse bitArrayReverse = new BitArrayReverse(new BitArray(new byte[1] { data[num] }));
			bool[] array2 = new bool[8];
			for (int num2 = 0; num2 < 8; num2++)
			{
				array2[num2] = bitArrayReverse[num2];
			}
			Array.Copy(array2, 0, array, num * 8, 8);
		}
		Value = array;
		int num3 = 0;
		if (SharedSettings.Current.DaihatsuKLine)
		{
			int num4;
			for (num4 = start_value; num4 <= end_value; num4 += 256)
			{
				foreach (PID item in PIDList.Where((PID pID2) => pID2.intCommand == num4 && ((pID2 is CustomPID && (pID2 as CustomPID).Header == Header) || !(pID2 is CustomPID))))
				{
					if (!(item is CustomPID))
					{
						item.IsAvailable = array[num3];
					}
					else if (item.Id <= 1000 || !ShouldIgnoreCustomPIDs)
					{
						item.IsAvailable = array[num3];
					}
				}
				num3++;
			}
		}
		else
		{
			string id = App.OBDReader.ECUHeaders[App.OBDReader.SelectedECU].Id;
			bool flag = response_header == id;
			int i2;
			for (i2 = start_value; i2 <= end_value; i2++)
			{
				PID[] array3 = PIDList.Where((PID pID2) =>
				{
					if (pID2.intCommand == i2)
					{
						if (pID2 is CustomPID)
						{
							CustomPID customPID = pID2 as CustomPID;
							if (string.IsNullOrEmpty(customPID.Header) && string.IsNullOrEmpty(Header))
							{
								return true;
							}
							if (customPID.Header == Header)
							{
								return true;
							}
							return false;
						}
						return true;
					}
					return false;
				}).ToArray();
				foreach (PID pID in array3)
				{
					if (!(pID is CustomPID))
					{
						if (array[num3])
						{
							pID.IsAvailable = true;
							if (flag)
							{
								OBDRequestQueueOptimizer.MainECUSupportedItems.Add(pID.Command);
							}
						}
					}
					else if ((pID.Id <= 1000 || !ShouldIgnoreCustomPIDs) && array[num3])
					{
						pID.IsAvailable = true;
						if (flag && array[num3])
						{
							OBDRequestQueueOptimizer.MainECUSupportedItems.Add(pID.Command);
						}
					}
				}
				num3++;
			}
		}
		OnValueChanged();
	}
}
