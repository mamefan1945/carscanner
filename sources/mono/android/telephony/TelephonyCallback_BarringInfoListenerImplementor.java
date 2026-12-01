package mono.android.telephony;

import android.telephony.BarringInfo;
import android.telephony.TelephonyCallback$BarringInfoListener;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class TelephonyCallback_BarringInfoListenerImplementor implements IGCUserPeer, TelephonyCallback$BarringInfoListener {
    public static final String __md_methods = "n_onBarringInfoChanged:(Landroid/telephony/BarringInfo;)V:GetOnBarringInfoChanged_Landroid_telephony_BarringInfo_Handler:Android.Telephony.TelephonyCallback+IBarringInfoListenerInvoker, Mono.Android, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null\n";
    private ArrayList refList;

    static {
        Runtime.register("Android.Telephony.TelephonyCallback+IBarringInfoListenerImplementor, Mono.Android", TelephonyCallback_BarringInfoListenerImplementor.class, __md_methods);
    }

    public TelephonyCallback_BarringInfoListenerImplementor() {
        if (getClass() == TelephonyCallback_BarringInfoListenerImplementor.class) {
            TypeManager.Activate("Android.Telephony.TelephonyCallback+IBarringInfoListenerImplementor, Mono.Android", "", this, new Object[0]);
        }
    }

    private native void n_onBarringInfoChanged(BarringInfo barringInfo);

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

    public void onBarringInfoChanged(BarringInfo barringInfo) {
        n_onBarringInfoChanged(barringInfo);
    }
}
