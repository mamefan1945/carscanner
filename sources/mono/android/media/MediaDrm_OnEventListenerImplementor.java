package mono.android.media;

import android.media.MediaDrm;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class MediaDrm_OnEventListenerImplementor implements IGCUserPeer, MediaDrm.OnEventListener {
    public static final String __md_methods = "n_onEvent:(Landroid/media/MediaDrm;[BII[B)V:GetOnEvent_Landroid_media_MediaDrm_arrayBIIarrayBHandler:Android.Media.MediaDrm+IOnEventListenerInvoker, Mono.Android, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null\n";
    private ArrayList refList;

    static {
        Runtime.register("Android.Media.MediaDrm+IOnEventListenerImplementor, Mono.Android", MediaDrm_OnEventListenerImplementor.class, __md_methods);
    }

    public MediaDrm_OnEventListenerImplementor() {
        if (getClass() == MediaDrm_OnEventListenerImplementor.class) {
            TypeManager.Activate("Android.Media.MediaDrm+IOnEventListenerImplementor, Mono.Android", "", this, new Object[0]);
        }
    }

    private native void n_onEvent(MediaDrm mediaDrm, byte[] bArr, int i, int i2, byte[] bArr2);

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

    @Override // android.media.MediaDrm.OnEventListener
    public void onEvent(MediaDrm mediaDrm, byte[] bArr, int i, int i2, byte[] bArr2) {
        n_onEvent(mediaDrm, bArr, i, i2, bArr2);
    }
}
