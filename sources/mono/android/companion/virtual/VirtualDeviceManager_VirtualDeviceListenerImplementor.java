package mono.android.companion.virtual;

import android.companion.virtual.VirtualDeviceManager$VirtualDeviceListener;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class VirtualDeviceManager_VirtualDeviceListenerImplementor implements IGCUserPeer, VirtualDeviceManager$VirtualDeviceListener {
    public static final String __md_methods = "n_onVirtualDeviceClosed:(I)V:GetOnVirtualDeviceClosed_IHandler:Android.Companion.Virtual.VirtualDeviceManager+IVirtualDeviceListener, Mono.Android, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null\nn_onVirtualDeviceCreated:(I)V:GetOnVirtualDeviceCreated_IHandler:Android.Companion.Virtual.VirtualDeviceManager+IVirtualDeviceListener, Mono.Android, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null\n";
    private ArrayList refList;

    static {
        Runtime.register("Android.Companion.Virtual.VirtualDeviceManager+IVirtualDeviceListenerImplementor, Mono.Android", VirtualDeviceManager_VirtualDeviceListenerImplementor.class, __md_methods);
    }

    public VirtualDeviceManager_VirtualDeviceListenerImplementor() {
        if (getClass() == VirtualDeviceManager_VirtualDeviceListenerImplementor.class) {
            TypeManager.Activate("Android.Companion.Virtual.VirtualDeviceManager+IVirtualDeviceListenerImplementor, Mono.Android", "", this, new Object[0]);
        }
    }

    private native void n_onVirtualDeviceClosed(int i);

    private native void n_onVirtualDeviceCreated(int i);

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

    public void onVirtualDeviceClosed(int i) {
        n_onVirtualDeviceClosed(i);
    }

    public void onVirtualDeviceCreated(int i) {
        n_onVirtualDeviceCreated(i);
    }
}
