package mono.android.app;

import android.app.AppOpsManager$OnOpActiveChangedListener;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class AppOpsManager_OnOpActiveChangedListenerImplementor implements IGCUserPeer, AppOpsManager$OnOpActiveChangedListener {
    public static final String __md_methods = "n_onOpActiveChanged:(Ljava/lang/String;ILjava/lang/String;Z)V:GetOnOpActiveChanged_Ljava_lang_String_ILjava_lang_String_ZHandler:Android.App.AppOpsManager+IOnOpActiveChangedListenerInvoker, Mono.Android, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null\nn_onOpActiveChanged:(Ljava/lang/String;ILjava/lang/String;Ljava/lang/String;IZII)V:GetOnOpActiveChanged2_Ljava_lang_String_ILjava_lang_String_Ljava_lang_String_IZIIHandler:Android.App.AppOpsManager+IOnOpActiveChangedListener, Mono.Android, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null\n";
    private ArrayList refList;

    static {
        Runtime.register("Android.App.AppOpsManager+IOnOpActiveChangedListenerImplementor, Mono.Android", AppOpsManager_OnOpActiveChangedListenerImplementor.class, __md_methods);
    }

    public AppOpsManager_OnOpActiveChangedListenerImplementor() {
        if (getClass() == AppOpsManager_OnOpActiveChangedListenerImplementor.class) {
            TypeManager.Activate("Android.App.AppOpsManager+IOnOpActiveChangedListenerImplementor, Mono.Android", "", this, new Object[0]);
        }
    }

    private native void n_onOpActiveChanged(String str, int i, String str2, String str3, int i2, boolean z, int i3, int i4);

    private native void n_onOpActiveChanged(String str, int i, String str2, boolean z);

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

    public void onOpActiveChanged(String str, int i, String str2, boolean z) {
        n_onOpActiveChanged(str, i, str2, z);
    }

    public void onOpActiveChanged(String str, int i, String str2, String str3, int i2, boolean z, int i3, int i4) {
        n_onOpActiveChanged(str, i, str2, str3, i2, z, i3, i4);
    }
}
