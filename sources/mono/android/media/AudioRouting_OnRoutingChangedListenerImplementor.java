package mono.android.media;

import android.media.AudioRouting;
import android.media.AudioRouting$OnRoutingChangedListener;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class AudioRouting_OnRoutingChangedListenerImplementor implements IGCUserPeer, AudioRouting$OnRoutingChangedListener {
    public static final String __md_methods = "n_onRoutingChanged:(Landroid/media/AudioRouting;)V:GetOnRoutingChanged_Landroid_media_AudioRouting_Handler:Android.Media.IAudioRoutingOnRoutingChangedListenerInvoker, Mono.Android, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null\n";
    private ArrayList refList;

    static {
        Runtime.register("Android.Media.IAudioRoutingOnRoutingChangedListenerImplementor, Mono.Android", AudioRouting_OnRoutingChangedListenerImplementor.class, __md_methods);
    }

    public AudioRouting_OnRoutingChangedListenerImplementor() {
        if (getClass() == AudioRouting_OnRoutingChangedListenerImplementor.class) {
            TypeManager.Activate("Android.Media.IAudioRoutingOnRoutingChangedListenerImplementor, Mono.Android", "", this, new Object[0]);
        }
    }

    private native void n_onRoutingChanged(AudioRouting audioRouting);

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

    public void onRoutingChanged(AudioRouting audioRouting) {
        n_onRoutingChanged(audioRouting);
    }
}
