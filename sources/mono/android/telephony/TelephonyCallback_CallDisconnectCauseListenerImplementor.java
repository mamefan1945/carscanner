package mono.android.telephony;

import android.telephony.TelephonyCallback$CallDisconnectCauseListener;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class TelephonyCallback_CallDisconnectCauseListenerImplementor implements IGCUserPeer, TelephonyCallback$CallDisconnectCauseListener {
    public static final String __md_methods = "n_onCallDisconnectCauseChanged:(II)V:GetOnCallDisconnectCauseChanged_IIHandler:Android.Telephony.TelephonyCallback+ICallDisconnectCauseListenerInvoker, Mono.Android, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null\n";
    private ArrayList refList;

    static {
        Runtime.register("Android.Telephony.TelephonyCallback+ICallDisconnectCauseListenerImplementor, Mono.Android", TelephonyCallback_CallDisconnectCauseListenerImplementor.class, __md_methods);
    }

    public TelephonyCallback_CallDisconnectCauseListenerImplementor() {
        if (getClass() == TelephonyCallback_CallDisconnectCauseListenerImplementor.class) {
            TypeManager.Activate("Android.Telephony.TelephonyCallback+ICallDisconnectCauseListenerImplementor, Mono.Android", "", this, new Object[0]);
        }
    }

    private native void n_onCallDisconnectCauseChanged(int i, int i2);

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

    public void onCallDisconnectCauseChanged(int i, int i2) {
        n_onCallDisconnectCauseChanged(i, i2);
    }
}
