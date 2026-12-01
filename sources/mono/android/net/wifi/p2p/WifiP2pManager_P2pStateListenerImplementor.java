package mono.android.net.wifi.p2p;

import android.net.wifi.p2p.WifiP2pManager$P2pStateListener;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class WifiP2pManager_P2pStateListenerImplementor implements IGCUserPeer, WifiP2pManager$P2pStateListener {
    public static final String __md_methods = "n_onP2pStateAvailable:(I)V:GetOnP2pStateAvailable_IHandler:Android.Net.Wifi.P2p.WifiP2pManager+IP2pStateListenerInvoker, Mono.Android, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null\n";
    private ArrayList refList;

    static {
        Runtime.register("Android.Net.Wifi.P2p.WifiP2pManager+IP2pStateListenerImplementor, Mono.Android", WifiP2pManager_P2pStateListenerImplementor.class, __md_methods);
    }

    public WifiP2pManager_P2pStateListenerImplementor() {
        if (getClass() == WifiP2pManager_P2pStateListenerImplementor.class) {
            TypeManager.Activate("Android.Net.Wifi.P2p.WifiP2pManager+IP2pStateListenerImplementor, Mono.Android", "", this, new Object[0]);
        }
    }

    private native void n_onP2pStateAvailable(int i);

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

    public void onP2pStateAvailable(int i) {
        n_onP2pStateAvailable(i);
    }
}
