package mono.android.media;

import android.media.AudioDeviceInfo;
import android.media.AudioManager$OnCommunicationDeviceChangedListener;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class AudioManager_OnCommunicationDeviceChangedListenerImplementor implements IGCUserPeer, AudioManager$OnCommunicationDeviceChangedListener {
    public static final String __md_methods = "n_onCommunicationDeviceChanged:(Landroid/media/AudioDeviceInfo;)V:GetOnCommunicationDeviceChanged_Landroid_media_AudioDeviceInfo_Handler:Android.Media.AudioManager+IOnCommunicationDeviceChangedListenerInvoker, Mono.Android, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null\n";
    private ArrayList refList;

    static {
        Runtime.register("Android.Media.AudioManager+IOnCommunicationDeviceChangedListenerImplementor, Mono.Android", AudioManager_OnCommunicationDeviceChangedListenerImplementor.class, __md_methods);
    }

    public AudioManager_OnCommunicationDeviceChangedListenerImplementor() {
        if (getClass() == AudioManager_OnCommunicationDeviceChangedListenerImplementor.class) {
            TypeManager.Activate("Android.Media.AudioManager+IOnCommunicationDeviceChangedListenerImplementor, Mono.Android", "", this, new Object[0]);
        }
    }

    private native void n_onCommunicationDeviceChanged(AudioDeviceInfo audioDeviceInfo);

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

    public void onCommunicationDeviceChanged(AudioDeviceInfo audioDeviceInfo) {
        n_onCommunicationDeviceChanged(audioDeviceInfo);
    }
}
