package mono.android.media;

import android.media.MediaPlayer;
import android.media.MediaPlayer$OnMediaTimeDiscontinuityListener;
import android.media.MediaTimestamp;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class MediaPlayer_OnMediaTimeDiscontinuityListenerImplementor implements IGCUserPeer, MediaPlayer$OnMediaTimeDiscontinuityListener {
    public static final String __md_methods = "n_onMediaTimeDiscontinuity:(Landroid/media/MediaPlayer;Landroid/media/MediaTimestamp;)V:GetOnMediaTimeDiscontinuity_Landroid_media_MediaPlayer_Landroid_media_MediaTimestamp_Handler:Android.Media.MediaPlayer+IOnMediaTimeDiscontinuityListenerInvoker, Mono.Android, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null\n";
    private ArrayList refList;

    static {
        Runtime.register("Android.Media.MediaPlayer+IOnMediaTimeDiscontinuityListenerImplementor, Mono.Android", MediaPlayer_OnMediaTimeDiscontinuityListenerImplementor.class, __md_methods);
    }

    public MediaPlayer_OnMediaTimeDiscontinuityListenerImplementor() {
        if (getClass() == MediaPlayer_OnMediaTimeDiscontinuityListenerImplementor.class) {
            TypeManager.Activate("Android.Media.MediaPlayer+IOnMediaTimeDiscontinuityListenerImplementor, Mono.Android", "", this, new Object[0]);
        }
    }

    private native void n_onMediaTimeDiscontinuity(MediaPlayer mediaPlayer, MediaTimestamp mediaTimestamp);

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

    public void onMediaTimeDiscontinuity(MediaPlayer mediaPlayer, MediaTimestamp mediaTimestamp) {
        n_onMediaTimeDiscontinuity(mediaPlayer, mediaTimestamp);
    }
}
