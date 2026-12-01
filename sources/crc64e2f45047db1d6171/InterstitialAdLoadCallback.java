package crc64e2f45047db1d6171;

import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public abstract class InterstitialAdLoadCallback extends com.google.android.gms.ads.interstitial.InterstitialAdLoadCallback implements IGCUserPeer {
    public static final String __md_methods = "";
    private ArrayList refList;

    static {
        Runtime.register("Android.Gms.Ads.Workarounds.InterstitialAdLoadCallback, Plugin.AdMob", InterstitialAdLoadCallback.class, "");
    }

    public InterstitialAdLoadCallback() {
        if (getClass() == InterstitialAdLoadCallback.class) {
            TypeManager.Activate("Android.Gms.Ads.Workarounds.InterstitialAdLoadCallback, Plugin.AdMob", "", this, new Object[0]);
        }
    }

    public void monodroidAddReference(Object obj) {
        ArrayList arrayList = this.refList;
        if (arrayList == null) {
            arrayList = new ArrayList();
            this.refList = arrayList;
        }
        arrayList.add(obj);
    }

    public void monodroidClearReferences() {
        ArrayList arrayList = this.refList;
        if (arrayList != null) {
            arrayList.clear();
        }
    }
}
