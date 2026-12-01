using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using CarScannerMaui.Common;
using CarScannerMaui.OBD2;

namespace CarScannerMaui.Coding;

internal class HexStringObject : ObservableCollection<ByteObject>
{
	public bool VariableDataLength;

	public string Hex
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder();
			using (IEnumerator<ByteObject> enumerator = GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					ByteObject current = enumerator.Current;
					stringBuilder.Append(current.B.ToString("X2") + " ");
				}
			}
			return stringBuilder.ToString().Trim();
		}
		set
		{
			try
			{
				value = value.Trim().Replace(" ", "");
				value = OBDDataReader.FilterHexAndNewLineOnly(value);
				List<byte> list = BitHelpers.ConvertHexToBytesX(value).ToList();
				if (VariableDataLength)
				{
					Clear();
					{
						foreach (byte item in list)
						{
							Add(new ByteObject(item));
						}
						return;
					}
				}
				for (int num = 0; num < list.Count && num < Count; num++)
				{
					base[num].B = list[num];
				}
			}
			catch (Exception)
			{
			}
		}
	}

	public HexStringObject(byte[] data)
		: base(data.Select((byte b2) => new ByteObject(b2)))
	{
		for (int num = 0; num < Count; num++)
		{
			base[num].PropertyChanged -= Bo_PropertyChanged;
			base[num].PropertyChanged += Bo_PropertyChanged;
			base[num].ByteIdx = num;
		}
	}

	public HexStringObject(string hex)
		: this(BitHelpers.ConvertHexToBytesX(hex))
	{
	}

	private void Bo_PropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		OnPropertyChanged(new PropertyChangedEventArgs("Hex"));
	}

	public byte[] GetValue()
	{
		return this.Select((ByteObject bo) => bo.B).ToArray();
	}

	internal void ApplyChanges(string hex_data)
	{
		try
		{
			byte[] new_data = BitHelpers.ConvertHexToBytesX(OBDDataReader.FilterHexAndNewLineOnly(hex_data).Replace("\r", "").Replace("\n", ""));
			ApplyChanges(new_data);
		}
		catch (Exception)
		{
			OnPropertyChanged(new PropertyChangedEventArgs("Hex"));
		}
	}

	internal void ApplyChanges(byte[] new_data)
	{
		if (VariableDataLength)
		{
			Clear();
			foreach (byte b2 in new_data)
			{
				Add(new ByteObject(b2));
			}
		}
		else
		{
			if (new_data == null)
			{
				return;
			}
			for (int num2 = 0; num2 < new_data.Length && num2 < Count; num2++)
			{
				base[num2].B = new_data[num2];
			}
		}
		OnPropertyChanged(new PropertyChangedEventArgs("Hex"));
	}
}
