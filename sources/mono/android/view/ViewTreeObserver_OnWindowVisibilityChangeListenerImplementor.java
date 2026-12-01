package mono.android.view;

import android.view.ViewTreeObserver$OnWindowVisibilityChangeListener;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class ViewTreeObserver_OnWindowVisibilityChangeListenerImplementor implements IGCUserPeer, ViewTreeObserver$OnWindowVisibilityChangeListener {
    public static final String __md_methods = "n_onWindowVisibilityChanged:(I)V:GetOnWindowVisibilityChanged_IHandler:Android.Views.ViewTreeObserver+IOnWindowVisibilityChangeListenerInvoker, Mono.Android, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null\n";
    private ArrayList refList;

    static {
        Runtime.register("Android.Views.ViewTreeObserver+IOnWindowVisibilityChangeListenerImplementor, Mono.Android", ViewTreeObserver_OnWindowVisibilityChangeListenerImplementor.class, __md_methods);
    }

    public ViewTreeObserver_OnWindowVisibilityChangeListenerImplementor() {
        if (getClass() == ViewTreeObserver_OnWindowVisibilityChangeListenerImplementor.class) {
            TypeManager.Activate("Android.Views.ViewTreeObserver+IOnWindowVisibilityChangeListenerImplementor, Mono.Android", "", this, new Object[0]);
        }
    }

    private native void n_onWindowVisibilityChanged(int i);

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

    public void onWindowVisibilityChanged(int i) {
        n_onWindowVisibilityChanged(i);
    }
}
