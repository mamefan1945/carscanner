package crc6433eabb2f1deddbd5;

import com.google.android.play.core.tasks.OnCompleteListener;
import com.google.android.play.core.tasks.Task;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class StoreReviewImplementation implements IGCUserPeer, OnCompleteListener {
    public static final String __md_methods = "n_onComplete:(Lcom/google/android/play/core/tasks/Task;)V:GetOnComplete_Lcom_google_android_play_core_tasks_Task_Handler:Xamarin.Google.Android.Play.Core.Tasks.IOnCompleteListenerInvoker, Xamarin.Google.Android.Play.Core\n";
    private ArrayList refList;

    static {
        Runtime.register("Plugin.StoreReview.StoreReviewImplementation, Plugin.StoreReview", StoreReviewImplementation.class, __md_methods);
    }

    public StoreReviewImplementation() {
        if (getClass() == StoreReviewImplementation.class) {
            TypeManager.Activate("Plugin.StoreReview.StoreReviewImplementation, Plugin.StoreReview", "", this, new Object[0]);
        }
    }

    private native void n_onComplete(Task task);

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

    @Override // com.google.android.play.core.tasks.OnCompleteListener
    public void onComplete(Task task) {
        n_onComplete(task);
    }
}
