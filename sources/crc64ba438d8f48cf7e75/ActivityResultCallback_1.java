package crc64ba438d8f48cf7e75;

import androidx.activity.result.ActivityResultCallback;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class ActivityResultCallback_1 implements IGCUserPeer, ActivityResultCallback {
    public static final String __md_methods = "n_onActivityResult:(Ljava/lang/Object;)V:GetOnActivityResult_Ljava_lang_Object_Handler:AndroidX.Activity.Result.IActivityResultCallbackInvoker, Xamarin.AndroidX.Activity\n";
    private ArrayList refList;

    static {
        Runtime.register("Microsoft.Maui.ApplicationModel.ActivityResultCallback`1, Microsoft.Maui.Essentials", ActivityResultCallback_1.class, __md_methods);
    }

    public ActivityResultCallback_1() {
        if (getClass() == ActivityResultCallback_1.class) {
            TypeManager.Activate("Microsoft.Maui.ApplicationModel.ActivityResultCallback`1, Microsoft.Maui.Essentials", "", this, new Object[0]);
        }
    }

    private native void n_onActivityResult(Object obj);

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

    @Override // androidx.activity.result.ActivityResultCallback
    public void onActivityResult(Object obj) {
        n_onActivityResult(obj);
    }
}
