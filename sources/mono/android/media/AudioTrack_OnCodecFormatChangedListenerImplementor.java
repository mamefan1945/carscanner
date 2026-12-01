package mono.android.media;

import android.media.AudioMetadataReadMap;
import android.media.AudioTrack;
import android.media.AudioTrack$OnCodecFormatChangedListener;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class AudioTrack_OnCodecFormatChangedListenerImplementor implements IGCUserPeer, AudioTrack$OnCodecFormatChangedListener {
    public static final String __md_methods = "n_onCodecFormatChanged:(Landroid/media/AudioTrack;Landroid/media/AudioMetadataReadMap;)V:GetOnCodecFormatChanged_Landroid_media_AudioTrack_Landroid_media_AudioMetadataReadMap_Handler:Android.Media.AudioTrack+IOnCodecFormatChangedListenerInvoker, Mono.Android, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null\n";
    private ArrayList refList;

    static {
        Runtime.register("Android.Media.AudioTrack+IOnCodecFormatChangedListenerImplementor, Mono.Android", AudioTrack_OnCodecFormatChangedListenerImplementor.class, __md_methods);
    }

    public AudioTrack_OnCodecFormatChangedListenerImplementor() {
        if (getClass() == AudioTrack_OnCodecFormatChangedListenerImplementor.class) {
            TypeManager.Activate("Android.Media.AudioTrack+IOnCodecFormatChangedListenerImplementor, Mono.Android", "", this, new Object[0]);
        }
    }

    private native void n_onCodecFormatChanged(AudioTrack audioTrack, AudioMetadataReadMap audioMetadataReadMap);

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

    public void onCodecFormatChanged(AudioTrack audioTrack, AudioMetadataReadMap audioMetadataReadMap) {
        n_onCodecFormatChanged(audioTrack, audioMetadataReadMap);
    }
}
