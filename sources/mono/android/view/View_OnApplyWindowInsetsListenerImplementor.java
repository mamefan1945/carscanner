package mono.android.view;

import android.view.View;
import android.view.WindowInsets;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class View_OnApplyWindowInsetsListenerImplementor implements IGCUserPeer, View.OnApplyWindowInsetsListener {
    public static final String __md_methods = "n_onApplyWindowInsets:(Landroid/view/View;Landroid/view/WindowInsets;)Landroid/view/WindowInsets;:GetOnApplyWindowInsets_Landroid_view_View_Landroid_view_WindowInsets_Handler:Android.Views.View+IOnApplyWindowInsetsListenerInvoker, Mono.Android, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null\n";
    private ArrayList refList;

    static {
        Runtime.register("Android.Views.View+IOnApplyWindowInsetsListenerImplementor, Mono.Android", View_OnApplyWindowInsetsListenerImplementor.class, __md_methods);
    }

    public View_OnApplyWindowInsetsListenerImplementor() {
        if (getClass() == View_OnApplyWindowInsetsListenerImplementor.class) {
            TypeManager.Activate("Android.Views.View+IOnApplyWindowInsetsListenerImplementor, Mono.Android", "", this, new Object[0]);
        }
    }

    private native WindowInsets n_onApplyWindowInsets(View view, WindowInsets windowInsets);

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

    @Override // android.view.View.OnApplyWindowInsetsListener
    public WindowInsets onApplyWindowInsets(View view, WindowInsets windowInsets) {
        return n_onApplyWindowInsets(view, windowInsets);
    }
}
