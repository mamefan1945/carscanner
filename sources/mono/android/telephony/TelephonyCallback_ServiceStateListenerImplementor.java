package mono.android.telephony;

import android.telephony.ServiceState;
import android.telephony.TelephonyCallback$ServiceStateListener;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class TelephonyCallback_ServiceStateListenerImplementor implements IGCUserPeer, TelephonyCallback$ServiceStateListener {
    public static final String __md_methods = "n_onServiceStateChanged:(Landroid/telephony/ServiceState;)V:GetOnServiceStateChanged_Landroid_telephony_ServiceState_Handler:Android.Telephony.TelephonyCallback+IServiceStateListenerInvoker, Mono.Android, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null\n";
    private ArrayList refList;

    static {
        Runtime.register("Android.Telephony.TelephonyCallback+IServiceStateListenerImplementor, Mono.Android", TelephonyCallback_ServiceStateListenerImplementor.class, __md_methods);
    }

    public TelephonyCallback_ServiceStateListenerImplementor() {
        if (getClass() == TelephonyCallback_ServiceStateListenerImplementor.class) {
            TypeManager.Activate("Android.Telephony.TelephonyCallback+IServiceStateListenerImplementor, Mono.Android", "", this, new Object[0]);
        }
    }

    private native void n_onServiceStateChanged(ServiceState serviceState);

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

    public void onServiceStateChanged(ServiceState serviceState) {
        n_onServiceStateChanged(serviceState);
    }
}
