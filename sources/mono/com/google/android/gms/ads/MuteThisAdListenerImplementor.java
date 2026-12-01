package mono.com.google.android.gms.ads;

import com.google.android.gms.ads.MuteThisAdListener;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class MuteThisAdListenerImplementor implements IGCUserPeer, MuteThisAdListener {
    public static final String __md_methods = "n_onAdMuted:()V:GetOnAdMutedHandler:Android.Gms.Ads.IMuteThisAdListenerInvoker, Xamarin.GooglePlayServices.Ads.Lite\n";
    private ArrayList refList;

    static {
        Runtime.register("Android.Gms.Ads.IMuteThisAdListenerImplementor, Xamarin.GooglePlayServices.Ads.Lite", MuteThisAdListenerImplementor.class, __md_methods);
    }

    public MuteThisAdListenerImplementor() {
        if (getClass() == MuteThisAdListenerImplementor.class) {
            TypeManager.Activate("Android.Gms.Ads.IMuteThisAdListenerImplementor, Xamarin.GooglePlayServices.Ads.Lite", "", this, new Object[0]);
        }
    }

    private native void n_onAdMuted();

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

    @Override // com.google.android.gms.ads.MuteThisAdListener
    public void onAdMuted() {
        n_onAdMuted();
    }
}
