package mono.android.media;

import android.media.MediaDrm;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class MediaDrm_OnExpirationUpdateListenerImplementor implements IGCUserPeer, MediaDrm.OnExpirationUpdateListener {
    public static final String __md_methods = "n_onExpirationUpdate:(Landroid/media/MediaDrm;[BJ)V:GetOnExpirationUpdate_Landroid_media_MediaDrm_arrayBJHandler:Android.Media.MediaDrm+IOnExpirationUpdateListenerInvoker, Mono.Android, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null\n";
    private ArrayList refList;

    static {
        Runtime.register("Android.Media.MediaDrm+IOnExpirationUpdateListenerImplementor, Mono.Android", MediaDrm_OnExpirationUpdateListenerImplementor.class, __md_methods);
    }

    public MediaDrm_OnExpirationUpdateListenerImplementor() {
        if (getClass() == MediaDrm_OnExpirationUpdateListenerImplementor.class) {
            TypeManager.Activate("Android.Media.MediaDrm+IOnExpirationUpdateListenerImplementor, Mono.Android", "", this, new Object[0]);
        }
    }

    private native void n_onExpirationUpdate(MediaDrm mediaDrm, byte[] bArr, long j);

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

    @Override // android.media.MediaDrm.OnExpirationUpdateListener
    public void onExpirationUpdate(MediaDrm mediaDrm, byte[] bArr, long j) {
        n_onExpirationUpdate(mediaDrm, bArr, j);
    }
}
