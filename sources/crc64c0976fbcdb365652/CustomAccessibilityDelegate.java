package crc64c0976fbcdb365652;

import android.view.View;
import android.view.accessibility.AccessibilityEvent;
import androidx.core.view.AccessibilityDelegateCompat;
import androidx.core.view.accessibility.AccessibilityNodeProviderCompat;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class CustomAccessibilityDelegate extends AccessibilityDelegateCompat implements IGCUserPeer {
    public static final String __md_methods = "n_getAccessibilityNodeProvider:(Landroid/view/View;)Landroidx/core/view/accessibility/AccessibilityNodeProviderCompat;:GetGetAccessibilityNodeProvider_Landroid_view_View_Handler\nn_dispatchPopulateAccessibilityEvent:(Landroid/view/View;Landroid/view/accessibility/AccessibilityEvent;)Z:GetDispatchPopulateAccessibilityEvent_Landroid_view_View_Landroid_view_accessibility_AccessibilityEvent_Handler\n";
    private ArrayList refList;

    static {
        Runtime.register("Syncfusion.Maui.Toolkit.Graphics.Internals.CustomAccessibilityDelegate, Syncfusion.Maui.Toolkit", CustomAccessibilityDelegate.class, __md_methods);
    }

    public CustomAccessibilityDelegate(View.AccessibilityDelegate accessibilityDelegate) {
        super(accessibilityDelegate);
        if (getClass() == CustomAccessibilityDelegate.class) {
            TypeManager.Activate("Syncfusion.Maui.Toolkit.Graphics.Internals.CustomAccessibilityDelegate, Syncfusion.Maui.Toolkit", "Android.Views.View+AccessibilityDelegate, Mono.Android", this, new Object[]{accessibilityDelegate});
        }
    }

    private native boolean n_dispatchPopulateAccessibilityEvent(View view, AccessibilityEvent accessibilityEvent);

    private native AccessibilityNodeProviderCompat n_getAccessibilityNodeProvider(View view);

    @Override // androidx.core.view.AccessibilityDelegateCompat
    public boolean dispatchPopulateAccessibilityEvent(View view, AccessibilityEvent accessibilityEvent) {
        return n_dispatchPopulateAccessibilityEvent(view, accessibilityEvent);
    }

    @Override // androidx.core.view.AccessibilityDelegateCompat
    public AccessibilityNodeProviderCompat getAccessibilityNodeProvider(View view) {
        return n_getAccessibilityNodeProvider(view);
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

    public CustomAccessibilityDelegate() {
        if (getClass() == CustomAccessibilityDelegate.class) {
            TypeManager.Activate("Syncfusion.Maui.Toolkit.Graphics.Internals.CustomAccessibilityDelegate, Syncfusion.Maui.Toolkit", "", this, new Object[0]);
        }
    }
}
