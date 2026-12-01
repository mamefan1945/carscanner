package mono.android.media;

import android.media.MediaCodec;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class MediaCodec_OnFrameRenderedListenerImplementor implements IGCUserPeer, MediaCodec.OnFrameRenderedListener {
    public static final String __md_methods = "n_onFrameRendered:(Landroid/media/MediaCodec;JJ)V:GetOnFrameRendered_Landroid_media_MediaCodec_JJHandler:Android.Media.MediaCodec+IOnFrameRenderedListenerInvoker, Mono.Android, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null\n";
    private ArrayList refList;

    static {
        Runtime.register("Android.Media.MediaCodec+IOnFrameRenderedListenerImplementor, Mono.Android", MediaCodec_OnFrameRenderedListenerImplementor.class, __md_methods);
    }

    public MediaCodec_OnFrameRenderedListenerImplementor() {
        if (getClass() == MediaCodec_OnFrameRenderedListenerImplementor.class) {
            TypeManager.Activate("Android.Media.MediaCodec+IOnFrameRenderedListenerImplementor, Mono.Android", "", this, new Object[0]);
        }
    }

    private native void n_onFrameRendered(MediaCodec mediaCodec, long j, long j2);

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

    @Override // android.media.MediaCodec.OnFrameRenderedListener
    public void onFrameRendered(MediaCodec mediaCodec, long j, long j2) {
        n_onFrameRendered(mediaCodec, j, j2);
    }
}
