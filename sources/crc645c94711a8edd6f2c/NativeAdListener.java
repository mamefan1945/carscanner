package crc645c94711a8edd6f2c;

import com.google.android.gms.ads.nativead.NativeAd;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class NativeAdListener implements IGCUserPeer, NativeAd.OnNativeAdLoadedListener {
    public static final String __md_methods = "n_onNativeAdLoaded:(Lcom/google/android/gms/ads/nativead/NativeAd;)V:GetOnNativeAdLoaded_Lcom_google_android_gms_ads_nativead_NativeAd_Handler:Android.Gms.Ads.NativeAd.NativeAd+IOnNativeAdLoadedListenerInvoker, Xamarin.GooglePlayServices.Ads.Lite\n";
    private ArrayList refList;

    static {
        Runtime.register("Plugin.AdMob.Platforms.Android.Native.NativeAdListener, Plugin.AdMob", NativeAdListener.class, __md_methods);
    }

    public NativeAdListener() {
        if (getClass() == NativeAdListener.class) {
            TypeManager.Activate("Plugin.AdMob.Platforms.Android.Native.NativeAdListener, Plugin.AdMob", "", this, new Object[0]);
        }
    }

    private native void n_onNativeAdLoaded(NativeAd nativeAd);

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

    @Override // com.google.android.gms.ads.nativead.NativeAd.OnNativeAdLoadedListener
    public void onNativeAdLoaded(NativeAd nativeAd) {
        n_onNativeAdLoaded(nativeAd);
    }
}
