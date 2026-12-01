package mono.android.media;

import android.media.MediaPlayer;
import android.media.TimedText;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class MediaPlayer_OnTimedTextListenerImplementor implements IGCUserPeer, MediaPlayer.OnTimedTextListener {
    public static final String __md_methods = "n_onTimedText:(Landroid/media/MediaPlayer;Landroid/media/TimedText;)V:GetOnTimedText_Landroid_media_MediaPlayer_Landroid_media_TimedText_Handler:Android.Media.MediaPlayer+IOnTimedTextListenerInvoker, Mono.Android, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null\n";
    private ArrayList refList;

    static {
        Runtime.register("Android.Media.MediaPlayer+IOnTimedTextListenerImplementor, Mono.Android", MediaPlayer_OnTimedTextListenerImplementor.class, __md_methods);
    }

    public MediaPlayer_OnTimedTextListenerImplementor() {
        if (getClass() == MediaPlayer_OnTimedTextListenerImplementor.class) {
            TypeManager.Activate("Android.Media.MediaPlayer+IOnTimedTextListenerImplementor, Mono.Android", "", this, new Object[0]);
        }
    }

    private native void n_onTimedText(MediaPlayer mediaPlayer, TimedText timedText);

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

    @Override // android.media.MediaPlayer.OnTimedTextListener
    public void onTimedText(MediaPlayer mediaPlayer, TimedText timedText) {
        n_onTimedText(mediaPlayer, timedText);
    }
}
