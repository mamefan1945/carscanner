package mono.android.media;

import android.media.LoudnessCodecController$OnLoudnessCodecUpdateListener;
import android.media.MediaCodec;
import android.os.Bundle;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class LoudnessCodecController_OnLoudnessCodecUpdateListenerImplementor implements IGCUserPeer, LoudnessCodecController$OnLoudnessCodecUpdateListener {
    public static final String __md_methods = "n_onLoudnessCodecUpdate:(Landroid/media/MediaCodec;Landroid/os/Bundle;)Landroid/os/Bundle;:GetOnLoudnessCodecUpdate_Landroid_media_MediaCodec_Landroid_os_Bundle_Handler:Android.Media.LoudnessCodecController+IOnLoudnessCodecUpdateListener, Mono.Android, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null\n";
    private ArrayList refList;

    static {
        Runtime.register("Android.Media.LoudnessCodecController+IOnLoudnessCodecUpdateListenerImplementor, Mono.Android", LoudnessCodecController_OnLoudnessCodecUpdateListenerImplementor.class, __md_methods);
    }

    public LoudnessCodecController_OnLoudnessCodecUpdateListenerImplementor() {
        if (getClass() == LoudnessCodecController_OnLoudnessCodecUpdateListenerImplementor.class) {
            TypeManager.Activate("Android.Media.LoudnessCodecController+IOnLoudnessCodecUpdateListenerImplementor, Mono.Android", "", this, new Object[0]);
        }
    }

    private native Bundle n_onLoudnessCodecUpdate(MediaCodec mediaCodec, Bundle bundle);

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

    public Bundle onLoudnessCodecUpdate(MediaCodec mediaCodec, Bundle bundle) {
        return n_onLoudnessCodecUpdate(mediaCodec, bundle);
    }
}
