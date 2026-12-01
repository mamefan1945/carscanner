package mono.android.renderscript;

import android.renderscript.Allocation;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class Allocation_OnBufferAvailableListenerImplementor implements IGCUserPeer, Allocation.OnBufferAvailableListener {
    public static final String __md_methods = "n_onBufferAvailable:(Landroid/renderscript/Allocation;)V:GetOnBufferAvailable_Landroid_renderscript_Allocation_Handler:Android.Renderscripts.Allocation+IOnBufferAvailableListenerInvoker, Mono.Android, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null\n";
    private ArrayList refList;

    static {
        Runtime.register("Android.Renderscripts.Allocation+IOnBufferAvailableListenerImplementor, Mono.Android", Allocation_OnBufferAvailableListenerImplementor.class, __md_methods);
    }

    public Allocation_OnBufferAvailableListenerImplementor() {
        if (getClass() == Allocation_OnBufferAvailableListenerImplementor.class) {
            TypeManager.Activate("Android.Renderscripts.Allocation+IOnBufferAvailableListenerImplementor, Mono.Android", "", this, new Object[0]);
        }
    }

    private native void n_onBufferAvailable(Allocation allocation);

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

    @Override // android.renderscript.Allocation.OnBufferAvailableListener
    public void onBufferAvailable(Allocation allocation) {
        n_onBufferAvailable(allocation);
    }
}
