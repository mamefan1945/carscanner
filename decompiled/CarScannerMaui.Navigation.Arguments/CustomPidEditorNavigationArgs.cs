using System;
using CarScannerMaui.OBD2.PIDS;

namespace CarScannerMaui.Navigation.Arguments;

public sealed record CustomPidEditorNavigationArgs(CustomPID Pid, Action<CustomPID>? Callback = null);
