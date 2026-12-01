using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Threading.Tasks;

namespace CarScannerMaui.Coding;

public interface ICodingContainer : INotifyPropertyChanged
{
	CodingGroup Group { get; set; }

	string Name { get; set; }

	string Description { get; }

	string InnerDescription { get; }

	string CurrentState { get; }

	bool PasswordVisible { get; }

	bool HasCurrentState { get; set; }

	string Password { get; set; }

	string PasswordHint { get; }

	ObservableCollection<MQBAdaptationOption> Options { get; }

	bool RequiresPro { get; set; }

	AdaptationValueTypes ValueType { get; }

	Task<CodingRequestResult> UpdateCurrentState(string password, IProgress<string>? progress = null);

	Task<CodingRequestResult> Execute(string password, string value, string UserFriendlyValue, IProgress<string> progress, byte[]? originalData = null, bool skipIfTheSameData = false);
}
