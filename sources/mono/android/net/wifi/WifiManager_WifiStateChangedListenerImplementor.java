package mono.android.net.wifi;

import android.net.wifi.WifiManager$WifiStateChangedListener;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class WifiManager_WifiStateChangedListenerImplementor implements IGCUserPeer, WifiManager$WifiStateChangedListener {
    public static final String __md_methods = "n_onWifiStateChanged:()V:GetOnWifiStateChangedHandler:Android.Net.Wifi.WifiManager+IWifiStateChangedListenerInvoker, Mono.Android, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null\n";
    private ArrayList refList;

    static {
        Runtime.register("Android.Net.Wifi.WifiManager+IWifiStateChangedListenerImplementor, Mono.Android", WifiManager_WifiStateChangedListenerImplementor.class, __md_methods);
    }

    public WifiManager_WifiStateChangedListenerImplementor() {
        if (getClass() == WifiManager_WifiStateChangedListenerImplementor.class) {
            TypeManager.Activate("Android.Net.Wifi.WifiManager+IWifiStateChangedListenerImplementor, Mono.Android", "", this, new Object[0]);
        }
    }

    private native void n_onWifiStateChanged();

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

    public void onWifiStateChanged() {
        n_onWifiStateChanged();
    }
}
