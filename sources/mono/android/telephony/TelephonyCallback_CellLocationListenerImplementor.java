package mono.android.telephony;

import android.telephony.CellLocation;
import android.telephony.TelephonyCallback$CellLocationListener;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class TelephonyCallback_CellLocationListenerImplementor implements IGCUserPeer, TelephonyCallback$CellLocationListener {
    public static final String __md_methods = "n_onCellLocationChanged:(Landroid/telephony/CellLocation;)V:GetOnCellLocationChanged_Landroid_telephony_CellLocation_Handler:Android.Telephony.TelephonyCallback+ICellLocationListenerInvoker, Mono.Android, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null\n";
    private ArrayList refList;

    static {
        Runtime.register("Android.Telephony.TelephonyCallback+ICellLocationListenerImplementor, Mono.Android", TelephonyCallback_CellLocationListenerImplementor.class, __md_methods);
    }

    public TelephonyCallback_CellLocationListenerImplementor() {
        if (getClass() == TelephonyCallback_CellLocationListenerImplementor.class) {
            TypeManager.Activate("Android.Telephony.TelephonyCallback+ICellLocationListenerImplementor, Mono.Android", "", this, new Object[0]);
        }
    }

    private native void n_onCellLocationChanged(CellLocation cellLocation);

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

    public void onCellLocationChanged(CellLocation cellLocation) {
        n_onCellLocationChanged(cellLocation);
    }
}
