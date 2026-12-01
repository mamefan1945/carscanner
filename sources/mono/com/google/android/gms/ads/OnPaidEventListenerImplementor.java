package mono.com.google.android.gms.ads;

import com.google.android.gms.ads.AdValue;
import com.google.android.gms.ads.OnPaidEventListener;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class OnPaidEventListenerImplementor implements IGCUserPeer, OnPaidEventListener {
    public static final String __md_methods = "n_onPaidEvent:(Lcom/google/android/gms/ads/AdValue;)V:GetOnPaidEvent_Lcom_google_android_gms_ads_AdValue_Handler:Android.Gms.Ads.IOnPaidEventListenerInvoker, Xamarin.GooglePlayServices.Ads.Lite\n";
    private ArrayList refList;

    static {
        Runtime.register("Android.Gms.Ads.IOnPaidEventListenerImplementor, Xamarin.GooglePlayServices.Ads.Lite", OnPaidEventListenerImplementor.class, __md_methods);
    }

    public OnPaidEventListenerImplementor() {
        if (getClass() == OnPaidEventListenerImplementor.class) {
            TypeManager.Activate("Android.Gms.Ads.IOnPaidEventListenerImplementor, Xamarin.GooglePlayServices.Ads.Lite", "", this, new Object[0]);
        }
    }

    private native void n_onPaidEvent(AdValue adValue);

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

    @Override // com.google.android.gms.ads.OnPaidEventListener
    public void onPaidEvent(AdValue adValue) {
        n_onPaidEvent(adValue);
    }
}
