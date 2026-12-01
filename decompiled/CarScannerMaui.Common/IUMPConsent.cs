namespace CarScannerMaui.Common;

public interface IUMPConsent
{
	bool CanDisplayAds { get; }

	void DisplayConsentIfRequired();

	void ForceDisplayConsentForm();
}
