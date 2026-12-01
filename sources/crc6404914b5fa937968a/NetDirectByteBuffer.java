package crc6404914b5fa937968a;

import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class NetDirectByteBuffer implements IGCUserPeer {
    public static final String __md_methods = "";
    private ArrayList refList;

    static {
        Runtime.register("UsbSerialForAndroid.Net.Helper.NetDirectByteBuffer, UsbSerialForAndroid.Net", NetDirectByteBuffer.class, "");
    }

    public NetDirectByteBuffer(byte[] bArr, int i, int i2) {
        if (getClass() == NetDirectByteBuffer.class) {
            TypeManager.Activate("UsbSerialForAndroid.Net.Helper.NetDirectByteBuffer, UsbSerialForAndroid.Net", "System.Byte[], System.Private.CoreLib:System.Int32, System.Private.CoreLib:System.Int32, System.Private.CoreLib", this, new Object[]{bArr, Integer.valueOf(i), Integer.valueOf(i2)});
        }
    }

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

    public NetDirectByteBuffer() {
        if (getClass() == NetDirectByteBuffer.class) {
            TypeManager.Activate("UsbSerialForAndroid.Net.Helper.NetDirectByteBuffer, UsbSerialForAndroid.Net", "", this, new Object[0]);
        }
    }

    public NetDirectByteBuffer(int i) {
        if (getClass() == NetDirectByteBuffer.class) {
            TypeManager.Activate("UsbSerialForAndroid.Net.Helper.NetDirectByteBuffer, UsbSerialForAndroid.Net", "System.Int32, System.Private.CoreLib", this, new Object[]{Integer.valueOf(i)});
        }
    }
}
