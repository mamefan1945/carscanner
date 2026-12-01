package crc64e7093cf05098ac1a;

import com.google.android.gms.ads.LoadAdError;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class AdListener extends com.google.android.gms.ads.AdListener implements IGCUserPeer {
    public static final String __md_methods = "n_onAdLoaded:()V:GetOnAdLoadedHandler\nn_onAdFailedToLoad:(Lcom/google/android/gms/ads/LoadAdError;)V:GetOnAdFailedToLoad_Lcom_google_android_gms_ads_LoadAdError_Handler\nn_onAdImpression:()V:GetOnAdImpressionHandler\nn_onAdClicked:()V:GetOnAdClickedHandler\nn_onAdOpened:()V:GetOnAdOpenedHandler\nn_onAdClosed:()V:GetOnAdClosedHandler\nn_onAdSwipeGestureClicked:()V:GetOnAdSwipeGestureClickedHandler\n";
    private ArrayList refList;

    static {
        Runtime.register("Plugin.AdMob.Platforms.Android.AdListener, Plugin.AdMob", AdListener.class, __md_methods);
    }

    public AdListener() {
        if (getClass() == AdListener.class) {
            TypeManager.Activate("Plugin.AdMob.Platforms.Android.AdListener, Plugin.AdMob", "", this, new Object[0]);
        }
    }

    private native void n_onAdClicked();

    private native void n_onAdClosed();

    private native void n_onAdFailedToLoad(LoadAdError loadAdError);

    private native void n_onAdImpression();

    private native void n_onAdLoaded();

    private native void n_onAdOpened();

    private native void n_onAdSwipeGestureClicked();

    @Override // mono.android.IGCUserPeer
    public void monodroidAddReference(Object obj) {
        ArrayList arrayList = this.refList;
        if (arrayList == null) {
            arrayList = new ArrayList();
            this.refList = arrayList;
        }
        arrayList.add(obj);
    }

    @Override // mono.android.IGCUserPeer
    public void monodroidClearReferences() {
        ArrayList arrayList = this.refList;
        if (arrayList != null) {
            arrayList.clear();
        }
    }

    @Override // com.google.android.gms.ads.AdListener
    public void onAdClicked() {
        n_onAdClicked();
    }

    @Override // com.google.android.gms.ads.AdListener
    public void onAdClosed() {
        n_onAdClosed();
    }

    @Override // com.google.android.gms.ads.AdListener
    public void onAdFailedToLoad(LoadAdError loadAdError) {
        n_onAdFailedToLoad(loadAdError);
    }

    @Override // com.google.android.gms.ads.AdListener
    public void onAdImpression() {
        n_onAdImpression();
    }

    @Override // com.google.android.gms.ads.AdListener
    public void onAdLoaded() {
        n_onAdLoaded();
    }

    @Override // com.google.android.gms.ads.AdListener
    public void onAdOpened() {
        n_onAdOpened();
    }

    @Override // com.google.android.gms.ads.AdListener
    public void onAdSwipeGestureClicked() {
        n_onAdSwipeGestureClicked();
    }
}
