package mono.android.view;

import android.view.MotionEvent;
import android.view.View;
import android.view.View$OnCapturedPointerListener;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class View_OnCapturedPointerListenerImplementor implements IGCUserPeer, View$OnCapturedPointerListener {
    public static final String __md_methods = "n_onCapturedPointer:(Landroid/view/View;Landroid/view/MotionEvent;)Z:GetOnCapturedPointer_Landroid_view_View_Landroid_view_MotionEvent_Handler:Android.Views.View+IOnCapturedPointerListenerInvoker, Mono.Android, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null\n";
    private ArrayList refList;

    static {
        Runtime.register("Android.Views.View+IOnCapturedPointerListenerImplementor, Mono.Android", View_OnCapturedPointerListenerImplementor.class, __md_methods);
    }

    public View_OnCapturedPointerListenerImplementor() {
        if (getClass() == View_OnCapturedPointerListenerImplementor.class) {
            TypeManager.Activate("Android.Views.View+IOnCapturedPointerListenerImplementor, Mono.Android", "", this, new Object[0]);
        }
    }

    private native boolean n_onCapturedPointer(View view, MotionEvent motionEvent);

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

    public boolean onCapturedPointer(View view, MotionEvent motionEvent) {
        return n_onCapturedPointer(view, motionEvent);
    }
}
