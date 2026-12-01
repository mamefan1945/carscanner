package mono.android.view;

import android.view.WindowInsetsAnimationControlListener;
import android.view.WindowInsetsAnimationController;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class WindowInsetsAnimationControlListenerImplementor implements IGCUserPeer, WindowInsetsAnimationControlListener {
    public static final String __md_methods = "n_onCancelled:(Landroid/view/WindowInsetsAnimationController;)V:GetOnCancelled_Landroid_view_WindowInsetsAnimationController_Handler:Android.Views.IWindowInsetsAnimationControlListenerInvoker, Mono.Android, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null\nn_onFinished:(Landroid/view/WindowInsetsAnimationController;)V:GetOnFinished_Landroid_view_WindowInsetsAnimationController_Handler:Android.Views.IWindowInsetsAnimationControlListenerInvoker, Mono.Android, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null\nn_onReady:(Landroid/view/WindowInsetsAnimationController;I)V:GetOnReady_Landroid_view_WindowInsetsAnimationController_IHandler:Android.Views.IWindowInsetsAnimationControlListenerInvoker, Mono.Android, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null\n";
    private ArrayList refList;

    static {
        Runtime.register("Android.Views.IWindowInsetsAnimationControlListenerImplementor, Mono.Android", WindowInsetsAnimationControlListenerImplementor.class, __md_methods);
    }

    public WindowInsetsAnimationControlListenerImplementor() {
        if (getClass() == WindowInsetsAnimationControlListenerImplementor.class) {
            TypeManager.Activate("Android.Views.IWindowInsetsAnimationControlListenerImplementor, Mono.Android", "", this, new Object[0]);
        }
    }

    private native void n_onCancelled(WindowInsetsAnimationController windowInsetsAnimationController);

    private native void n_onFinished(WindowInsetsAnimationController windowInsetsAnimationController);

    private native void n_onReady(WindowInsetsAnimationController windowInsetsAnimationController, int i);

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

    public void onCancelled(WindowInsetsAnimationController windowInsetsAnimationController) {
        n_onCancelled(windowInsetsAnimationController);
    }

    public void onFinished(WindowInsetsAnimationController windowInsetsAnimationController) {
        n_onFinished(windowInsetsAnimationController);
    }

    public void onReady(WindowInsetsAnimationController windowInsetsAnimationController, int i) {
        n_onReady(windowInsetsAnimationController, i);
    }
}
