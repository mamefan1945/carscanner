using CarScannerMaui.DTC;
using CarScannerMaui.OBD2;

namespace CarScannerMaui.Navigation.Arguments;

public sealed record DTCWizardResultsPageNavigationArgs(DTCWizardSetupPage.DTCMode Mode, OBDRequest[] Commands);
