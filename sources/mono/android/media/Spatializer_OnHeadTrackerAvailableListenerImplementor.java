package mono.android.media;

import android.media.Spatializer;
import android.media.Spatializer$OnHeadTrackerAvailableListener;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class Spatializer_OnHeadTrackerAvailableListenerImplementor implements IGCUserPeer, Spatializer$OnHeadTrackerAvailableListener {
    public static final String __md_methods = "n_onHeadTrackerAvailableChanged:(Landroid/media/Spatializer;Z)V:GetOnHeadTrackerAvailableChanged_Landroid_media_Spatializer_ZHandler:Android.Media.Spatializer+IOnHeadTrackerAvailableListenerInvoker, Mono.Android, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null\n";
    private ArrayList refList;

    static {
        Runtime.register("Android.Media.Spatializer+IOnHeadTrackerAvailableListenerImplementor, Mono.Android", Spatializer_OnHeadTrackerAvailableListenerImplementor.class, __md_methods);
    }

    public Spatializer_OnHeadTrackerAvailableListenerImplementor() {
        if (getClass() == Spatializer_OnHeadTrackerAvailableListenerImplementor.class) {
            TypeManager.Activate("Android.Media.Spatializer+IOnHeadTrackerAvailableListenerImplementor, Mono.Android", "", this, new Object[0]);
        }
    }

    private native void n_onHeadTrackerAvailableChanged(Spatializer spatializer, boolean z);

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

    public void onHeadTrackerAvailableChanged(Spatializer spatializer, boolean z) {
        n_onHeadTrackerAvailableChanged(spatializer, z);
    }
}
