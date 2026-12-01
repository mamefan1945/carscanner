package crc640d7c6d57b8a5f296;

import android.bluetooth.le.ScanCallback;
import android.bluetooth.le.ScanResult;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class Adapter_Api21BleScanCallback extends ScanCallback implements IGCUserPeer {
    public static final String __md_methods = "n_onScanFailed:(I)V:GetOnScanFailed_IHandler\nn_onScanResult:(ILandroid/bluetooth/le/ScanResult;)V:GetOnScanResult_ILandroid_bluetooth_le_ScanResult_Handler\n";
    private ArrayList refList;

    static {
        Runtime.register("Plugin.BLE.Android.Adapter+Api21BleScanCallback, Plugin.BLE", Adapter_Api21BleScanCallback.class, __md_methods);
    }

    public Adapter_Api21BleScanCallback() {
        if (getClass() == Adapter_Api21BleScanCallback.class) {
            TypeManager.Activate("Plugin.BLE.Android.Adapter+Api21BleScanCallback, Plugin.BLE", "", this, new Object[0]);
        }
    }

    private native void n_onScanFailed(int i);

    private native void n_onScanResult(int i, ScanResult scanResult);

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

    @Override // android.bluetooth.le.ScanCallback
    public void onScanFailed(int i) {
        n_onScanFailed(i);
    }

    @Override // android.bluetooth.le.ScanCallback
    public void onScanResult(int i, ScanResult scanResult) {
        n_onScanResult(i, scanResult);
    }
}
