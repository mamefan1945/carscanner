using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace CarScannerMaui.Common;

public interface IRewardedAd : INotifyPropertyChanged
{
	bool IsLoaded { get; }

	event EventHandler<KeyValuePair<string, int>> Rewarded;

	event EventHandler RewardedVideoAdClosed;

	event EventHandler<int> RewardedVideoAdFailedToLoad;

	event EventHandler RewardedVideoAdLeftApplication;

	event EventHandler RewardedVideoAdLoaded;

	event EventHandler RewardedVideoAdOpened;

	event EventHandler RewardedVideoStarted;

	void LoadAd();

	void ShowAd();
}
