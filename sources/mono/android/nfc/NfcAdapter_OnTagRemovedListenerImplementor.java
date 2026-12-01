package mono.android.nfc;

import android.nfc.NfcAdapter$OnTagRemovedListener;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class NfcAdapter_OnTagRemovedListenerImplementor implements IGCUserPeer, NfcAdapter$OnTagRemovedListener {
    public static final String __md_methods = "n_onTagRemoved:()V:GetOnTagRemovedHandler:Android.Nfc.NfcAdapter+IOnTagRemovedListenerInvoker, Mono.Android, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null\n";
    private ArrayList refList;

    static {
        Runtime.register("Android.Nfc.NfcAdapter+IOnTagRemovedListenerImplementor, Mono.Android", NfcAdapter_OnTagRemovedListenerImplementor.class, __md_methods);
    }

    public NfcAdapter_OnTagRemovedListenerImplementor() {
        if (getClass() == NfcAdapter_OnTagRemovedListenerImplementor.class) {
            TypeManager.Activate("Android.Nfc.NfcAdapter+IOnTagRemovedListenerImplementor, Mono.Android", "", this, new Object[0]);
        }
    }

    private native void n_onTagRemoved();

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

    public void onTagRemoved() {
        n_onTagRemoved();
    }
}
