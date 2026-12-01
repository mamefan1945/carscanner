package mono.android.media;

import android.media.MediaRecorder;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class MediaRecorder_OnErrorListenerImplementor implements IGCUserPeer, MediaRecorder.OnErrorListener {
    public static final String __md_methods = "n_onError:(Landroid/media/MediaRecorder;II)V:GetOnError_Landroid_media_MediaRecorder_IIHandler:Android.Media.MediaRecorder+IOnErrorListenerInvoker, Mono.Android, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null\n";
    private ArrayList refList;

    static {
        Runtime.register("Android.Media.MediaRecorder+IOnErrorListenerImplementor, Mono.Android", MediaRecorder_OnErrorListenerImplementor.class, __md_methods);
    }

    public MediaRecorder_OnErrorListenerImplementor() {
        if (getClass() == MediaRecorder_OnErrorListenerImplementor.class) {
            TypeManager.Activate("Android.Media.MediaRecorder+IOnErrorListenerImplementor, Mono.Android", "", this, new Object[0]);
        }
    }

    private native void n_onError(MediaRecorder mediaRecorder, int i, int i2);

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

    @Override // android.media.MediaRecorder.OnErrorListener
    public void onError(MediaRecorder mediaRecorder, int i, int i2) {
        n_onError(mediaRecorder, i, i2);
    }
}
