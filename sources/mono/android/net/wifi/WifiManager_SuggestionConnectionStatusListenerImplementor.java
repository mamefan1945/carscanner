package mono.android.net.wifi;

import android.net.wifi.WifiManager$SuggestionConnectionStatusListener;
import android.net.wifi.WifiNetworkSuggestion;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class WifiManager_SuggestionConnectionStatusListenerImplementor implements IGCUserPeer, WifiManager$SuggestionConnectionStatusListener {
    public static final String __md_methods = "n_onConnectionStatus:(Landroid/net/wifi/WifiNetworkSuggestion;I)V:GetOnConnectionStatus_Landroid_net_wifi_WifiNetworkSuggestion_IHandler:Android.Net.Wifi.WifiManager+ISuggestionConnectionStatusListenerInvoker, Mono.Android, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null\n";
    private ArrayList refList;

    static {
        Runtime.register("Android.Net.Wifi.WifiManager+ISuggestionConnectionStatusListenerImplementor, Mono.Android", WifiManager_SuggestionConnectionStatusListenerImplementor.class, __md_methods);
    }

    public WifiManager_SuggestionConnectionStatusListenerImplementor() {
        if (getClass() == WifiManager_SuggestionConnectionStatusListenerImplementor.class) {
            TypeManager.Activate("Android.Net.Wifi.WifiManager+ISuggestionConnectionStatusListenerImplementor, Mono.Android", "", this, new Object[0]);
        }
    }

    private native void n_onConnectionStatus(WifiNetworkSuggestion wifiNetworkSuggestion, int i);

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

    public void onConnectionStatus(WifiNetworkSuggestion wifiNetworkSuggestion, int i) {
        n_onConnectionStatus(wifiNetworkSuggestion, i);
    }
}
