package mono.android.media;

import android.media.MediaCodec;
import android.media.MediaCodec$OnFirstTunnelFrameReadyListener;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class MediaCodec_OnFirstTunnelFrameReadyListenerImplementor implements IGCUserPeer, MediaCodec$OnFirstTunnelFrameReadyListener {
    public static final String __md_methods = "n_onFirstTunnelFrameReady:(Landroid/media/MediaCodec;)V:GetOnFirstTunnelFrameReady_Landroid_media_MediaCodec_Handler:Android.Media.MediaCodec+IOnFirstTunnelFrameReadyListenerInvoker, Mono.Android, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null\n";
    private ArrayList refList;

    static {
        Runtime.register("Android.Media.MediaCodec+IOnFirstTunnelFrameReadyListenerImplementor, Mono.Android", MediaCodec_OnFirstTunnelFrameReadyListenerImplementor.class, __md_methods);
    }

    public MediaCodec_OnFirstTunnelFrameReadyListenerImplementor() {
        if (getClass() == MediaCodec_OnFirstTunnelFrameReadyListenerImplementor.class) {
            TypeManager.Activate("Android.Media.MediaCodec+IOnFirstTunnelFrameReadyListenerImplementor, Mono.Android", "", this, new Object[0]);
        }
    }

    private native void n_onFirstTunnelFrameReady(MediaCodec mediaCodec);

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

    public void onFirstTunnelFrameReady(MediaCodec mediaCodec) {
        n_onFirstTunnelFrameReady(mediaCodec);
    }
}
