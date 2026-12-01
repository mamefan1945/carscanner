using System.Collections.ObjectModel;
using CarScannerMaui.OBD2.PIDS;

namespace CarScannerMaui.ViewModels;

public class TestGroup : ObservableCollection<ECUTest>
{
	public string Name { get; set; }

	public TestGroup(string Name)
	{
		this.Name = Name;
	}
}
