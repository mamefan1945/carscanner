package mono.android.speech;

import android.speech.ModelDownloadListener;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class ModelDownloadListenerImplementor implements IGCUserPeer, ModelDownloadListener {
    public static final String __md_methods = "n_onError:(I)V:GetOnError_IHandler:Android.Speech.IModelDownloadListenerInvoker, Mono.Android, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null\nn_onProgress:(I)V:GetOnProgress_IHandler:Android.Speech.IModelDownloadListenerInvoker, Mono.Android, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null\nn_onScheduled:()V:GetOnScheduledHandler:Android.Speech.IModelDownloadListenerInvoker, Mono.Android, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null\nn_onSuccess:()V:GetOnSuccessHandler:Android.Speech.IModelDownloadListenerInvoker, Mono.Android, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null\n";
    private ArrayList refList;

    static {
        Runtime.register("Android.Speech.IModelDownloadListenerImplementor, Mono.Android", ModelDownloadListenerImplementor.class, __md_methods);
    }

    public ModelDownloadListenerImplementor() {
        if (getClass() == ModelDownloadListenerImplementor.class) {
            TypeManager.Activate("Android.Speech.IModelDownloadListenerImplementor, Mono.Android", "", this, new Object[0]);
        }
    }

    private native void n_onError(int i);

    private native void n_onProgress(int i);

    private native void n_onScheduled();

    private native void n_onSuccess();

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

    public void onError(int i) {
        n_onError(i);
    }

    public void onProgress(int i) {
        n_onProgress(i);
    }

    public void onScheduled() {
        n_onScheduled();
    }

    public void onSuccess() {
        n_onSuccess();
    }
}
