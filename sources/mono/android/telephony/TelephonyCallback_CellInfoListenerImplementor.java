package mono.android.telephony;

import android.telephony.TelephonyCallback$CellInfoListener;
import java.util.ArrayList;
import java.util.List;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class TelephonyCallback_CellInfoListenerImplementor implements IGCUserPeer, TelephonyCallback$CellInfoListener {
    public static final String __md_methods = "n_onCellInfoChanged:(Ljava/util/List;)V:GetOnCellInfoChanged_Ljava_util_List_Handler:Android.Telephony.TelephonyCallback+ICellInfoListenerInvoker, Mono.Android, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null\n";
    private ArrayList refList;

    static {
        Runtime.register("Android.Telephony.TelephonyCallback+ICellInfoListenerImplementor, Mono.Android", TelephonyCallback_CellInfoListenerImplementor.class, __md_methods);
    }

    public TelephonyCallback_CellInfoListenerImplementor() {
        if (getClass() == TelephonyCallback_CellInfoListenerImplementor.class) {
            TypeManager.Activate("Android.Telephony.TelephonyCallback+ICellInfoListenerImplementor, Mono.Android", "", this, new Object[0]);
        }
    }

    private native void n_onCellInfoChanged(List list);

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

    public void onCellInfoChanged(List list) {
        n_onCellInfoChanged(list);
    }
}
