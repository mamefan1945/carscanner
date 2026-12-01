package mono.android.os;

import android.os.PowerManager$OnThermalHeadroomChangedListener;
import java.util.ArrayList;
import java.util.Map;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class PowerManager_OnThermalHeadroomChangedListenerImplementor implements IGCUserPeer, PowerManager$OnThermalHeadroomChangedListener {
    public static final String __md_methods = "n_onThermalHeadroomChanged:(FFILjava/util/Map;)V:GetOnThermalHeadroomChanged_FFILjava_util_Map_Handler:Android.OS.PowerManager+IOnThermalHeadroomChangedListenerInvoker, Mono.Android, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null\n";
    private ArrayList refList;

    static {
        Runtime.register("Android.OS.PowerManager+IOnThermalHeadroomChangedListenerImplementor, Mono.Android", PowerManager_OnThermalHeadroomChangedListenerImplementor.class, __md_methods);
    }

    public PowerManager_OnThermalHeadroomChangedListenerImplementor() {
        if (getClass() == PowerManager_OnThermalHeadroomChangedListenerImplementor.class) {
            TypeManager.Activate("Android.OS.PowerManager+IOnThermalHeadroomChangedListenerImplementor, Mono.Android", "", this, new Object[0]);
        }
    }

    private native void n_onThermalHeadroomChanged(float f, float f2, int i, Map map);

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

    public void onThermalHeadroomChanged(float f, float f2, int i, Map map) {
        n_onThermalHeadroomChanged(f, f2, i, map);
    }
}
