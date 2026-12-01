package mono.android.telephony;

import android.telephony.TelephonyCallback$DataActivityListener;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class TelephonyCallback_DataActivityListenerImplementor implements IGCUserPeer, TelephonyCallback$DataActivityListener {
    public static final String __md_methods = "n_onDataActivity:(I)V:GetOnDataActivity_IHandler:Android.Telephony.TelephonyCallback+IDataActivityListenerInvoker, Mono.Android, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null\n";
    private ArrayList refList;

    static {
        Runtime.register("Android.Telephony.TelephonyCallback+IDataActivityListenerImplementor, Mono.Android", TelephonyCallback_DataActivityListenerImplementor.class, __md_methods);
    }

    public TelephonyCallback_DataActivityListenerImplementor() {
        if (getClass() == TelephonyCallback_DataActivityListenerImplementor.class) {
            TypeManager.Activate("Android.Telephony.TelephonyCallback+IDataActivityListenerImplementor, Mono.Android", "", this, new Object[0]);
        }
    }

    private native void n_onDataActivity(int i);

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

    public void onDataActivity(int i) {
        n_onDataActivity(i);
    }
}
