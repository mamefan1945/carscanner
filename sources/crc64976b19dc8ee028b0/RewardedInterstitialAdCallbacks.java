package crc64976b19dc8ee028b0;

import com.google.android.gms.ads.LoadAdError;
import com.google.android.gms.ads.OnUserEarnedRewardListener;
import com.google.android.gms.ads.rewarded.RewardItem;
import com.google.android.gms.ads.rewardedinterstitial.RewardedInterstitialAd;
import crc64e2f45047db1d6171.RewardedInterstitialAdLoadCallback;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class RewardedInterstitialAdCallbacks extends RewardedInterstitialAdLoadCallback implements IGCUserPeer, OnUserEarnedRewardListener {
    public static final String __md_methods = "n_onAdLoaded:(Lcom/google/android/gms/ads/rewardedinterstitial/RewardedInterstitialAd;)V:GetOnAdLoadedHandler\nn_onAdFailedToLoad:(Lcom/google/android/gms/ads/LoadAdError;)V:GetOnAdFailedToLoad_Lcom_google_android_gms_ads_LoadAdError_Handler\nn_onUserEarnedReward:(Lcom/google/android/gms/ads/rewarded/RewardItem;)V:GetOnUserEarnedReward_Lcom_google_android_gms_ads_rewarded_RewardItem_Handler:Android.Gms.Ads.IOnUserEarnedRewardListenerInvoker, Xamarin.GooglePlayServices.Ads.Lite\n";
    private ArrayList refList;

    static {
        Runtime.register("Plugin.AdMob.RewardedInterstitial.RewardedInterstitialAdCallbacks, Plugin.AdMob", RewardedInterstitialAdCallbacks.class, __md_methods);
    }

    public RewardedInterstitialAdCallbacks() {
        if (getClass() == RewardedInterstitialAdCallbacks.class) {
            TypeManager.Activate("Plugin.AdMob.RewardedInterstitial.RewardedInterstitialAdCallbacks, Plugin.AdMob", "", this, new Object[0]);
        }
    }

    private native void n_onAdFailedToLoad(LoadAdError loadAdError);

    private native void n_onAdLoaded(RewardedInterstitialAd rewardedInterstitialAd);

    private native void n_onUserEarnedReward(RewardItem rewardItem);

    @Override // crc64e2f45047db1d6171.RewardedInterstitialAdLoadCallback, mono.android.IGCUserPeer
    public void monodroidAddReference(Object obj) {
        ArrayList arrayList = this.refList;
        if (arrayList == null) {
            arrayList = new ArrayList();
            this.refList = arrayList;
        }
        arrayList.add(obj);
    }

    @Override // crc64e2f45047db1d6171.RewardedInterstitialAdLoadCallback, mono.android.IGCUserPeer
    public void monodroidClearReferences() {
        ArrayList arrayList = this.refList;
        if (arrayList != null) {
            arrayList.clear();
        }
    }

    @Override // com.google.android.gms.ads.AdLoadCallback
    public void onAdFailedToLoad(LoadAdError loadAdError) {
        n_onAdFailedToLoad(loadAdError);
    }

    @Override // com.google.android.gms.ads.OnUserEarnedRewardListener
    public void onUserEarnedReward(RewardItem rewardItem) {
        n_onUserEarnedReward(rewardItem);
    }

    @Override // com.google.android.gms.ads.AdLoadCallback
    public void onAdLoaded(RewardedInterstitialAd rewardedInterstitialAd) {
        n_onAdLoaded(rewardedInterstitialAd);
    }
}
