package mono.android.media.midi;

import android.media.midi.MidiDevice;
import android.media.midi.MidiManager;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class MidiManager_OnDeviceOpenedListenerImplementor implements IGCUserPeer, MidiManager.OnDeviceOpenedListener {
    public static final String __md_methods = "n_onDeviceOpened:(Landroid/media/midi/MidiDevice;)V:GetOnDeviceOpened_Landroid_media_midi_MidiDevice_Handler:Android.Media.Midi.MidiManager+IOnDeviceOpenedListenerInvoker, Mono.Android, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null\n";
    private ArrayList refList;

    static {
        Runtime.register("Android.Media.Midi.MidiManager+IOnDeviceOpenedListenerImplementor, Mono.Android", MidiManager_OnDeviceOpenedListenerImplementor.class, __md_methods);
    }

    public MidiManager_OnDeviceOpenedListenerImplementor() {
        if (getClass() == MidiManager_OnDeviceOpenedListenerImplementor.class) {
            TypeManager.Activate("Android.Media.Midi.MidiManager+IOnDeviceOpenedListenerImplementor, Mono.Android", "", this, new Object[0]);
        }
    }

    private native void n_onDeviceOpened(MidiDevice midiDevice);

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

    @Override // android.media.midi.MidiManager.OnDeviceOpenedListener
    public void onDeviceOpened(MidiDevice midiDevice) {
        n_onDeviceOpened(midiDevice);
    }
}
