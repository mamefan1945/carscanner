package mono.android.view;

import android.view.AttachedSurfaceControl$OnBufferTransformHintChangedListener;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class AttachedSurfaceControl_OnBufferTransformHintChangedListenerImplementor implements IGCUserPeer, AttachedSurfaceControl$OnBufferTransformHintChangedListener {
    public static final String __md_methods = "n_onBufferTransformHintChanged:(I)V:GetOnBufferTransformHintChanged_IHandler:Android.Views.IAttachedSurfaceControl+IOnBufferTransformHintChangedListenerInvoker, Mono.Android, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null\n";
    private ArrayList refList;

    static {
        Runtime.register("Android.Views.IAttachedSurfaceControl+IOnBufferTransformHintChangedListenerImplementor, Mono.Android", AttachedSurfaceControl_OnBufferTransformHintChangedListenerImplementor.class, __md_methods);
    }

    public AttachedSurfaceControl_OnBufferTransformHintChangedListenerImplementor() {
        if (getClass() == AttachedSurfaceControl_OnBufferTransformHintChangedListenerImplementor.class) {
            TypeManager.Activate("Android.Views.IAttachedSurfaceControl+IOnBufferTransformHintChangedListenerImplementor, Mono.Android", "", this, new Object[0]);
        }
    }

    private native void n_onBufferTransformHintChanged(int i);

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

    public void onBufferTransformHintChanged(int i) {
        n_onBufferTransformHintChanged(i);
    }
}
