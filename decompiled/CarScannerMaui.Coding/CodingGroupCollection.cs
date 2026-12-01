using System.Collections.ObjectModel;

namespace CarScannerMaui.Coding;

public class CodingGroupCollection : ObservableCollection<ICodingContainer>
{
	public string Name => Translate.GetString("coding_Group_" + Group);

	public CodingGroup Group { get; set; }
}
