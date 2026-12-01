package mono.android.telephony;

import android.telephony.CellIdentity;
import android.telephony.TelephonyCallback$RegistrationFailedListener;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class TelephonyCallback_RegistrationFailedListenerImplementor implements IGCUserPeer, TelephonyCallback$RegistrationFailedListener {
    public static final String __md_methods = "n_onRegistrationFailed:(Landroid/telephony/CellIdentity;Ljava/lang/String;III)V:GetOnRegistrationFailed_Landroid_telephony_CellIdentity_Ljava_lang_String_IIIHandler:Android.Telephony.TelephonyCallback+IRegistrationFailedListenerInvoker, Mono.Android, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null\n";
    private ArrayList refList;

    static {
        Runtime.register("Android.Telephony.TelephonyCallback+IRegistrationFailedListenerImplementor, Mono.Android", TelephonyCallback_RegistrationFailedListenerImplementor.class, __md_methods);
    }

    public TelephonyCallback_RegistrationFailedListenerImplementor() {
        if (getClass() == TelephonyCallback_RegistrationFailedListenerImplementor.class) {
            TypeManager.Activate("Android.Telephony.TelephonyCallback+IRegistrationFailedListenerImplementor, Mono.Android", "", this, new Object[0]);
        }
    }

    private native void n_onRegistrationFailed(CellIdentity cellIdentity, String str, int i, int i2, int i3);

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

    public void onRegistrationFailed(CellIdentity cellIdentity, String str, int i, int i2, int i3) {
        n_onRegistrationFailed(cellIdentity, str, i, i2, i3);
    }
}
