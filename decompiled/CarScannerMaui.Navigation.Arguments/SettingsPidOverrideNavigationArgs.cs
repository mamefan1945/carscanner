using System;
using CarScannerMaui.OBD2.PIDS;

namespace CarScannerMaui.Navigation.Arguments;

public sealed record SettingsPidOverrideNavigationArgs(IPID Pid, Action<IPID>? Callback = null);
