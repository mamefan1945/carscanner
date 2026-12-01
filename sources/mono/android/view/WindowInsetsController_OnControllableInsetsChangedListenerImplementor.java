package mono.android.view;

import android.view.WindowInsetsController;
import android.view.WindowInsetsController$OnControllableInsetsChangedListener;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class WindowInsetsController_OnControllableInsetsChangedListenerImplementor implements IGCUserPeer, WindowInsetsController$OnControllableInsetsChangedListener {
    public static final String __md_methods = "n_onControllableInsetsChanged:(Landroid/view/WindowInsetsController;I)V:GetOnControllableInsetsChanged_Landroid_view_WindowInsetsController_IHandler:Android.Views.IWindowInsetsController+IOnControllableInsetsChangedListenerInvoker, Mono.Android, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null\n";
    private ArrayList refList;

    static {
        Runtime.register("Android.Views.IWindowInsetsController+IOnControllableInsetsChangedListenerImplementor, Mono.Android", WindowInsetsController_OnControllableInsetsChangedListenerImplementor.class, __md_methods);
    }

    public WindowInsetsController_OnControllableInsetsChangedListenerImplementor() {
        if (getClass() == WindowInsetsController_OnControllableInsetsChangedListenerImplementor.class) {
            TypeManager.Activate("Android.Views.IWindowInsetsController+IOnControllableInsetsChangedListenerImplementor, Mono.Android", "", this, new Object[0]);
        }
    }

    private native void n_onControllableInsetsChanged(WindowInsetsController windowInsetsController, int i);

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

    public void onControllableInsetsChanged(WindowInsetsController windowInsetsController, int i) {
        n_onControllableInsetsChanged(windowInsetsController, i);
    }
}
