package mono.android.sax;

import android.sax.EndElementListener;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class EndElementListenerImplementor implements IGCUserPeer, EndElementListener {
    public static final String __md_methods = "n_end:()V:GetEndHandler:Android.Sax.IEndElementListenerInvoker, Mono.Android, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null\n";
    private ArrayList refList;

    static {
        Runtime.register("Android.Sax.IEndElementListenerImplementor, Mono.Android", EndElementListenerImplementor.class, __md_methods);
    }

    public EndElementListenerImplementor() {
        if (getClass() == EndElementListenerImplementor.class) {
            TypeManager.Activate("Android.Sax.IEndElementListenerImplementor, Mono.Android", "", this, new Object[0]);
        }
    }

    private native void n_end();

    @Override // android.sax.EndElementListener
    public void end() {
        n_end();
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
