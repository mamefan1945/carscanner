package crc6452ffdc5b34af3a0f;

import android.view.View;
import android.view.accessibility.AccessibilityNodeInfo;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class MauiPageControl_IndicatorAccessibilityDelegate extends View.AccessibilityDelegate implements IGCUserPeer {
    public static final String __md_methods = "n_onInitializeAccessibilityNodeInfo:(Landroid/view/View;Landroid/view/accessibility/AccessibilityNodeInfo;)V:GetOnInitializeAccessibilityNodeInfo_Landroid_view_View_Landroid_view_accessibility_AccessibilityNodeInfo_Handler\n";
    private ArrayList refList;

    static {
        Runtime.register("Microsoft.Maui.Platform.MauiPageControl+IndicatorAccessibilityDelegate, Microsoft.Maui", MauiPageControl_IndicatorAccessibilityDelegate.class, __md_methods);
    }

    public MauiPageControl_IndicatorAccessibilityDelegate() {
        if (getClass() == MauiPageControl_IndicatorAccessibilityDelegate.class) {
            TypeManager.Activate("Microsoft.Maui.Platform.MauiPageControl+IndicatorAccessibilityDelegate, Microsoft.Maui", "", this, new Object[0]);
        }
    }

    private native void n_onInitializeAccessibilityNodeInfo(View view, AccessibilityNodeInfo accessibilityNodeInfo);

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

    @Override // android.view.View.AccessibilityDelegate
    public void onInitializeAccessibilityNodeInfo(View view, AccessibilityNodeInfo accessibilityNodeInfo) {
        n_onInitializeAccessibilityNodeInfo(view, accessibilityNodeInfo);
    }
}
