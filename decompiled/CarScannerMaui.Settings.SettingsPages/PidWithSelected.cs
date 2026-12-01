using System.ComponentModel;
using CarScannerMaui.OBD2.PIDS;

namespace CarScannerMaui.Settings.SettingsPages;

public class PidWithSelected : INotifyPropertyChanged
{
	private bool _Selected;

	public IPID Pid { get; set; }

	public bool Selected
	{
		get
		{
			return _Selected;
		}
		set
		{
			if (_Selected != value)
			{
				_Selected = value;
				PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("Selected"));
			}
		}
	}

	public event PropertyChangedEventHandler? PropertyChanged;

	public PidWithSelected(IPID pid, bool preselected = false)
	{
		Pid = pid;
		_Selected = preselected;
	}

	public PidWithSelected()
	{
	}
}
