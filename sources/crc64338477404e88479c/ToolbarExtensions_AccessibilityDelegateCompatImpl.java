package crc64338477404e88479c;

import android.view.View;
import androidx.core.view.AccessibilityDelegateCompat;
import androidx.core.view.accessibility.AccessibilityNodeInfoCompat;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class ToolbarExtensions_AccessibilityDelegateCompatImpl extends AccessibilityDelegateCompat implements IGCUserPeer {
    public static final String __md_methods = "n_onInitializeAccessibilityNodeInfo:(Landroid/view/View;Landroidx/core/view/accessibility/AccessibilityNodeInfoCompat;)V:GetOnInitializeAccessibilityNodeInfo_Landroid_view_View_Landroidx_core_view_accessibility_AccessibilityNodeInfoCompat_Handler\n";
    private ArrayList refList;

    static {
        Runtime.register("Microsoft.Maui.Controls.Platform.ToolbarExtensions+AccessibilityDelegateCompatImpl, Microsoft.Maui.Controls", ToolbarExtensions_AccessibilityDelegateCompatImpl.class, "n_onInitializeAccessibilityNodeInfo:(Landroid/view/View;Landroidx/core/view/accessibility/AccessibilityNodeInfoCompat;)V:GetOnInitializeAccessibilityNodeInfo_Landroid_view_View_Landroidx_core_view_accessibility_AccessibilityNodeInfoCompat_Handler\n");
    }

    public ToolbarExtensions_AccessibilityDelegateCompatImpl(String str, String str2) {
        if (getClass() == ToolbarExtensions_AccessibilityDelegateCompatImpl.class) {
            TypeManager.Activate("Microsoft.Maui.Controls.Platform.ToolbarExtensions+AccessibilityDelegateCompatImpl, Microsoft.Maui.Controls", "System.String, System.Private.CoreLib:System.String, System.Private.CoreLib", this, new Object[]{str, str2});
        }
    }

    private native void n_onInitializeAccessibilityNodeInfo(View view, AccessibilityNodeInfoCompat accessibilityNodeInfoCompat);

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

    @Override // androidx.core.view.AccessibilityDelegateCompat
    public void onInitializeAccessibilityNodeInfo(View view, AccessibilityNodeInfoCompat accessibilityNodeInfoCompat) {
        n_onInitializeAccessibilityNodeInfo(view, accessibilityNodeInfoCompat);
    }

    public ToolbarExtensions_AccessibilityDelegateCompatImpl(View.AccessibilityDelegate accessibilityDelegate) {
        super(accessibilityDelegate);
        if (getClass() == ToolbarExtensions_AccessibilityDelegateCompatImpl.class) {
            TypeManager.Activate("Microsoft.Maui.Controls.Platform.ToolbarExtensions+AccessibilityDelegateCompatImpl, Microsoft.Maui.Controls", "Android.Views.View+AccessibilityDelegate, Mono.Android", this, new Object[]{accessibilityDelegate});
        }
    }

    public ToolbarExtensions_AccessibilityDelegateCompatImpl() {
        if (getClass() == ToolbarExtensions_AccessibilityDelegateCompatImpl.class) {
            TypeManager.Activate("Microsoft.Maui.Controls.Platform.ToolbarExtensions+AccessibilityDelegateCompatImpl, Microsoft.Maui.Controls", "", this, new Object[0]);
        }
    }
}
