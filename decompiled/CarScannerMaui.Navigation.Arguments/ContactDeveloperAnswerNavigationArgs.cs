using Microsoft.Maui.Controls;

namespace CarScannerMaui.Navigation.Arguments;

public sealed record ContactDeveloperAnswerNavigationArgs(string Title, FormattedString Response, bool ShowContactDeveloperButton);
