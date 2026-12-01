package mono.android.net.wifi.p2p;

import android.net.wifi.p2p.WifiP2pDevice;
import android.net.wifi.p2p.WifiP2pManager$DeviceInfoListener;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class WifiP2pManager_DeviceInfoListenerImplementor implements IGCUserPeer, WifiP2pManager$DeviceInfoListener {
    public static final String __md_methods = "n_onDeviceInfoAvailable:(Landroid/net/wifi/p2p/WifiP2pDevice;)V:GetOnDeviceInfoAvailable_Landroid_net_wifi_p2p_WifiP2pDevice_Handler:Android.Net.Wifi.P2p.WifiP2pManager+IDeviceInfoListenerInvoker, Mono.Android, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null\n";
    private ArrayList refList;

    static {
        Runtime.register("Android.Net.Wifi.P2p.WifiP2pManager+IDeviceInfoListenerImplementor, Mono.Android", WifiP2pManager_DeviceInfoListenerImplementor.class, __md_methods);
    }

    public WifiP2pManager_DeviceInfoListenerImplementor() {
        if (getClass() == WifiP2pManager_DeviceInfoListenerImplementor.class) {
            TypeManager.Activate("Android.Net.Wifi.P2p.WifiP2pManager+IDeviceInfoListenerImplementor, Mono.Android", "", this, new Object[0]);
        }
    }

    private native void n_onDeviceInfoAvailable(WifiP2pDevice wifiP2pDevice);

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

    public void onDeviceInfoAvailable(WifiP2pDevice wifiP2pDevice) {
        n_onDeviceInfoAvailable(wifiP2pDevice);
    }
}
