using System;
using System.ComponentModel;
using CarScannerMaui.ABRP;

namespace CarScannerMaui.OBD2.PIDS;

public interface IPID : INotifyPropertyChanged
{
	string Name { get; }

	string ShortName { get; }

	string Command { get; }

	bool IsAvailable { get; }

	bool ShouldHideValue { get; }

	double Maximum { get; }

	double Minimum { get; }

	bool HasAnnotation { get; }

	int Id { get; }

	TimeSpan TimeStamp { get; }

	int intCommand { get; }

	Roles Role { get; set; }

	bool IsVisible { get; set; }

	int SkipCycles { get; set; }

	string OriginalName { get; }

	string OriginalShortName { get; }

	Roles OriginalRole { get; }

	int OriginalSkipCycles { get; }

	ABRPRoles ABRPRole { get; }

	string Header { get; set; }

	string CustomName { get; set; }

	string CustomShortName { get; set; }

	int CustomSkipCycles { get; set; }

	Roles CustomRole { get; set; }

	UnitsHelper.Units CustomUnit { get; set; }

	event EventHandler<PID> ValueChanged;

	event EventHandler<PID> IsAvailableChanged;

	void Decode(byte[] data, TimeSpan timeStamp, string response_header);
}
