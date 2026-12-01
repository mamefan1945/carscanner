package mono.android.view;

import android.view.GestureDetector;
import android.view.MotionEvent;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class GestureDetector_OnContextClickListenerImplementor implements IGCUserPeer, GestureDetector.OnContextClickListener {
    public static final String __md_methods = "n_onContextClick:(Landroid/view/MotionEvent;)Z:GetOnContextClick_Landroid_view_MotionEvent_Handler:Android.Views.GestureDetector+IOnContextClickListenerInvoker, Mono.Android, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null\n";
    private ArrayList refList;

    static {
        Runtime.register("Android.Views.GestureDetector+IOnContextClickListenerImplementor, Mono.Android", GestureDetector_OnContextClickListenerImplementor.class, __md_methods);
    }

    public GestureDetector_OnContextClickListenerImplementor() {
        if (getClass() == GestureDetector_OnContextClickListenerImplementor.class) {
            TypeManager.Activate("Android.Views.GestureDetector+IOnContextClickListenerImplementor, Mono.Android", "", this, new Object[0]);
        }
    }

    private native boolean n_onContextClick(MotionEvent motionEvent);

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

    @Override // android.view.GestureDetector.OnContextClickListener
    public boolean onContextClick(MotionEvent motionEvent) {
        return n_onContextClick(motionEvent);
    }
}
