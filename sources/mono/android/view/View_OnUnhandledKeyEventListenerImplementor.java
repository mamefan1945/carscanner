package mono.android.view;

import android.view.KeyEvent;
import android.view.View;
import android.view.View$OnUnhandledKeyEventListener;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class View_OnUnhandledKeyEventListenerImplementor implements IGCUserPeer, View$OnUnhandledKeyEventListener {
    public static final String __md_methods = "n_onUnhandledKeyEvent:(Landroid/view/View;Landroid/view/KeyEvent;)Z:GetOnUnhandledKeyEvent_Landroid_view_View_Landroid_view_KeyEvent_Handler:Android.Views.View+IOnUnhandledKeyEventListenerInvoker, Mono.Android, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null\n";
    private ArrayList refList;

    static {
        Runtime.register("Android.Views.View+IOnUnhandledKeyEventListenerImplementor, Mono.Android", View_OnUnhandledKeyEventListenerImplementor.class, __md_methods);
    }

    public View_OnUnhandledKeyEventListenerImplementor() {
        if (getClass() == View_OnUnhandledKeyEventListenerImplementor.class) {
            TypeManager.Activate("Android.Views.View+IOnUnhandledKeyEventListenerImplementor, Mono.Android", "", this, new Object[0]);
        }
    }

    private native boolean n_onUnhandledKeyEvent(View view, KeyEvent keyEvent);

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

    public boolean onUnhandledKeyEvent(View view, KeyEvent keyEvent) {
        return n_onUnhandledKeyEvent(view, keyEvent);
    }
}
