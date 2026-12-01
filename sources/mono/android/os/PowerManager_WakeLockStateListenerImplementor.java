package mono.android.os;

import android.os.PowerManager$WakeLockStateListener;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class PowerManager_WakeLockStateListenerImplementor implements IGCUserPeer, PowerManager$WakeLockStateListener {
    public static final String __md_methods = "n_onStateChanged:(Z)V:GetOnStateChanged_ZHandler:Android.OS.PowerManager+IWakeLockStateListenerInvoker, Mono.Android, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null\n";
    private ArrayList refList;

    static {
        Runtime.register("Android.OS.PowerManager+IWakeLockStateListenerImplementor, Mono.Android", PowerManager_WakeLockStateListenerImplementor.class, __md_methods);
    }

    public PowerManager_WakeLockStateListenerImplementor() {
        if (getClass() == PowerManager_WakeLockStateListenerImplementor.class) {
            TypeManager.Activate("Android.OS.PowerManager+IWakeLockStateListenerImplementor, Mono.Android", "", this, new Object[0]);
        }
    }

    private native void n_onStateChanged(boolean z);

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

    public void onStateChanged(boolean z) {
        n_onStateChanged(z);
    }
}
