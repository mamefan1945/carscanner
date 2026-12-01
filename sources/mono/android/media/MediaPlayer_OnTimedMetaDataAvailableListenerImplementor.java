package mono.android.media;

import android.media.MediaPlayer;
import android.media.TimedMetaData;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class MediaPlayer_OnTimedMetaDataAvailableListenerImplementor implements IGCUserPeer, MediaPlayer.OnTimedMetaDataAvailableListener {
    public static final String __md_methods = "n_onTimedMetaDataAvailable:(Landroid/media/MediaPlayer;Landroid/media/TimedMetaData;)V:GetOnTimedMetaDataAvailable_Landroid_media_MediaPlayer_Landroid_media_TimedMetaData_Handler:Android.Media.MediaPlayer+IOnTimedMetaDataAvailableListenerInvoker, Mono.Android, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null\n";
    private ArrayList refList;

    static {
        Runtime.register("Android.Media.MediaPlayer+IOnTimedMetaDataAvailableListenerImplementor, Mono.Android", MediaPlayer_OnTimedMetaDataAvailableListenerImplementor.class, __md_methods);
    }

    public MediaPlayer_OnTimedMetaDataAvailableListenerImplementor() {
        if (getClass() == MediaPlayer_OnTimedMetaDataAvailableListenerImplementor.class) {
            TypeManager.Activate("Android.Media.MediaPlayer+IOnTimedMetaDataAvailableListenerImplementor, Mono.Android", "", this, new Object[0]);
        }
    }

    private native void n_onTimedMetaDataAvailable(MediaPlayer mediaPlayer, TimedMetaData timedMetaData);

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

    @Override // android.media.MediaPlayer.OnTimedMetaDataAvailableListener
    public void onTimedMetaDataAvailable(MediaPlayer mediaPlayer, TimedMetaData timedMetaData) {
        n_onTimedMetaDataAvailable(mediaPlayer, timedMetaData);
    }
}
