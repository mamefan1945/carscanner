package mono.android.os;

import android.os.PowerManager$OnThermalStatusChangedListener;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class PowerManager_OnThermalStatusChangedListenerImplementor implements IGCUserPeer, PowerManager$OnThermalStatusChangedListener {
    public static final String __md_methods = "n_onThermalStatusChanged:(I)V:GetOnThermalStatusChanged_IHandler:Android.OS.PowerManager+IOnThermalStatusChangedListenerInvoker, Mono.Android, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null\n";
    private ArrayList refList;

    static {
        Runtime.register("Android.OS.PowerManager+IOnThermalStatusChangedListenerImplementor, Mono.Android", PowerManager_OnThermalStatusChangedListenerImplementor.class, __md_methods);
    }

    public PowerManager_OnThermalStatusChangedListenerImplementor() {
        if (getClass() == PowerManager_OnThermalStatusChangedListenerImplementor.class) {
            TypeManager.Activate("Android.OS.PowerManager+IOnThermalStatusChangedListenerImplementor, Mono.Android", "", this, new Object[0]);
        }
    }

    private native void n_onThermalStatusChanged(int i);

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

    public void onThermalStatusChanged(int i) {
        n_onThermalStatusChanged(i);
    }
}
