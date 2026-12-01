package mono.android.sax;

import android.sax.EndTextElementListener;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class EndTextElementListenerImplementor implements IGCUserPeer, EndTextElementListener {
    public static final String __md_methods = "n_end:(Ljava/lang/String;)V:GetEnd_Ljava_lang_String_Handler:Android.Sax.IEndTextElementListenerInvoker, Mono.Android, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null\n";
    private ArrayList refList;

    static {
        Runtime.register("Android.Sax.IEndTextElementListenerImplementor, Mono.Android", EndTextElementListenerImplementor.class, __md_methods);
    }

    public EndTextElementListenerImplementor() {
        if (getClass() == EndTextElementListenerImplementor.class) {
            TypeManager.Activate("Android.Sax.IEndTextElementListenerImplementor, Mono.Android", "", this, new Object[0]);
        }
    }

    private native void n_end(String str);

    @Override // android.sax.EndTextElementListener
    public void end(String str) {
        n_end(str);
    }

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
}
