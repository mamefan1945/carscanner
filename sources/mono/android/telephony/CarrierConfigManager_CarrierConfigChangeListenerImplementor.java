package mono.android.telephony;

import android.telephony.CarrierConfigManager$CarrierConfigChangeListener;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class CarrierConfigManager_CarrierConfigChangeListenerImplementor implements IGCUserPeer, CarrierConfigManager$CarrierConfigChangeListener {
    public static final String __md_methods = "n_onCarrierConfigChanged:(IIII)V:GetOnCarrierConfigChanged_IIIIHandler:Android.Telephony.CarrierConfigManager+ICarrierConfigChangeListenerInvoker, Mono.Android, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null\n";
    private ArrayList refList;

    static {
        Runtime.register("Android.Telephony.CarrierConfigManager+ICarrierConfigChangeListenerImplementor, Mono.Android", CarrierConfigManager_CarrierConfigChangeListenerImplementor.class, __md_methods);
    }

    public CarrierConfigManager_CarrierConfigChangeListenerImplementor() {
        if (getClass() == CarrierConfigManager_CarrierConfigChangeListenerImplementor.class) {
            TypeManager.Activate("Android.Telephony.CarrierConfigManager+ICarrierConfigChangeListenerImplementor, Mono.Android", "", this, new Object[0]);
        }
    }

    private native void n_onCarrierConfigChanged(int i, int i2, int i3, int i4);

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

    public void onCarrierConfigChanged(int i, int i2, int i3, int i4) {
        n_onCarrierConfigChanged(i, i2, i3, i4);
    }
}
