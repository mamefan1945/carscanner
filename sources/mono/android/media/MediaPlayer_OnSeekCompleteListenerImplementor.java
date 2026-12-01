package mono.android.media;

import android.media.MediaPlayer;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class MediaPlayer_OnSeekCompleteListenerImplementor implements IGCUserPeer, MediaPlayer.OnSeekCompleteListener {
    public static final String __md_methods = "n_onSeekComplete:(Landroid/media/MediaPlayer;)V:GetOnSeekComplete_Landroid_media_MediaPlayer_Handler:Android.Media.MediaPlayer+IOnSeekCompleteListenerInvoker, Mono.Android, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null\n";
    private ArrayList refList;

    static {
        Runtime.register("Android.Media.MediaPlayer+IOnSeekCompleteListenerImplementor, Mono.Android", MediaPlayer_OnSeekCompleteListenerImplementor.class, __md_methods);
    }

    public MediaPlayer_OnSeekCompleteListenerImplementor() {
        if (getClass() == MediaPlayer_OnSeekCompleteListenerImplementor.class) {
            TypeManager.Activate("Android.Media.MediaPlayer+IOnSeekCompleteListenerImplementor, Mono.Android", "", this, new Object[0]);
        }
    }

    private native void n_onSeekComplete(MediaPlayer mediaPlayer);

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

    @Override // android.media.MediaPlayer.OnSeekCompleteListener
    public void onSeekComplete(MediaPlayer mediaPlayer) {
        n_onSeekComplete(mediaPlayer);
    }
}
