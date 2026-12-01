package mono.android.app;

import android.app.SearchManager;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class SearchManager_OnDismissListenerImplementor implements IGCUserPeer, SearchManager.OnDismissListener {
    public static final String __md_methods = "n_onDismiss:()V:GetOnDismissHandler:Android.App.SearchManager+IOnDismissListenerInvoker, Mono.Android, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null\n";
    private ArrayList refList;

    static {
        Runtime.register("Android.App.SearchManager+IOnDismissListenerImplementor, Mono.Android", SearchManager_OnDismissListenerImplementor.class, __md_methods);
    }

    public SearchManager_OnDismissListenerImplementor() {
        if (getClass() == SearchManager_OnDismissListenerImplementor.class) {
            TypeManager.Activate("Android.App.SearchManager+IOnDismissListenerImplementor, Mono.Android", "", this, new Object[0]);
        }
    }

    private native void n_onDismiss();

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

    @Override // android.app.SearchManager.OnDismissListener
    public void onDismiss() {
        n_onDismiss();
    }
}
