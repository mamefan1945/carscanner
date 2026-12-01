package androidx.core.view.accessibility;

import android.view.accessibility.AccessibilityNodeInfo;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class b {
    public static int a(Object obj) {
        return ((AccessibilityNodeInfo.CollectionInfo) obj).getImportantForAccessibilityItemCount();
    }

    public static int b(Object obj) {
        return ((AccessibilityNodeInfo.CollectionInfo) obj).getItemCount();
    }
}
