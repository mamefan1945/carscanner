package mono.android.drm;

import android.drm.DrmInfoEvent;
import android.drm.DrmManagerClient;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class DrmManagerClient_OnInfoListenerImplementor implements IGCUserPeer, DrmManagerClient.OnInfoListener {
    public static final String __md_methods = "n_onInfo:(Landroid/drm/DrmManagerClient;Landroid/drm/DrmInfoEvent;)V:GetOnInfo_Landroid_drm_DrmManagerClient_Landroid_drm_DrmInfoEvent_Handler:Android.Drm.DrmManagerClient+IOnInfoListenerInvoker, Mono.Android, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null\n";
    private ArrayList refList;

    static {
        Runtime.register("Android.Drm.DrmManagerClient+IOnInfoListenerImplementor, Mono.Android", DrmManagerClient_OnInfoListenerImplementor.class, __md_methods);
    }

    public DrmManagerClient_OnInfoListenerImplementor() {
        if (getClass() == DrmManagerClient_OnInfoListenerImplementor.class) {
            TypeManager.Activate("Android.Drm.DrmManagerClient+IOnInfoListenerImplementor, Mono.Android", "", this, new Object[0]);
        }
    }

    private native void n_onInfo(DrmManagerClient drmManagerClient, DrmInfoEvent drmInfoEvent);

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

    @Override // android.drm.DrmManagerClient.OnInfoListener
    public void onInfo(DrmManagerClient drmManagerClient, DrmInfoEvent drmInfoEvent) {
        n_onInfo(drmManagerClient, drmInfoEvent);
    }
}
