package mono.android.app.admin;

import android.app.admin.DevicePolicyManager$OnClearApplicationUserDataListener;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class DevicePolicyManager_OnClearApplicationUserDataListenerImplementor implements IGCUserPeer, DevicePolicyManager$OnClearApplicationUserDataListener {
    public static final String __md_methods = "n_onApplicationUserDataCleared:(Ljava/lang/String;Z)V:GetOnApplicationUserDataCleared_Ljava_lang_String_ZHandler:Android.App.Admin.DevicePolicyManager+IOnClearApplicationUserDataListenerInvoker, Mono.Android, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null\n";
    private ArrayList refList;

    static {
        Runtime.register("Android.App.Admin.DevicePolicyManager+IOnClearApplicationUserDataListenerImplementor, Mono.Android", DevicePolicyManager_OnClearApplicationUserDataListenerImplementor.class, __md_methods);
    }

    public DevicePolicyManager_OnClearApplicationUserDataListenerImplementor() {
        if (getClass() == DevicePolicyManager_OnClearApplicationUserDataListenerImplementor.class) {
            TypeManager.Activate("Android.App.Admin.DevicePolicyManager+IOnClearApplicationUserDataListenerImplementor, Mono.Android", "", this, new Object[0]);
        }
    }

    private native void n_onApplicationUserDataCleared(String str, boolean z);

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

    public void onApplicationUserDataCleared(String str, boolean z) {
        n_onApplicationUserDataCleared(str, z);
    }
}
