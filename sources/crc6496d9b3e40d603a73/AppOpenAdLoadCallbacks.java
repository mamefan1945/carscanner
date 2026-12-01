package crc6496d9b3e40d603a73;

import com.google.android.gms.ads.LoadAdError;
import com.google.android.gms.ads.appopen.AppOpenAd;
import crc64e2f45047db1d6171.AppOpenAdLoadCallback;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class AppOpenAdLoadCallbacks extends AppOpenAdLoadCallback implements IGCUserPeer {
    public static final String __md_methods = "n_onAdLoaded:(Lcom/google/android/gms/ads/appopen/AppOpenAd;)V:GetOnAdLoadedHandler\nn_onAdFailedToLoad:(Lcom/google/android/gms/ads/LoadAdError;)V:GetOnAdFailedToLoad_Lcom_google_android_gms_ads_LoadAdError_Handler\n";
    private ArrayList refList;

    static {
        Runtime.register("Plugin.AdMob.Platforms.Android.AppOpen.AppOpenAdLoadCallbacks, Plugin.AdMob", AppOpenAdLoadCallbacks.class, __md_methods);
    }

    public AppOpenAdLoadCallbacks() {
        if (getClass() == AppOpenAdLoadCallbacks.class) {
            TypeManager.Activate("Plugin.AdMob.Platforms.Android.AppOpen.AppOpenAdLoadCallbacks, Plugin.AdMob", "", this, new Object[0]);
        }
    }

    private native void n_onAdFailedToLoad(LoadAdError loadAdError);

    private native void n_onAdLoaded(AppOpenAd appOpenAd);

    @Override // crc64e2f45047db1d6171.AppOpenAdLoadCallback, mono.android.IGCUserPeer
    public void monodroidAddReference(Object obj) {
        ArrayList arrayList = this.refList;
        if (arrayList == null) {
            arrayList = new ArrayList();
            this.refList = arrayList;
        }
        arrayList.add(obj);
    }

    @Override // crc64e2f45047db1d6171.AppOpenAdLoadCallback, mono.android.IGCUserPeer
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
    public void onAdLoaded(AppOpenAd appOpenAd) {
        n_onAdLoaded(appOpenAd);
    }
}
