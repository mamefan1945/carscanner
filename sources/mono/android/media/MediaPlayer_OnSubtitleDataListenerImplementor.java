package mono.android.media;

import android.media.MediaPlayer;
import android.media.MediaPlayer$OnSubtitleDataListener;
import android.media.SubtitleData;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class MediaPlayer_OnSubtitleDataListenerImplementor implements IGCUserPeer, MediaPlayer$OnSubtitleDataListener {
    public static final String __md_methods = "n_onSubtitleData:(Landroid/media/MediaPlayer;Landroid/media/SubtitleData;)V:GetOnSubtitleData_Landroid_media_MediaPlayer_Landroid_media_SubtitleData_Handler:Android.Media.MediaPlayer+IOnSubtitleDataListenerInvoker, Mono.Android, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null\n";
    private ArrayList refList;

    static {
        Runtime.register("Android.Media.MediaPlayer+IOnSubtitleDataListenerImplementor, Mono.Android", MediaPlayer_OnSubtitleDataListenerImplementor.class, __md_methods);
    }

    public MediaPlayer_OnSubtitleDataListenerImplementor() {
        if (getClass() == MediaPlayer_OnSubtitleDataListenerImplementor.class) {
            TypeManager.Activate("Android.Media.MediaPlayer+IOnSubtitleDataListenerImplementor, Mono.Android", "", this, new Object[0]);
        }
    }

    private native void n_onSubtitleData(MediaPlayer mediaPlayer, SubtitleData subtitleData);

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

    public void onSubtitleData(MediaPlayer mediaPlayer, SubtitleData subtitleData) {
        n_onSubtitleData(mediaPlayer, subtitleData);
    }
}
