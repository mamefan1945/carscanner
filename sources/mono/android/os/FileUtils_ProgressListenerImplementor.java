package mono.android.os;

import android.os.FileUtils$ProgressListener;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class FileUtils_ProgressListenerImplementor implements IGCUserPeer, FileUtils$ProgressListener {
    public static final String __md_methods = "n_onProgress:(J)V:GetOnProgress_JHandler:Android.OS.FileUtils+IProgressListenerInvoker, Mono.Android, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null\n";
    private ArrayList refList;

    static {
        Runtime.register("Android.OS.FileUtils+IProgressListenerImplementor, Mono.Android", FileUtils_ProgressListenerImplementor.class, __md_methods);
    }

    public FileUtils_ProgressListenerImplementor() {
        if (getClass() == FileUtils_ProgressListenerImplementor.class) {
            TypeManager.Activate("Android.OS.FileUtils+IProgressListenerImplementor, Mono.Android", "", this, new Object[0]);
        }
    }

    private native void n_onProgress(long j);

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

    public void onProgress(long j) {
        n_onProgress(j);
    }
}
