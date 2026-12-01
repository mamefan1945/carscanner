using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Threading;
using System.Threading.Tasks;
using CarScannerMaui.DTC;
using CarScannerMaui.OBD2;

namespace CarScannerMaui.ECUModels;

public interface IECU : IList<DTCItemV2>, ICollection<DTCItemV2>, IEnumerable<DTCItemV2>, IEnumerable, INotifyPropertyChanged
{
	ELMFormat ELMFormat { get; }

	int Protocol { get; }

	string Name { get; set; }

	string ShortName { get; }

	string RequestHeader { get; }

	string ResponseHeader { get; }

	string ExtendedAddress { get; }

	string TesterAddress { get; }

	List<string> ReadDTCCommands { get; }

	List<string> ClearDTCCommands { get; }

	List<string> OpenSessionCommands { get; }

	List<string> CloseSessionCommands { get; }

	string ECUInfo { get; set; }

	bool Highlighted { get; set; }

	bool ECUExists { get; }

	bool IsSelected { get; set; }

	List<DTCItemV2> DTCCollection { get; }

	bool RemoveOtherRequestsIfUDSReadResponded { get; }

	bool TestELMDevice { get; set; }

	bool CycleThroughOpenSessionCommands { get; }

	void Reset();

	void UpdateCollection();

	Task ReadDTCAsync(IEnumerable<IECU> otherECUs, Action badELMDetectedCallback, CancellationToken cancellationToken);

	Task ClearDTCAsync(IEnumerable<IECU> otherECUs, Action badELMDetectedCallback, CancellationToken cancellationToken);

	Task<string> GetECUInformationReportAsync(CancellationToken cancellationToken);

	OBDRequest GetRequestForCommand(string cmd);
}
