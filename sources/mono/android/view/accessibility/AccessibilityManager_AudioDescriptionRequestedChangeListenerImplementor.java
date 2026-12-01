package mono.android.view.accessibility;

import android.view.accessibility.AccessibilityManager$AudioDescriptionRequestedChangeListener;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class AccessibilityManager_AudioDescriptionRequestedChangeListenerImplementor implements IGCUserPeer, AccessibilityManager$AudioDescriptionRequestedChangeListener {
    public static final String __md_methods = "n_onAudioDescriptionRequestedChanged:(Z)V:GetOnAudioDescriptionRequestedChanged_ZHandler:Android.Views.Accessibility.AccessibilityManager+IAudioDescriptionRequestedChangeListenerInvoker, Mono.Android, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null\n";
    private ArrayList refList;

    static {
        Runtime.register("Android.Views.Accessibility.AccessibilityManager+IAudioDescriptionRequestedChangeListenerImplementor, Mono.Android", AccessibilityManager_AudioDescriptionRequestedChangeListenerImplementor.class, __md_methods);
    }

    public AccessibilityManager_AudioDescriptionRequestedChangeListenerImplementor() {
        if (getClass() == AccessibilityManager_AudioDescriptionRequestedChangeListenerImplementor.class) {
            TypeManager.Activate("Android.Views.Accessibility.AccessibilityManager+IAudioDescriptionRequestedChangeListenerImplementor, Mono.Android", "", this, new Object[0]);
        }
    }

    private native void n_onAudioDescriptionRequestedChanged(boolean z);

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

    public void onAudioDescriptionRequestedChanged(boolean z) {
        n_onAudioDescriptionRequestedChanged(z);
    }
}
