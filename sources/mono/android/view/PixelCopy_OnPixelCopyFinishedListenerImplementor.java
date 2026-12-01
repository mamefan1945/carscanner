package mono.android.view;

import android.view.PixelCopy$OnPixelCopyFinishedListener;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class PixelCopy_OnPixelCopyFinishedListenerImplementor implements IGCUserPeer, PixelCopy$OnPixelCopyFinishedListener {
    public static final String __md_methods = "n_onPixelCopyFinished:(I)V:GetOnPixelCopyFinished_IHandler:Android.Views.PixelCopy+IOnPixelCopyFinishedListenerInvoker, Mono.Android, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null\n";
    private ArrayList refList;

    static {
        Runtime.register("Android.Views.PixelCopy+IOnPixelCopyFinishedListenerImplementor, Mono.Android", PixelCopy_OnPixelCopyFinishedListenerImplementor.class, "n_onPixelCopyFinished:(I)V:GetOnPixelCopyFinished_IHandler:Android.Views.PixelCopy+IOnPixelCopyFinishedListenerInvoker, Mono.Android, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null\n");
    }

    public PixelCopy_OnPixelCopyFinishedListenerImplementor() {
        if (getClass() == PixelCopy_OnPixelCopyFinishedListenerImplementor.class) {
            TypeManager.Activate("Android.Views.PixelCopy+IOnPixelCopyFinishedListenerImplementor, Mono.Android", "", this, new Object[0]);
        }
    }

    private native void n_onPixelCopyFinished(int i);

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

    public void onPixelCopyFinished(int i) {
        n_onPixelCopyFinished(i);
    }
}
