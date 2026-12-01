package crc6452ffdc5b34af3a0f;

import android.os.Bundle;
import android.view.View;
import androidx.core.view.AccessibilityDelegateCompat;
import androidx.core.view.accessibility.AccessibilityNodeInfoCompat;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class MauiSwipeView_SwipeItemAccessibilityDelegate extends AccessibilityDelegateCompatWrapper implements IGCUserPeer {
    public static final String __md_methods = "n_onInitializeAccessibilityNodeInfo:(Landroid/view/View;Landroidx/core/view/accessibility/AccessibilityNodeInfoCompat;)V:GetOnInitializeAccessibilityNodeInfo_Landroid_view_View_Landroidx_core_view_accessibility_AccessibilityNodeInfoCompat_Handler\nn_performAccessibilityAction:(Landroid/view/View;ILandroid/os/Bundle;)Z:GetPerformAccessibilityAction_Landroid_view_View_ILandroid_os_Bundle_Handler\n";
    private ArrayList refList;

    static {
        Runtime.register("Microsoft.Maui.Platform.MauiSwipeView+SwipeItemAccessibilityDelegate, Microsoft.Maui", MauiSwipeView_SwipeItemAccessibilityDelegate.class, __md_methods);
    }

    public MauiSwipeView_SwipeItemAccessibilityDelegate(View.AccessibilityDelegate accessibilityDelegate) {
        super(accessibilityDelegate);
        if (getClass() == MauiSwipeView_SwipeItemAccessibilityDelegate.class) {
            TypeManager.Activate("Microsoft.Maui.Platform.MauiSwipeView+SwipeItemAccessibilityDelegate, Microsoft.Maui", "Android.Views.View+AccessibilityDelegate, Mono.Android", this, new Object[]{accessibilityDelegate});
        }
    }

    private native void n_onInitializeAccessibilityNodeInfo(View view, AccessibilityNodeInfoCompat accessibilityNodeInfoCompat);

    private native boolean n_performAccessibilityAction(View view, int i, Bundle bundle);

    @Override // crc6452ffdc5b34af3a0f.AccessibilityDelegateCompatWrapper, mono.android.IGCUserPeer
    public void monodroidAddReference(Object obj) {
        ArrayList arrayList = this.refList;
        if (arrayList == null) {
            arrayList = new ArrayList();
            this.refList = arrayList;
        }
        arrayList.add(obj);
    }

    @Override // crc6452ffdc5b34af3a0f.AccessibilityDelegateCompatWrapper, mono.android.IGCUserPeer
    public void monodroidClearReferences() {
        ArrayList arrayList = this.refList;
        if (arrayList != null) {
            arrayList.clear();
        }
    }

    @Override // crc6452ffdc5b34af3a0f.AccessibilityDelegateCompatWrapper, androidx.core.view.AccessibilityDelegateCompat
    public void onInitializeAccessibilityNodeInfo(View view, AccessibilityNodeInfoCompat accessibilityNodeInfoCompat) {
        n_onInitializeAccessibilityNodeInfo(view, accessibilityNodeInfoCompat);
    }

    @Override // crc6452ffdc5b34af3a0f.AccessibilityDelegateCompatWrapper, androidx.core.view.AccessibilityDelegateCompat
    public boolean performAccessibilityAction(View view, int i, Bundle bundle) {
        return n_performAccessibilityAction(view, i, bundle);
    }

    public MauiSwipeView_SwipeItemAccessibilityDelegate() {
        if (getClass() == MauiSwipeView_SwipeItemAccessibilityDelegate.class) {
            TypeManager.Activate("Microsoft.Maui.Platform.MauiSwipeView+SwipeItemAccessibilityDelegate, Microsoft.Maui", "", this, new Object[0]);
        }
    }

    public MauiSwipeView_SwipeItemAccessibilityDelegate(AccessibilityDelegateCompat accessibilityDelegateCompat) {
        if (getClass() == MauiSwipeView_SwipeItemAccessibilityDelegate.class) {
            TypeManager.Activate("Microsoft.Maui.Platform.MauiSwipeView+SwipeItemAccessibilityDelegate, Microsoft.Maui", "AndroidX.Core.View.AccessibilityDelegateCompat, Xamarin.AndroidX.Core", this, new Object[]{accessibilityDelegateCompat});
        }
    }
}
