using System;
using System.Collections.Generic;
using CarScannerMaui.Common;

namespace CarScannerMaui.Navigation.Arguments;

public sealed record ItemWithValueSelectorPageNavigationArgs(string Title, IEnumerable<ValueItemWithTranslation> Items, ValueItemWithTranslation SelectedItem, Action<ValueItemWithTranslation> SelectedCallback);
