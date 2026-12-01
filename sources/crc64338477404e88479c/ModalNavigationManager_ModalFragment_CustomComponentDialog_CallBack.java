package crc64338477404e88479c;

import androidx.activity.OnBackPressedCallback;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class ModalNavigationManager_ModalFragment_CustomComponentDialog_CallBack extends OnBackPressedCallback implements IGCUserPeer {
    public static final String __md_methods = "n_handleOnBackPressed:()V:GetHandleOnBackPressedHandler\n";
    private ArrayList refList;

    static {
        Runtime.register("Microsoft.Maui.Controls.Platform.ModalNavigationManager+ModalFragment+CustomComponentDialog+CallBack, Microsoft.Maui.Controls", ModalNavigationManager_ModalFragment_CustomComponentDialog_CallBack.class, "n_handleOnBackPressed:()V:GetHandleOnBackPressedHandler\n");
    }

    public ModalNavigationManager_ModalFragment_CustomComponentDialog_CallBack(boolean z) {
        super(z);
        if (getClass() == ModalNavigationManager_ModalFragment_CustomComponentDialog_CallBack.class) {
            TypeManager.Activate("Microsoft.Maui.Controls.Platform.ModalNavigationManager+ModalFragment+CustomComponentDialog+CallBack, Microsoft.Maui.Controls", "System.Boolean, System.Private.CoreLib", this, new Object[]{Boolean.valueOf(z)});
        }
    }

    private native void n_handleOnBackPressed();

    @Override // androidx.activity.OnBackPressedCallback
    public void handleOnBackPressed() {
        n_handleOnBackPressed();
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
}
