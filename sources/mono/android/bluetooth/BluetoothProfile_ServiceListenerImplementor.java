package mono.android.bluetooth;

import android.bluetooth.BluetoothProfile;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class BluetoothProfile_ServiceListenerImplementor implements IGCUserPeer, BluetoothProfile.ServiceListener {
    public static final String __md_methods = "n_onServiceConnected:(ILandroid/bluetooth/BluetoothProfile;)V:GetOnServiceConnected_ILandroid_bluetooth_BluetoothProfile_Handler:Android.Bluetooth.IBluetoothProfileServiceListenerInvoker, Mono.Android, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null\nn_onServiceDisconnected:(I)V:GetOnServiceDisconnected_IHandler:Android.Bluetooth.IBluetoothProfileServiceListenerInvoker, Mono.Android, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null\n";
    private ArrayList refList;

    static {
        Runtime.register("Android.Bluetooth.IBluetoothProfileServiceListenerImplementor, Mono.Android", BluetoothProfile_ServiceListenerImplementor.class, __md_methods);
    }

    public BluetoothProfile_ServiceListenerImplementor() {
        if (getClass() == BluetoothProfile_ServiceListenerImplementor.class) {
            TypeManager.Activate("Android.Bluetooth.IBluetoothProfileServiceListenerImplementor, Mono.Android", "", this, new Object[0]);
        }
    }

    private native void n_onServiceConnected(int i, BluetoothProfile bluetoothProfile);

    private native void n_onServiceDisconnected(int i);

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

    @Override // android.bluetooth.BluetoothProfile.ServiceListener
    public void onServiceConnected(int i, BluetoothProfile bluetoothProfile) {
        n_onServiceConnected(i, bluetoothProfile);
    }

    @Override // android.bluetooth.BluetoothProfile.ServiceListener
    public void onServiceDisconnected(int i) {
        n_onServiceDisconnected(i);
    }
}
