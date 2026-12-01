package crc642e1c3a97189f683d;

import android.view.Choreographer;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class AndroidChoreoTicker implements IGCUserPeer, Choreographer.FrameCallback {
    public static final String __md_methods = "n_doFrame:(J)V:GetDoFrame_JHandler:Android.Views.Choreographer+IFrameCallbackInvoker, Mono.Android, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null\n";
    private ArrayList refList;

    static {
        Runtime.register("CarScannerMaui.Droid.Common.AndroidChoreoTicker, CarScannerMaui.Droid", AndroidChoreoTicker.class, __md_methods);
    }

    public AndroidChoreoTicker() {
        if (getClass() == AndroidChoreoTicker.class) {
            TypeManager.Activate("CarScannerMaui.Droid.Common.AndroidChoreoTicker, CarScannerMaui.Droid", "", this, new Object[0]);
        }
    }

    private native void n_doFrame(long j);

    @Override // android.view.Choreographer.FrameCallback
    public void doFrame(long j) {
        n_doFrame(j);
    }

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
}
