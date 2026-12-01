package mono.android.media;

import android.media.MediaScannerConnection;
import android.net.Uri;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class MediaScannerConnection_OnScanCompletedListenerImplementor implements IGCUserPeer, MediaScannerConnection.OnScanCompletedListener {
    public static final String __md_methods = "n_onScanCompleted:(Ljava/lang/String;Landroid/net/Uri;)V:GetOnScanCompleted_Ljava_lang_String_Landroid_net_Uri_Handler:Android.Media.MediaScannerConnection+IOnScanCompletedListenerInvoker, Mono.Android, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null\n";
    private ArrayList refList;

    static {
        Runtime.register("Android.Media.MediaScannerConnection+IOnScanCompletedListenerImplementor, Mono.Android", MediaScannerConnection_OnScanCompletedListenerImplementor.class, __md_methods);
    }

    public MediaScannerConnection_OnScanCompletedListenerImplementor() {
        if (getClass() == MediaScannerConnection_OnScanCompletedListenerImplementor.class) {
            TypeManager.Activate("Android.Media.MediaScannerConnection+IOnScanCompletedListenerImplementor, Mono.Android", "", this, new Object[0]);
        }
    }

    private native void n_onScanCompleted(String str, Uri uri);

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

    @Override // android.media.MediaScannerConnection.OnScanCompletedListener
    public void onScanCompleted(String str, Uri uri) {
        n_onScanCompleted(str, uri);
    }
}
