package mono.android.net.http;

import android.net.http.UrlRequest$StatusListener;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class UrlRequest_StatusListenerImplementor implements IGCUserPeer, UrlRequest$StatusListener {
    public static final String __md_methods = "n_onStatus:(I)V:GetOnStatus_IHandler:Android.Net.Http.UrlRequest+IStatusListenerInvoker, Mono.Android, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null\n";
    private ArrayList refList;

    static {
        Runtime.register("Android.Net.Http.UrlRequest+IStatusListenerImplementor, Mono.Android", UrlRequest_StatusListenerImplementor.class, __md_methods);
    }

    public UrlRequest_StatusListenerImplementor() {
        if (getClass() == UrlRequest_StatusListenerImplementor.class) {
            TypeManager.Activate("Android.Net.Http.UrlRequest+IStatusListenerImplementor, Mono.Android", "", this, new Object[0]);
        }
    }

    private native void n_onStatus(int i);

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

    public void onStatus(int i) {
        n_onStatus(i);
    }
}
