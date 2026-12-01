package mono.android.telephony;

import android.telephony.TelephonyCallback$ImsCallDisconnectCauseListener;
import android.telephony.ims.ImsReasonInfo;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class TelephonyCallback_ImsCallDisconnectCauseListenerImplementor implements IGCUserPeer, TelephonyCallback$ImsCallDisconnectCauseListener {
    public static final String __md_methods = "n_onImsCallDisconnectCauseChanged:(Landroid/telephony/ims/ImsReasonInfo;)V:GetOnImsCallDisconnectCauseChanged_Landroid_telephony_ims_ImsReasonInfo_Handler:Android.Telephony.TelephonyCallback+IImsCallDisconnectCauseListenerInvoker, Mono.Android, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null\n";
    private ArrayList refList;

    static {
        Runtime.register("Android.Telephony.TelephonyCallback+IImsCallDisconnectCauseListenerImplementor, Mono.Android", TelephonyCallback_ImsCallDisconnectCauseListenerImplementor.class, __md_methods);
    }

    public TelephonyCallback_ImsCallDisconnectCauseListenerImplementor() {
        if (getClass() == TelephonyCallback_ImsCallDisconnectCauseListenerImplementor.class) {
            TypeManager.Activate("Android.Telephony.TelephonyCallback+IImsCallDisconnectCauseListenerImplementor, Mono.Android", "", this, new Object[0]);
        }
    }

    private native void n_onImsCallDisconnectCauseChanged(ImsReasonInfo imsReasonInfo);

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

    public void onImsCallDisconnectCauseChanged(ImsReasonInfo imsReasonInfo) {
        n_onImsCallDisconnectCauseChanged(imsReasonInfo);
    }
}
