package mono.android.media;

import android.media.MediaSync;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class MediaSync_OnErrorListenerImplementor implements IGCUserPeer, MediaSync.OnErrorListener {
    public static final String __md_methods = "n_onError:(Landroid/media/MediaSync;II)V:GetOnError_Landroid_media_MediaSync_IIHandler:Android.Media.MediaSync+IOnErrorListenerInvoker, Mono.Android, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null\n";
    private ArrayList refList;

    static {
        Runtime.register("Android.Media.MediaSync+IOnErrorListenerImplementor, Mono.Android", MediaSync_OnErrorListenerImplementor.class, __md_methods);
    }

    public MediaSync_OnErrorListenerImplementor() {
        if (getClass() == MediaSync_OnErrorListenerImplementor.class) {
            TypeManager.Activate("Android.Media.MediaSync+IOnErrorListenerImplementor, Mono.Android", "", this, new Object[0]);
        }
    }

    private native void n_onError(MediaSync mediaSync, int i, int i2);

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

    @Override // android.media.MediaSync.OnErrorListener
    public void onError(MediaSync mediaSync, int i, int i2) {
        n_onError(mediaSync, i, i2);
    }
}
