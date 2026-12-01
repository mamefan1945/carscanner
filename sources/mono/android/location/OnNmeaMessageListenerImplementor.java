package mono.android.location;

import android.location.OnNmeaMessageListener;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class OnNmeaMessageListenerImplementor implements IGCUserPeer, OnNmeaMessageListener {
    public static final String __md_methods = "n_onNmeaMessage:(Ljava/lang/String;J)V:GetOnNmeaMessage_Ljava_lang_String_JHandler:Android.Locations.IOnNmeaMessageListenerInvoker, Mono.Android, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null\n";
    private ArrayList refList;

    static {
        Runtime.register("Android.Locations.IOnNmeaMessageListenerImplementor, Mono.Android", OnNmeaMessageListenerImplementor.class, __md_methods);
    }

    public OnNmeaMessageListenerImplementor() {
        if (getClass() == OnNmeaMessageListenerImplementor.class) {
            TypeManager.Activate("Android.Locations.IOnNmeaMessageListenerImplementor, Mono.Android", "", this, new Object[0]);
        }
    }

    private native void n_onNmeaMessage(String str, long j);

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

    public void onNmeaMessage(String str, long j) {
        n_onNmeaMessage(str, j);
    }
}
