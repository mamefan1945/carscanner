package mono.android.telephony;

import android.telephony.TelephonyCallback$DataConnectionStateListener;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class TelephonyCallback_DataConnectionStateListenerImplementor implements IGCUserPeer, TelephonyCallback$DataConnectionStateListener {
    public static final String __md_methods = "n_onDataConnectionStateChanged:(II)V:GetOnDataConnectionStateChanged_IIHandler:Android.Telephony.TelephonyCallback+IDataConnectionStateListenerInvoker, Mono.Android, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null\n";
    private ArrayList refList;

    static {
        Runtime.register("Android.Telephony.TelephonyCallback+IDataConnectionStateListenerImplementor, Mono.Android", TelephonyCallback_DataConnectionStateListenerImplementor.class, __md_methods);
    }

    public TelephonyCallback_DataConnectionStateListenerImplementor() {
        if (getClass() == TelephonyCallback_DataConnectionStateListenerImplementor.class) {
            TypeManager.Activate("Android.Telephony.TelephonyCallback+IDataConnectionStateListenerImplementor, Mono.Android", "", this, new Object[0]);
        }
    }

    private native void n_onDataConnectionStateChanged(int i, int i2);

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

    public void onDataConnectionStateChanged(int i, int i2) {
        n_onDataConnectionStateChanged(i, i2);
    }
}
