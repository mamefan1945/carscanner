package mono.com.google.android.gms.ads.admanager;

import com.google.android.gms.ads.admanager.AppEventListener;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class AppEventListenerImplementor implements IGCUserPeer, AppEventListener {
    public static final String __md_methods = "n_onAppEvent:(Ljava/lang/String;Ljava/lang/String;)V:GetOnAppEvent_Ljava_lang_String_Ljava_lang_String_Handler:Android.Gms.Ads.AdManager.IAppEventListenerInvoker, Xamarin.GooglePlayServices.Ads.Lite\n";
    private ArrayList refList;

    static {
        Runtime.register("Android.Gms.Ads.AdManager.IAppEventListenerImplementor, Xamarin.GooglePlayServices.Ads.Lite", AppEventListenerImplementor.class, __md_methods);
    }

    public AppEventListenerImplementor() {
        if (getClass() == AppEventListenerImplementor.class) {
            TypeManager.Activate("Android.Gms.Ads.AdManager.IAppEventListenerImplementor, Xamarin.GooglePlayServices.Ads.Lite", "", this, new Object[0]);
        }
    }

    private native void n_onAppEvent(String str, String str2);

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

    @Override // com.google.android.gms.ads.admanager.AppEventListener
    public void onAppEvent(String str, String str2) {
        n_onAppEvent(str, str2);
    }
}
