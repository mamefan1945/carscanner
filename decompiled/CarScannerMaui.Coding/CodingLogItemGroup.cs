using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace CarScannerMaui.Coding;

internal class CodingLogItemGroup : List<CodingLogItem>
{
	public string RequestHeader { get; private set; }

	public string Address { get; private set; }

	public string VIN { get; private set; }

	public CodingLogItemGroup(CodingLogItem firstItem)
	{
		Add(firstItem);
		RequestHeader = firstItem.RequestHeader;
		Address = firstItem.Address;
		VIN = firstItem.VIN;
	}

	public bool CanAdd(CodingLogItem item)
	{
		if (item.RequestHeader == RequestHeader && item.Address == Address && item.VIN == VIN)
		{
			return true;
		}
		return false;
	}

	public CodingLogItem GetItemForRestore()
	{
		CodingLogItem[] collection = this.OrderBy((CodingLogItem codingLogItem3) => codingLogItem3.Timestamp).ToArray();
		Clear();
		AddRange(collection);
		if (Count == 1)
		{
			if (base[0].OldData == base[0].NewData)
			{
				return null;
			}
			if (string.IsNullOrEmpty(base[0].OldData))
			{
				return null;
			}
			if (string.IsNullOrEmpty(base[0].NewData))
			{
				return null;
			}
			return base[0];
		}
		CodingLogItem codingLogItem = this.FirstOrDefault((CodingLogItem codingLogItem3) => !string.IsNullOrEmpty(codingLogItem3.OldData));
		if (codingLogItem == null)
		{
			return null;
		}
		CodingLogItem codingLogItem2 = this.LastOrDefault((CodingLogItem codingLogItem3) => !string.IsNullOrEmpty(codingLogItem3.NewData) || (string.IsNullOrEmpty(codingLogItem3.NewData) && !string.IsNullOrEmpty(codingLogItem3.OldData) && codingLogItem3.UserFriendlyValue != null && codingLogItem3.UserFriendlyValue.Contains("BACKUP")));
		if (codingLogItem2 == null)
		{
			return null;
		}
		string oldData = codingLogItem.OldData;
		string text = ((!string.IsNullOrEmpty(codingLogItem2.NewData)) ? codingLogItem2.NewData : codingLogItem2.OldData);
		if (string.IsNullOrEmpty(oldData))
		{
			return null;
		}
		if (string.IsNullOrEmpty(text))
		{
			return null;
		}
		if (oldData == text)
		{
			return null;
		}
		return base[0];
	}

	public string GetGroupReport()
	{
		CodingLogItem[] collection = this.OrderBy((CodingLogItem codingLogItem) => codingLogItem.Timestamp).ToArray();
		Clear();
		AddRange(collection);
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("\r\n");
		stringBuilder.Append("VIN=" + VIN + "; ");
		StringBuilder stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder3 = stringBuilder2;
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(16, 2, stringBuilder2);
		handler.AppendLiteral("ECU: ");
		handler.AppendFormatted(RequestHeader);
		handler.AppendLiteral("; ADDRESS=");
		handler.AppendFormatted(Address);
		handler.AppendLiteral("\n");
		stringBuilder3.Append(ref handler);
		if (Count == 1)
		{
			stringBuilder.AppendLine("DATA DIFFERENT ");
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder4 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(16, 2, stringBuilder2);
			handler.AppendLiteral("Old data=");
			handler.AppendFormatted(base[0].OldData);
			handler.AppendLiteral("; Time=");
			handler.AppendFormatted(base[0].Date);
			stringBuilder4.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder5 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(16, 2, stringBuilder2);
			handler.AppendLiteral("New data=");
			handler.AppendFormatted(base[0].NewData);
			handler.AppendLiteral("; Time=");
			handler.AppendFormatted(base[0].Date);
			stringBuilder5.AppendLine(ref handler);
		}
		else
		{
			string oldData = base[0].OldData;
			string newData = base[Count - 1].NewData;
			if (oldData == newData)
			{
				stringBuilder.AppendLine("DATA EQUALS");
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder6 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(5, 1, stringBuilder2);
				handler.AppendLiteral("Data=");
				handler.AppendFormatted(newData);
				stringBuilder6.AppendLine(ref handler);
			}
			else
			{
				stringBuilder.AppendLine("DATA DIFFERENT");
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder7 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(16, 2, stringBuilder2);
				handler.AppendLiteral("Old data=");
				handler.AppendFormatted(oldData);
				handler.AppendLiteral("; Time=");
				handler.AppendFormatted(base[0].Date);
				stringBuilder7.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder8 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(16, 2, stringBuilder2);
				handler.AppendLiteral("New data=");
				handler.AppendFormatted(newData);
				handler.AppendLiteral("; Time=");
				handler.AppendFormatted(base[Count - 1].Date);
				stringBuilder8.AppendLine(ref handler);
			}
		}
		stringBuilder.AppendLine("=================================");
		return stringBuilder.ToString();
	}
}
