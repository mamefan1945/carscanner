using System;
using System.Collections.Generic;
using CarScannerMaui.OBD2.PIDS;

namespace CarScannerMaui.Navigation.Arguments;

public sealed record MultiPidSelectorWithLiveDataNavigationArgs(IEnumerable<PID> Pids, Func<PID, bool> AdditionalFilter, IEnumerable<IPID> PreSelectedPids, int MaxItems, NavigationResultSource<List<IPID>> ResultSource);
