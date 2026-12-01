package mono.android.os;

import android.os.ParcelFileDescriptor;
import java.io.IOException;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class ParcelFileDescriptor_OnCloseListenerImplementor implements IGCUserPeer, ParcelFileDescriptor.OnCloseListener {
    public static final String __md_methods = "n_onClose:(Ljava/io/IOException;)V:GetOnClose_Ljava_io_IOException_Handler:Android.OS.ParcelFileDescriptor+IOnCloseListenerInvoker, Mono.Android, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null\n";
    private ArrayList refList;

    static {
        Runtime.register("Android.OS.ParcelFileDescriptor+IOnCloseListenerImplementor, Mono.Android", ParcelFileDescriptor_OnCloseListenerImplementor.class, __md_methods);
    }

    public ParcelFileDescriptor_OnCloseListenerImplementor() {
        if (getClass() == ParcelFileDescriptor_OnCloseListenerImplementor.class) {
            TypeManager.Activate("Android.OS.ParcelFileDescriptor+IOnCloseListenerImplementor, Mono.Android", "", this, new Object[0]);
        }
    }

    private native void n_onClose(IOException iOException);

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

    @Override // android.os.ParcelFileDescriptor.OnCloseListener
    public void onClose(IOException iOException) {
        n_onClose(iOException);
    }
}
