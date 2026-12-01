package crc64f73c44629fc2a9cd;

import android.view.ViewTreeObserver;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class AndroidLayoutTrace implements IGCUserPeer, ViewTreeObserver.OnGlobalLayoutListener, ViewTreeObserver.OnPreDrawListener {
    public static final String __md_methods = "n_onGlobalLayout:()V:GetOnGlobalLayoutHandler:Android.Views.ViewTreeObserver+IOnGlobalLayoutListenerInvoker, Mono.Android, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null\nn_onPreDraw:()Z:GetOnPreDrawHandler:Android.Views.ViewTreeObserver+IOnPreDrawListenerInvoker, Mono.Android, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null\n";
    private ArrayList refList;

    static {
        Runtime.register("CarScannerMaui.Droid.Diagnostics.AndroidLayoutTrace, CarScannerMaui.Droid", AndroidLayoutTrace.class, __md_methods);
    }

    public AndroidLayoutTrace() {
        if (getClass() == AndroidLayoutTrace.class) {
            TypeManager.Activate("CarScannerMaui.Droid.Diagnostics.AndroidLayoutTrace, CarScannerMaui.Droid", "", this, new Object[0]);
        }
    }

    private native void n_onGlobalLayout();

    private native boolean n_onPreDraw();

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

    @Override // android.view.ViewTreeObserver.OnGlobalLayoutListener
    public void onGlobalLayout() {
        n_onGlobalLayout();
    }

    @Override // android.view.ViewTreeObserver.OnPreDrawListener
    public boolean onPreDraw() {
        return n_onPreDraw();
    }
}
