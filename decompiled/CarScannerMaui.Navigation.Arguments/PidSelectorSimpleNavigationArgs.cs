using System;
using System.Collections.Generic;
using CarScannerMaui.OBD2.PIDS;

namespace CarScannerMaui.Navigation.Arguments;

public sealed record PidSelectorSimpleNavigationArgs(IEnumerable<PID> Pids, Func<PID, bool> AdditionalFilter, IPID PreSelectedPid, NavigationResultSource<IPID> ResultSource);
