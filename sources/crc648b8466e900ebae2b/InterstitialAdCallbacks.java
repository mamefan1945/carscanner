package crc648b8466e900ebae2b;

import com.google.android.gms.ads.LoadAdError;
import com.google.android.gms.ads.interstitial.InterstitialAd;
import crc64e2f45047db1d6171.InterstitialAdLoadCallback;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class InterstitialAdCallbacks extends InterstitialAdLoadCallback implements IGCUserPeer {
    public static final String __md_methods = "n_onAdLoaded:(Lcom/google/android/gms/ads/interstitial/InterstitialAd;)V:GetOnAdLoadedHandler\nn_onAdFailedToLoad:(Lcom/google/android/gms/ads/LoadAdError;)V:GetOnAdFailedToLoad_Lcom_google_android_gms_ads_LoadAdError_Handler\n";
    private ArrayList refList;

    static {
        Runtime.register("Plugin.AdMob.Platforms.Android.Interstitial.InterstitialAdCallbacks, Plugin.AdMob", InterstitialAdCallbacks.class, __md_methods);
    }

    public InterstitialAdCallbacks() {
        if (getClass() == InterstitialAdCallbacks.class) {
            TypeManager.Activate("Plugin.AdMob.Platforms.Android.Interstitial.InterstitialAdCallbacks, Plugin.AdMob", "", this, new Object[0]);
        }
    }

    private native void n_onAdFailedToLoad(LoadAdError loadAdError);

    private native void n_onAdLoaded(InterstitialAd interstitialAd);

    @Override // crc64e2f45047db1d6171.InterstitialAdLoadCallback, mono.android.IGCUserPeer
    public void monodroidAddReference(Object obj) {
        ArrayList arrayList = this.refList;
        if (arrayList == null) {
            arrayList = new ArrayList();
            this.refList = arrayList;
        }
        arrayList.add(obj);
    }

    @Override // crc64e2f45047db1d6171.InterstitialAdLoadCallback, mono.android.IGCUserPeer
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

    @Override // com.google.android.gms.ads.AdLoadCallback
    public void onAdLoaded(InterstitialAd interstitialAd) {
        n_onAdLoaded(interstitialAd);
    }
}
