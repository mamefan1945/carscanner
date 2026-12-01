package crc64073ed3464394bc7a;

import com.google.android.gms.ads.AdError;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class FullScreenContentCallback extends com.google.android.gms.ads.FullScreenContentCallback implements IGCUserPeer {
    public static final String __md_methods = "n_onAdShowedFullScreenContent:()V:GetOnAdShowedFullScreenContentHandler\nn_onAdFailedToShowFullScreenContent:(Lcom/google/android/gms/ads/AdError;)V:GetOnAdFailedToShowFullScreenContent_Lcom_google_android_gms_ads_AdError_Handler\nn_onAdImpression:()V:GetOnAdImpressionHandler\nn_onAdClicked:()V:GetOnAdClickedHandler\nn_onAdDismissedFullScreenContent:()V:GetOnAdDismissedFullScreenContentHandler\n";
    private ArrayList refList;

    static {
        Runtime.register("Plugin.AdMob.FullScreenContentCallback, Plugin.AdMob", FullScreenContentCallback.class, __md_methods);
    }

    public FullScreenContentCallback() {
        if (getClass() == FullScreenContentCallback.class) {
            TypeManager.Activate("Plugin.AdMob.FullScreenContentCallback, Plugin.AdMob", "", this, new Object[0]);
        }
    }

    private native void n_onAdClicked();

    private native void n_onAdDismissedFullScreenContent();

    private native void n_onAdFailedToShowFullScreenContent(AdError adError);

    private native void n_onAdImpression();

    private native void n_onAdShowedFullScreenContent();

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

    @Override // com.google.android.gms.ads.FullScreenContentCallback
    public void onAdClicked() {
        n_onAdClicked();
    }

    @Override // com.google.android.gms.ads.FullScreenContentCallback
    public void onAdDismissedFullScreenContent() {
        n_onAdDismissedFullScreenContent();
    }

    @Override // com.google.android.gms.ads.FullScreenContentCallback
    public void onAdFailedToShowFullScreenContent(AdError adError) {
        n_onAdFailedToShowFullScreenContent(adError);
    }

    @Override // com.google.android.gms.ads.FullScreenContentCallback
    public void onAdImpression() {
        n_onAdImpression();
    }

    @Override // com.google.android.gms.ads.FullScreenContentCallback
    public void onAdShowedFullScreenContent() {
        n_onAdShowedFullScreenContent();
    }
}
