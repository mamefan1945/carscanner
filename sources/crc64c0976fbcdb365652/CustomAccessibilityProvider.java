package crc64c0976fbcdb365652;

import android.os.Bundle;
import androidx.core.view.accessibility.AccessibilityNodeInfoCompat;
import androidx.core.view.accessibility.AccessibilityNodeProviderCompat;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class CustomAccessibilityProvider extends AccessibilityNodeProviderCompat implements IGCUserPeer {
    public static final String __md_methods = "n_createAccessibilityNodeInfo:(I)Landroidx/core/view/accessibility/AccessibilityNodeInfoCompat;:GetCreateAccessibilityNodeInfo_IHandler\nn_performAction:(IILandroid/os/Bundle;)Z:GetPerformAction_IILandroid_os_Bundle_Handler\n";
    private ArrayList refList;

    static {
        Runtime.register("Syncfusion.Maui.Toolkit.Graphics.Internals.CustomAccessibilityProvider, Syncfusion.Maui.Toolkit", CustomAccessibilityProvider.class, __md_methods);
    }

    public CustomAccessibilityProvider(Object obj) {
        super(obj);
        if (getClass() == CustomAccessibilityProvider.class) {
            TypeManager.Activate("Syncfusion.Maui.Toolkit.Graphics.Internals.CustomAccessibilityProvider, Syncfusion.Maui.Toolkit", "Java.Lang.Object, Mono.Android", this, new Object[]{obj});
        }
    }

    private native AccessibilityNodeInfoCompat n_createAccessibilityNodeInfo(int i);

    private native boolean n_performAction(int i, int i2, Bundle bundle);

    @Override // androidx.core.view.accessibility.AccessibilityNodeProviderCompat
    public AccessibilityNodeInfoCompat createAccessibilityNodeInfo(int i) {
        return n_createAccessibilityNodeInfo(i);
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

    @Override // androidx.core.view.accessibility.AccessibilityNodeProviderCompat
    public boolean performAction(int i, int i2, Bundle bundle) {
        return n_performAction(i, i2, bundle);
    }

    public CustomAccessibilityProvider() {
        if (getClass() == CustomAccessibilityProvider.class) {
            TypeManager.Activate("Syncfusion.Maui.Toolkit.Graphics.Internals.CustomAccessibilityProvider, Syncfusion.Maui.Toolkit", "", this, new Object[0]);
        }
    }
}
