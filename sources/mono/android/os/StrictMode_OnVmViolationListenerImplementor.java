package mono.android.os;

import android.os.StrictMode$OnVmViolationListener;
import android.os.strictmode.Violation;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class StrictMode_OnVmViolationListenerImplementor implements IGCUserPeer, StrictMode$OnVmViolationListener {
    public static final String __md_methods = "n_onVmViolation:(Landroid/os/strictmode/Violation;)V:GetOnVmViolation_Landroid_os_strictmode_Violation_Handler:Android.OS.StrictMode+IOnVmViolationListenerInvoker, Mono.Android, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null\n";
    private ArrayList refList;

    static {
        Runtime.register("Android.OS.StrictMode+IOnVmViolationListenerImplementor, Mono.Android", StrictMode_OnVmViolationListenerImplementor.class, __md_methods);
    }

    public StrictMode_OnVmViolationListenerImplementor() {
        if (getClass() == StrictMode_OnVmViolationListenerImplementor.class) {
            TypeManager.Activate("Android.OS.StrictMode+IOnVmViolationListenerImplementor, Mono.Android", "", this, new Object[0]);
        }
    }

    private native void n_onVmViolation(Violation violation);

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

    public void onVmViolation(Violation violation) {
        n_onVmViolation(violation);
    }
}
