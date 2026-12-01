package mono.android.view;

import android.view.SurfaceControl$OnJankDataListener;
import java.util.ArrayList;
import java.util.List;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class SurfaceControl_OnJankDataListenerImplementor implements IGCUserPeer, SurfaceControl$OnJankDataListener {
    public static final String __md_methods = "n_onJankDataAvailable:(Ljava/util/List;)V:GetOnJankDataAvailable_Ljava_util_List_Handler:Android.Views.SurfaceControl+IOnJankDataListenerInvoker, Mono.Android, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null\n";
    private ArrayList refList;

    static {
        Runtime.register("Android.Views.SurfaceControl+IOnJankDataListenerImplementor, Mono.Android", SurfaceControl_OnJankDataListenerImplementor.class, __md_methods);
    }

    public SurfaceControl_OnJankDataListenerImplementor() {
        if (getClass() == SurfaceControl_OnJankDataListenerImplementor.class) {
            TypeManager.Activate("Android.Views.SurfaceControl+IOnJankDataListenerImplementor, Mono.Android", "", this, new Object[0]);
        }
    }

    private native void n_onJankDataAvailable(List list);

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

    public void onJankDataAvailable(List list) {
        n_onJankDataAvailable(list);
    }
}
