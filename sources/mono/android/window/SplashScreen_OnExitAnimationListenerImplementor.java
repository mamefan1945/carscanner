package mono.android.window;

import android.window.SplashScreen$OnExitAnimationListener;
import android.window.SplashScreenView;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class SplashScreen_OnExitAnimationListenerImplementor implements IGCUserPeer, SplashScreen$OnExitAnimationListener {
    public static final String __md_methods = "n_onSplashScreenExit:(Landroid/window/SplashScreenView;)V:GetOnSplashScreenExit_Landroid_window_SplashScreenView_Handler:Android.Window.ISplashScreenOnExitAnimationListenerInvoker, Mono.Android, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null\n";
    private ArrayList refList;

    static {
        Runtime.register("Android.Window.ISplashScreenOnExitAnimationListenerImplementor, Mono.Android", SplashScreen_OnExitAnimationListenerImplementor.class, __md_methods);
    }

    public SplashScreen_OnExitAnimationListenerImplementor() {
        if (getClass() == SplashScreen_OnExitAnimationListenerImplementor.class) {
            TypeManager.Activate("Android.Window.ISplashScreenOnExitAnimationListenerImplementor, Mono.Android", "", this, new Object[0]);
        }
    }

    private native void n_onSplashScreenExit(SplashScreenView splashScreenView);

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

    public void onSplashScreenExit(SplashScreenView splashScreenView) {
        n_onSplashScreenExit(splashScreenView);
    }
}
