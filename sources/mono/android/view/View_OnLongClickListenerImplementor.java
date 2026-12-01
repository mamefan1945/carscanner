package mono.android.view;

import android.view.View;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class View_OnLongClickListenerImplementor implements IGCUserPeer, View.OnLongClickListener {
    public static final String __md_methods = "n_onLongClick:(Landroid/view/View;)Z:GetOnLongClick_Landroid_view_View_Handler:Android.Views.View+IOnLongClickListenerInvoker, Mono.Android, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null\nn_onLongClickUseDefaultHapticFeedback:(Landroid/view/View;)Z:GetOnLongClickUseDefaultHapticFeedback_Landroid_view_View_Handler:Android.Views.View+IOnLongClickListener, Mono.Android, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null\n";
    private ArrayList refList;

    static {
        Runtime.register("Android.Views.View+IOnLongClickListenerImplementor, Mono.Android", View_OnLongClickListenerImplementor.class, __md_methods);
    }

    public View_OnLongClickListenerImplementor() {
        if (getClass() == View_OnLongClickListenerImplementor.class) {
            TypeManager.Activate("Android.Views.View+IOnLongClickListenerImplementor, Mono.Android", "", this, new Object[0]);
        }
    }

    private native boolean n_onLongClick(View view);

    private native boolean n_onLongClickUseDefaultHapticFeedback(View view);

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

    @Override // android.view.View.OnLongClickListener
    public boolean onLongClick(View view) {
        return n_onLongClick(view);
    }

    @Override // android.view.View.OnLongClickListener
    public boolean onLongClickUseDefaultHapticFeedback(View view) {
        return n_onLongClickUseDefaultHapticFeedback(view);
    }
}
