package mono.android.net.wifi.p2p;

import android.net.wifi.p2p.WifiP2pDevice;
import android.net.wifi.p2p.WifiP2pManager;
import android.net.wifi.p2p.nsd.WifiP2pUsdBasedServiceResponse;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class WifiP2pManager_ServiceResponseListenerImplementor implements IGCUserPeer, WifiP2pManager.ServiceResponseListener {
    public static final String __md_methods = "n_onServiceAvailable:(I[BLandroid/net/wifi/p2p/WifiP2pDevice;)V:GetOnServiceAvailable_IarrayBLandroid_net_wifi_p2p_WifiP2pDevice_Handler:Android.Net.Wifi.P2p.WifiP2pManager+IServiceResponseListenerInvoker, Mono.Android, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null\nn_onUsdBasedServiceAvailable:(Landroid/net/wifi/p2p/WifiP2pDevice;Landroid/net/wifi/p2p/nsd/WifiP2pUsdBasedServiceResponse;)V:GetOnUsdBasedServiceAvailable_Landroid_net_wifi_p2p_WifiP2pDevice_Landroid_net_wifi_p2p_nsd_WifiP2pUsdBasedServiceResponse_Handler:Android.Net.Wifi.P2p.WifiP2pManager+IServiceResponseListener, Mono.Android, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null\n";
    private ArrayList refList;

    static {
        Runtime.register("Android.Net.Wifi.P2p.WifiP2pManager+IServiceResponseListenerImplementor, Mono.Android", WifiP2pManager_ServiceResponseListenerImplementor.class, __md_methods);
    }

    public WifiP2pManager_ServiceResponseListenerImplementor() {
        if (getClass() == WifiP2pManager_ServiceResponseListenerImplementor.class) {
            TypeManager.Activate("Android.Net.Wifi.P2p.WifiP2pManager+IServiceResponseListenerImplementor, Mono.Android", "", this, new Object[0]);
        }
    }

    private native void n_onServiceAvailable(int i, byte[] bArr, WifiP2pDevice wifiP2pDevice);

    private native void n_onUsdBasedServiceAvailable(WifiP2pDevice wifiP2pDevice, WifiP2pUsdBasedServiceResponse wifiP2pUsdBasedServiceResponse);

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

    @Override // android.net.wifi.p2p.WifiP2pManager.ServiceResponseListener
    public void onServiceAvailable(int i, byte[] bArr, WifiP2pDevice wifiP2pDevice) {
        n_onServiceAvailable(i, bArr, wifiP2pDevice);
    }

    public void onUsdBasedServiceAvailable(WifiP2pDevice wifiP2pDevice, WifiP2pUsdBasedServiceResponse wifiP2pUsdBasedServiceResponse) {
        n_onUsdBasedServiceAvailable(wifiP2pDevice, wifiP2pUsdBasedServiceResponse);
    }
}
