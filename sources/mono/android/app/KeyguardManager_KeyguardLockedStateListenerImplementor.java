package mono.android.app;

import android.app.KeyguardManager$KeyguardLockedStateListener;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class KeyguardManager_KeyguardLockedStateListenerImplementor implements IGCUserPeer, KeyguardManager$KeyguardLockedStateListener {
    public static final String __md_methods = "n_onKeyguardLockedStateChanged:(Z)V:GetOnKeyguardLockedStateChanged_ZHandler:Android.App.KeyguardManager+IKeyguardLockedStateListenerInvoker, Mono.Android, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null\n";
    private ArrayList refList;

    static {
        Runtime.register("Android.App.KeyguardManager+IKeyguardLockedStateListenerImplementor, Mono.Android", KeyguardManager_KeyguardLockedStateListenerImplementor.class, __md_methods);
    }

    public KeyguardManager_KeyguardLockedStateListenerImplementor() {
        if (getClass() == KeyguardManager_KeyguardLockedStateListenerImplementor.class) {
            TypeManager.Activate("Android.App.KeyguardManager+IKeyguardLockedStateListenerImplementor, Mono.Android", "", this, new Object[0]);
        }
    }

    private native void n_onKeyguardLockedStateChanged(boolean z);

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

    public void onKeyguardLockedStateChanged(boolean z) {
        n_onKeyguardLockedStateChanged(z);
    }
}
