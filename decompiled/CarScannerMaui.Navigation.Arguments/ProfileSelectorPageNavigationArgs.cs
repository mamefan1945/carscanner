using CarScannerMaui.ProfilesV2;
using CarScannerMaui.Settings.SettingsPages;

namespace CarScannerMaui.Navigation.Arguments;

public sealed record ProfileSelectorPageNavigationArgs(ProfileV2Model Model, string Brand, BrandSelectorPage BrandSelector, PageRoute NextNavigationPage);
